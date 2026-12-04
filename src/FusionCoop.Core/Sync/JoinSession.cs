using FusionCoop.Core.Net;
using FusionCoop.Core.Protocol;

namespace FusionCoop.Core.Sync;

/// <summary>
/// A joiner's side of a party. Runs on the game thread: call <see cref="Tick"/> every frame.
/// The player's own plants appear at once as previews; the host confirms or rejects them.
/// Everything else on the lawn (spawns, deaths, sun drops, level end) happens only when the host says so.
/// </summary>
public sealed class JoinSession
{
    public const string HostLeft = "The host left. Back to the menu.";
    const double ResyncCooldown = 3.0;

    readonly IJoinTransport _net;
    readonly IGameBridge _g;
    readonly NetIds _ids = new();
    readonly Smoother _smooth = new();
    readonly Dictionary<uint, Pending> _pending = new();
    readonly List<(int handle, EntityKind kind, float x, float y, int hp)> _read = new();
    bool _hostCommand, _rejected, _welcomed;
    uint _nextTag;
    int _hostSun;
    double _now, _lastResyncReq = double.NegativeInfinity;

    sealed class Pending { public int Handle = -1; public int SunDelta; public int Col = -1, Row = -1; public bool Displaced; }

    public JoinSession(IJoinTransport net, IGameBridge g, Hello hello)
    {
        _net = net;
        _g = g;
        _hostSun = g.Sun;
        _net.Send(hello);
    }

    public byte PlayerId { get; private set; } = 255;
    public byte Color { get; private set; }
    public LobbyPlayer[] Players { get; private set; } = Array.Empty<LobbyPlayer>();
    public int[] HostPlants { get; private set; } = Array.Empty<int>();
    public bool InLevel { get; private set; }
    public bool Connected { get; private set; } = true;
    /// <summary>True from a fingerprint mismatch until the host's resync arrives.</summary>
    public bool OutOfSync { get; private set; }

    // Read by the game patches: the joiner's game may not do these by itself during a level.
    public bool AllowLocalSpawn => !InLevel || _hostCommand;
    public bool AllowLocalDeath => !InLevel || _hostCommand;
    public bool AllowLocalLevelEnd => !InLevel || _hostCommand;
    public bool AllowSave => false;

    public event Action<string>? Notice;
    public event Action<string>? Log;
    /// <summary>The host started the battle: press Let's Rock.</summary>
    public event Action? BattleStarted;

    public void SetReady(bool ready) => _net.Send(new Ready(PlayerId, ready));

    public void Leave() => _net.Send(new Leave(PlayerId));

    /// <summary>The player placed a card. True = handled here (the game must not also place it).</summary>
    public bool OnLocalPlace(int cardId, int col, int row)
    {
        if (!InLevel) return false;
        int cost = _g.CardCost(cardId);
        if (_g.Sun < cost || !_g.CanPlace(cardId, col, row)) return true; // same as the game refusing
        // Only plants on an empty cell are previewed. A fusion replaces the plant underneath, which can't be
        // put back if the host refuses or someone else changes that cell first, so fusions wait for the host.
        bool fusion = _g.PlantGrid().Any(p => p.col == col && p.row == row);
        var p = new Pending { Handle = fusion ? -1 : _g.Place(cardId, col, row), SunDelta = -cost, Col = col, Row = row };
        uint tag = ++_nextTag;
        _pending[tag] = p;
        ShowSun();
        _net.Send(new PlaceReq(PlayerId, cardId, (byte)col, (byte)row, tag));
        return true;
    }

    public bool OnLocalShovel(int col, int row)
    {
        if (!InLevel) return false;
        _net.Send(new ShovelReq(PlayerId, (byte)col, (byte)row, ++_nextTag));
        return true;
    }

    public bool OnLocalCollectSun(int handle)
    {
        if (!InLevel || !_ids.TryNetId(handle, out var id)) return InLevel;
        int value = _g.CollectSun(handle);
        if (value < 0) return true;
        uint tag = ++_nextTag;
        _pending[tag] = new Pending { SunDelta = value };
        ShowSun();
        _net.Send(new CollectSunReq(PlayerId, id, tag));
        return true;
    }

