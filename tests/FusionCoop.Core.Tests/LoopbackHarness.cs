using FusionCoop.Core.Net;
using FusionCoop.Core.Protocol;
using FusionCoop.Core.Session;
using FusionCoop.Core.Sync;

namespace FusionCoop.Core.Tests;

/// <summary>
/// A host and N joiners in one process on a simulated clock. Links are in-memory FIFO queues with
/// optional one-way delay and jitter (order is kept, like TCP). Every message is round-tripped
/// through <see cref="Codec"/> so packing and limits are exercised.
/// </summary>
public sealed class LoopbackHarness
{
    public const string ModHash = "abcdef123456";
    public double Now { get; private set; }
    public readonly FakeGameBridge HostGame = new();
    public readonly HostSession Host;
    public readonly Lobby Lobby = new();
    public readonly List<FakeGameBridge> JoinGames = new();
    public readonly List<JoinSession> Joiners = new();
    public readonly List<string> HostNotices = new();
    public readonly List<List<string>> JoinNotices = new();

    readonly double _delay, _jitter;
    readonly Random _rng;
    readonly MemHost _hostT;
    readonly List<MemJoin> _joinT = new();

    public LoopbackHarness(int joiners = 2, double delayMs = 0, double jitterMs = 0, int seed = 1, string password = "")
    {
        _delay = delayMs / 1000;
        _jitter = jitterMs / 1000;
        _rng = new Random(seed);
        _hostT = new MemHost(this);
        Lobby.Add("Host");
        Host = new HostSession(_hostT, HostGame, Lobby, ModHash, password, new[] { 1, 2, 3 });
        Host.Notice += HostNotices.Add;
        for (int i = 0; i < joiners; i++) AddJoiner($"J{i + 1}", password);
    }

    public JoinSession AddJoiner(string name, string password = "", string modHash = ModHash)
    {
        var link = new Link();
        byte connId = (byte)(_joinT.Count + 1);
        _hostT.Links[connId] = link;
        var jt = new MemJoin(this, link);
        _joinT.Add(jt);
        var game = new FakeGameBridge();
        var s = new JoinSession(jt, game, new Hello(Handshake.Protocol, modHash, game.GameVersion, name, password));
        game.SpawnGate = () => s.AllowLocalSpawn;
        game.DeathGate = () => s.AllowLocalDeath;
        game.ActionGate = () => s.AllowLocalAction;
        game.EffectGate = () => s.AllowLocalEffect;
        var notes = new List<string>();
        s.Notice += notes.Add;
        JoinGames.Add(game);
        Joiners.Add(s);
        JoinNotices.Add(notes);
        _hostT.Inbox.Enqueue(new Inbound(connId, null, NetEvent.Connected));
        return s;
    }

    public void Step(double dt = 1.0 / 60)
    {
        Now += dt;
        Host.Tick(Now, (float)dt);
        foreach (var j in Joiners) j.Tick(Now, (float)dt);
    }

    public void Run(double seconds)
    {
        int n = (int)Math.Round(seconds * 60);
        for (int i = 0; i < n; i++) Step();
    }

    public void RunUntil(Func<bool> done, double maxSeconds, string what)
    {
        double end = Now + maxSeconds;
        while (Now < end) { if (done()) return; Step(); }
        if (!done()) throw new TimeoutException($"{what} not reached within {maxSeconds} s (sim time)");
    }

    public void StartLevel(int number = 1)
    {
        var lvl = new LevelInfo(0, number, 42, 1f, new byte[] { 9, 9 });
        HostGame.EnterLevel(lvl);
        Assert(Host.StartLevel(lvl), "StartLevel refused");
    }

    /// <summary>Cuts joiner <paramref name="i"/>'s link: both ends see Disconnected.</summary>
    public void DropJoiner(int i)
    {
        var link = _joinT[i].Link;
        link.Down = true;
        byte connId = _hostT.Links.First(kv => kv.Value == link).Key;
        _hostT.Inbox.Enqueue(new Inbound(connId, null, NetEvent.Disconnected));
        link.ToJoin.Enqueue((Now, null));
    }