    public void Tick(double now, float dt)
    {
        _now = now;
        while (_net.TryReceive(out var e))
        {
            if (e.Event == NetEvent.Disconnected) { OnDisconnected(); return; }
            if (e.Msg != null) Handle(e.Msg);
        }
        if (InLevel) _smooth.Tick(dt, _g);
    }

    void Handle(IMessage m)
    {
        switch (m)
        {
            case Welcome w: PlayerId = w.PlayerId; Color = w.Color; _welcomed = true; break;
            case Reject r: _rejected = true; Notice?.Invoke(r.Reason); break;
            case LobbyState s: Players = s.Players; break;
            case HostPlants hp: HostPlants = hp.PlantIds; break;
            case ForceStart: BattleStarted?.Invoke(); break;
            case LevelEnter l: EnterLevel(l); break;
            case Applied a: OnApplied(a); break;
            case Rejected r: OnRejected(r); break;
            case SunTotal s: _hostSun = s.Sun; ShowSun(); break;
            case ZombieSpawned z:
                if (InLevel) Bind(z.NetId, HostCommand(() => _g.SpawnZombie(z.ZombieType, z.Row, Quant.Unpack(z.X))));
                break;
            case SunDropped s:
                if (InLevel) Bind(s.NetId, HostCommand(() => _g.SpawnSun(Quant.Unpack(s.X), Quant.Unpack(s.Y), s.Value)));
                break;
            case Died d:
                if (_ids.TryHandle(d.NetId, out var dh)) HostCommand(() => { _g.Kill((EntityKind)d.EntityKind, dh); return 0; });
                _ids.Forget(d.NetId);
                break;
            case Snapshot s:
                foreach (var e in s.Changed)
                    if (_ids.TryHandle(e.NetId, out var h)) _smooth.Target(h, Quant.Unpack(e.X), Quant.Unpack(e.Y), e.Hp);
                break;
            case Fingerprint f: CheckFingerprint(f); break;
            case Resync r: ApplyResync(r); break;
            case LevelEnd l:
                InLevel = false;
                _hostCommand = true;
                try { _g.EndLevel(l.Won); } finally { _hostCommand = false; }
                break;
        }
    }

    void EnterLevel(in LevelEnter l)
    {
        _ids.Clear();
        _smooth.Clear();
        _pending.Clear();
        OutOfSync = false;
        InLevel = true;
        _g.EnterLevel(new LevelInfo(l.LevelType, l.LevelNumber, l.Seed, l.Speed, l.WaveBlob));
        _hostSun = _g.Sun;
    }

    void OnApplied(in Applied a)
    {
        if (!InLevel) return;
        Pending? p = null;
        bool mine = a.PlayerId == PlayerId && _pending.Remove(a.ClientTag, out p);
        switch (a.Kind)
        {
            case ActionKind.Place:
                if (mine && !p!.Displaced && p.Handle >= 0) { _ids.Bind(a.NetId, p.Handle); break; }
                DisplacePreviewAt(a.Col, a.Row);
                int h = _g.Place(a.A, a.Col, a.Row);
                if (h >= 0) _ids.Bind(a.NetId, h);
                else AskResync($"could not place card {a.A} at {a.Col},{a.Row}");
                break;
            case ActionKind.Shovel:
                DisplacePreviewAt(a.Col, a.Row);
                _g.Shovel(a.Col, a.Row);
                break;
            case ActionKind.CollectSun:
                if (!mine && _ids.TryHandle(a.NetId, out var sh)) _g.CollectSun(sh);
                _ids.Forget(a.NetId);
                break;
        }
        ShowSun();
    }

    void OnRejected(in Rejected r)
    {
        if (!_pending.Remove(r.ClientTag, out var p)) return;
        if (p.Handle >= 0 && !p.Displaced) _g.Kill(EntityKind.Plant, p.Handle);
        ShowSun();
    }

    /// <summary>
    /// The host changed a cell where my unconfirmed preview stands, before handling my request.
    /// Remove the preview so the host's change applies to the same cell state the host had;
    /// my own Applied (if it comes) is then replayed like anyone else's.
    /// </summary>
    void DisplacePreviewAt(int col, int row)
    {
        foreach (var p in _pending.Values)
        {
            if (p.Col != col || p.Row != row || p.Displaced || p.Handle < 0) continue;
            _g.Kill(EntityKind.Plant, p.Handle);
            p.Displaced = true;
        }
    }

    void CheckFingerprint(in Fingerprint f)
    {
        if (!InLevel || _pending.Count > 0) return; // unconfirmed previews make the lawns differ on purpose
        ulong mine = LawnFingerprint.Of(_g);
        if (mine == f.Hash) return;
        if (!OutOfSync) Log?.Invoke($"out of sync at seq {f.Seq}: mine {mine:X16}, host {f.Hash:X16}, sun {_g.Sun}, plants {_g.PlantGrid().Count()}, zombies {_g.ZombieCount}");
        OutOfSync = true;
        AskResync("fingerprint mismatch");
    }

    void AskResync(string why)
    {
        if (_now - _lastResyncReq < ResyncCooldown) return;
        _lastResyncReq = _now;
        Log?.Invoke($"asking for a resync: {why}");
        _net.Send(new ResyncReq(0));
    }

    void ApplyResync(in Resync r)
    {
        if (!InLevel) return;
        _g.ReadEntities(_read);
        var keep = new NetIds();
        foreach (var (h, kind, _, _, _) in _read)
        {
            if (kind == EntityKind.Sun) { if (_ids.TryNetId(h, out var sid)) keep.Bind(sid, h); continue; }
            HostCommand(() => { _g.Kill(kind, h); return 0; });
        }
        _ids.Clear();
        foreach (var (h, _, _, _, _) in _read) if (keep.TryNetId(h, out var sid)) _ids.Bind(sid, h);
        _pending.Clear();
        _smooth.Clear();

        foreach (var p in r.Plants)
        {
            int h = _g.Place(p.PlantType, p.Col, p.Row);
            if (h < 0) continue;
            _ids.Bind(p.NetId, h);
            SetHp(h, p.Hp);
        }
        foreach (var z in r.Zombies)
        {
            int h = HostCommand(() => _g.SpawnZombie(z.ZombieType, z.Row, Quant.Unpack(z.X)));
            if (h < 0) continue;
            _ids.Bind(z.NetId, h);
            SetHp(h, z.Hp);
        }
        _hostSun = r.Sun;
        ShowSun();
        OutOfSync = false;
        Log?.Invoke($"resynced: {r.Plants.Length} plants, {r.Zombies.Length} zombies, sun {r.Sun}");
    }

    void SetHp(int handle, int hp)
    {
        _g.ReadEntities(_read);
        foreach (var (h, _, x, y, _) in _read)
            if (h == handle) { _g.ApplyCorrection(h, x, y, hp); return; }
    }

    void OnDisconnected()
    {
        bool wasIn = InLevel;
        InLevel = false;
        Connected = false;
        if (!_rejected && _welcomed) Notice?.Invoke(HostLeft);
        if (wasIn) _g.ReturnToMenu();
    }

    /// <summary>The sun shown is the host's total plus my unconfirmed spending and pickups.</summary>
    void ShowSun()
    {
        int delta = 0;
        foreach (var p in _pending.Values) delta += p.SunDelta;
        _g.Sun = Math.Max(0, _hostSun + delta);
    }

    void Bind(ushort netId, int handle)
    {
        if (handle >= 0) _ids.Bind(netId, handle);
    }

    int HostCommand(Func<int> action)
    {
        _hostCommand = true;
        try { return action(); }
        finally { _hostCommand = false; }
    }
}