    /// <summary>The host goes away: every joiner sees Disconnected.</summary>
    public void DropHost()
    {
        foreach (var jt in _joinT) { jt.Link.Down = true; jt.Link.ToJoin.Enqueue((Now, null)); }
    }

    public IEnumerable<ulong> Fingerprints() =>
        new[] { LawnFingerprint.Of(HostGame) }.Concat(JoinGames.Select(LawnFingerprint.Of));

    public bool AllMatch() => Fingerprints().Distinct().Count() == 1;

    static void Assert(bool ok, string msg) { if (!ok) throw new InvalidOperationException(msg); }

    double DeliverAt(Queue<(double at, IMessage? m)> q, double lastAt)
    {
        double at = Now + _delay + (_jitter > 0 ? (_rng.NextDouble() * 2 - 1) * _jitter : 0);
        return Math.Max(at, lastAt);
    }

    static IMessage RoundTrip(in IMessage m)
    {
        var buf = new byte[Codec.MaxFrame];
        int n = Codec.Encode(m, buf);
        return Codec.Decode(buf.AsSpan(0, n));
    }

    sealed class Link
    {
        public readonly Queue<(double at, IMessage? m)> ToHost = new(), ToJoin = new();
        public double LastToHost, LastToJoin;
        public bool Down;
    }

    sealed class MemHost : IHostTransport
    {
        readonly LoopbackHarness _h;
        public readonly Dictionary<byte, Link> Links = new();
        public readonly Queue<Inbound> Inbox = new();
        public MemHost(LoopbackHarness h) => _h = h;

        public void Send(byte connId, in IMessage m)
        {
            if (!Links.TryGetValue(connId, out var l) || l.Down) return;
            l.LastToJoin = _h.DeliverAt(l.ToJoin, l.LastToJoin);
            l.ToJoin.Enqueue((l.LastToJoin, RoundTrip(m)));
        }

        public void Broadcast(in IMessage m, byte? except = null)
        {
            foreach (var id in Links.Keys) if (id != except) Send(id, m);
        }

        public void Kick(byte connId, string reason)
        {
            Send(connId, new Reject(reason));
            if (Links.TryGetValue(connId, out var l)) { l.ToJoin.Enqueue((l.LastToJoin, null)); l.Down = true; }
            Inbox.Enqueue(new Inbound(connId, null, NetEvent.Disconnected));
        }

        public bool TryReceive(out Inbound msg)
        {
            if (Inbox.TryDequeue(out msg)) return true;
            foreach (var (id, l) in Links)
                if (!l.Down && l.ToHost.TryPeek(out var head) && head.at <= _h.Now)
                {
                    l.ToHost.Dequeue();
                    msg = new Inbound(id, head.m, NetEvent.Message);
                    return true;
                }
            return false;
        }
    }

    sealed class MemJoin : IJoinTransport
    {
        readonly LoopbackHarness _h;
        public readonly Link Link;
        public MemJoin(LoopbackHarness h, Link link) { _h = h; Link = link; }

        public void Send(in IMessage m)
        {
            if (Link.Down) return;
            Link.LastToHost = _h.DeliverAt(Link.ToHost, Link.LastToHost);
            Link.ToHost.Enqueue((Link.LastToHost, RoundTrip(m)));
        }

        public bool TryReceive(out Inbound msg)
        {
            msg = default;
            if (!Link.ToJoin.TryPeek(out var head) || head.at > _h.Now) return false;
            Link.ToJoin.Dequeue();
            msg = head.m == null ? new Inbound(0, null, NetEvent.Disconnected) : new Inbound(0, head.m, NetEvent.Message);
            return true;
        }
    }
}
