using FusionCoop.Core.Net;
using FusionCoop.Core.Protocol;

namespace FusionCoop.Core.Sync;

/// <summary>
/// A joiner's side of a party. Runs on the game thread: call <see cref="Tick"/> every frame.
/// The player's clicks become requests to the host. Everything on the lawn (plants, zombies, sun, deaths,
/// level end) is created or removed only when the host says so, so every lawn holds exactly what the host's does.
/// </summary>
public sealed class JoinSession
{
    public const string HostLeft = "The host left. Back to the menu.";
    public const string NoAnswer = "Could not join: the host did not answer.";
    const double ResyncCooldown = 3.0;

    readonly IJoinTransport _net;
    readonly IGameBridge _g;
    readonly NetIds _ids = new();
    readonly Smoother _smooth = new();
    readonly List<(int handle, EntityKind kind, float x, float y, long hp)> _read = new();
    // Each is true only while doing that one thing for the host, so side effects of it (a dying zombie's sun drop)
    // are still blocked; the host announces those itself.
    bool _spawnCmd, _deathCmd, _endCmd, _actionCmd, _effectCmd, _rejected, _welcomed;
    uint _nextTag;
    double _now, _lastResyncReq = double.NegativeInfinity;

    public JoinSession(IJoinTransport net, IGameBridge g, Hello hello)
    {
        _net = net;
        _g = g;
        _net.Send(hello);
    }

    public byte PlayerId { get; private set; } = 255;
    public byte Color { get; private set; }
    public LobbyPlayer[] Players { get; private set; } = Array.Empty<LobbyPlayer>();
    public int[] HostPlants { get; private set; } = Array.Empty<int>();
    public bool InLevel { get; private set; }

    /// <summary>How far this game is from the host, per kind, measured on every snapshot since the last <see cref="ResetStats"/>.</summary>
    public IReadOnlyDictionary<EntityKind, KindStats> Stats => _stats;
    readonly Dictionary<EntityKind, KindStats> _stats = Enum.GetValues<EntityKind>().ToDictionary(k => k, _ => new KindStats());
    readonly Dictionary<int, (float x, float y, long hp)> _local = new();

    /// <summary>This game's handle for a host id (dev tools: describe the worst object).</summary>
    public bool TryLocalHandle(ushort netId, out int handle) => _ids.TryHandle(netId, out handle);

    /// <summary>Dev builds: how this game's animations compare with the host's, per kind.</summary>
    public IReadOnlyDictionary<EntityKind, AnimStats> AnimStats => _anim;
    readonly Dictionary<EntityKind, AnimStats> _anim = Enum.GetValues<EntityKind>().ToDictionary(k => k, _ => new AnimStats());

    /// <summary>World units the position corrections moved things since the last reset (the "sliding" they add).</summary>
    public float NudgeTotal => _smooth.MovedTotal;

    public void ResetStats()
    {
        foreach (var s in _stats.Values) s.Reset();
        foreach (var a in _anim.Values) a.Reset();
        _smooth.ResetMoved();
    }
    public bool Connected { get; private set; } = true;
    bool _hostPaused;
    /// <summary>True from a fingerprint mismatch until the host's resync arrives.</summary>
    public bool OutOfSync { get; private set; }

    // Read by the game patches: during a level the joiner's game may not do these by itself.
    public bool AllowLocalSpawn => !InLevel || _spawnCmd;
    public bool AllowLocalDeath => !InLevel || _deathCmd;
    public bool AllowLocalLevelEnd => !InLevel || _endCmd;
    /// <summary>One-off actions (explosions, mind control, garlic, lane changes) run only when the host's copy ran them.</summary>
    public bool AllowLocalAction => !InLevel || _actionCmd;
    /// <summary>Status effects (freeze, slow, butter...), hit flashes and damage numbers happen only when the host's did.</summary>
    public bool AllowLocalEffect => !InLevel || _effectCmd;
    public bool AllowSave => false;

    public event Action<string>? Notice;
    public event Action<string>? Log;
    /// <summary>The host started the battle: press Let's Rock.</summary>
    public event Action? BattleStarted;

    public void SetReady(bool ready) => _net.Send(new Ready(PlayerId, ready));

    /// <summary>Everyone else's cursors (relayed by the host).</summary>
    public CursorBoard Cursors { get; } = new();

    /// <summary>This player's mouse: sent to the host when it moved (at most 15 times a second).</summary>
    public void SendCursor(double now, float x, float y, byte held, int heldType)
    {
        if (_welcomed && Cursors.Next(now, PlayerId, x, y, held, heldType) is { } c) _net.Send(c);
    }

    public void Leave()
    {
        _rejected = true; // leaving on purpose: no "host left" notice
        _net.Send(new Leave(PlayerId));
    }

    /// <summary>The player placed a card. True = sent to the host (the game must not place it itself).</summary>
    public bool OnLocalPlace(int cardId, int col, int row)
    {
        if (!InLevel) return false;
        _net.Send(new PlaceReq(PlayerId, cardId, (byte)col, (byte)row, ++_nextTag));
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
        if (!InLevel) return false;
        if (_ids.TryNetId(handle, out var id)) _net.Send(new CollectSunReq(PlayerId, id, ++_nextTag));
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
        Cursors.DropStale(now);
        if (InLevel) _smooth.Tick(dt, _g);
    }

    int Spawn(Func<int> make)
    {
        _spawnCmd = true;
        try { return make(); }
        finally { _spawnCmd = false; }
    }

    void Kill(EntityKind kind, int handle, int how = 0)
    {
        _deathCmd = true;
        try { _g.Kill(kind, handle, how); }
        finally { _deathCmd = false; }
    }

    void Handle(IMessage m)
    {
        switch (m)
        {
            case Welcome w: PlayerId = w.PlayerId; Color = w.Color; _welcomed = true; break;
            case Reject r: _rejected = true; Notice?.Invoke(r.Reason); break;
            case LobbyState s:
                Players = s.Players;
                foreach (var id in Cursors.All.Keys.Where(id => !s.Players.Any(p => p.Id == id)).ToList()) Cursors.Forget(id);
                break;
            case Cursor c:
                if (c.PlayerId != PlayerId) Cursors.Update(c, _now);
                break;
            case HostPlants hp: HostPlants = hp.PlantIds; break;
            case ForceStart: BattleStarted?.Invoke(); break;
            case LevelEnter l: EnterLevel(l); break;
            case Applied a:
                // Plants and deaths arrive as their own messages; a collected sun is only announced here.
                if (a.Kind != ActionKind.CollectSun) break;
                if (InLevel && _ids.TryHandle(a.NetId, out var sun)) Kill(EntityKind.Sun, sun);
                _ids.Forget(a.NetId);
                break;
            case Rejected r: Log?.Invoke($"request {r.ClientTag} refused"); break;
            case SunTotal s: _g.Sun = s.Sun; break;
            case PlantSpawned p:
                if (InLevel) Bind(p.NetId, Spawn(() => _g.SpawnPlant(p.PlantType, p.Col, p.Row)), $"plant {p.PlantType} at {p.Col},{p.Row}");
                break;
            case ZombieSpawned z:
                if (InLevel) Bind(z.NetId, Spawn(() => _g.SpawnZombie(z.ZombieType, z.Row, Quant.Unpack(z.X))), $"zombie {z.ZombieType}");
                break;
            case BulletSpawned b:
                if (!InLevel) break;
                int target = b.TargetNetId != 0 && _ids.TryHandle(b.TargetNetId, out var th) ? th : -1;
                var info = new BulletInfo(b.BulletType, b.Row, b.MoveWay, Quant.Unpack(b.X), Quant.Unpack(b.Y), b.MoveSpeed, b.NormalSpeed,
                    b.TrackSpeed, b.Damage, target, b.FromZombie);
                Bind(b.NetId, Spawn(() => _g.SpawnBullet(info)), null); // bullets are short-lived: a miss is not worth a resync
                break;
            case SunDropped s:
                if (InLevel)
                {
                    var dropped = new SunInfo(Quant.Unpack(s.X), Quant.Unpack(s.Y), s.Value, s.Col, s.Row, s.ItemType, s.MoveType, s.FreeSet,
                        s.VelX, s.VelY, Quant.Unpack(s.StartX), Quant.Unpack(s.StartY), s.IsLand);
                    Bind(s.NetId, Spawn(() => _g.SpawnSun(dropped)), null);
                }
                break;
            case ArmorUpdate au:
                if (!InLevel) break;
                foreach (var a in au.Entries)
                    if (_ids.TryHandle(a.NetId, out var armorHandle)) _g.ApplyArmor(armorHandle, a.First, a.Second);
                break;
            case PlantStateUpdate ps:
                if (!InLevel) break;
                foreach (var e in ps.Entries)
                    if (_ids.TryHandle(e.NetId, out var psHandle)) _g.ApplyPlantState(psHandle, e.Level, e.Shield);
                break;
            case WaveEvent we:
                if (!InLevel) break;
                _effectCmd = true;
                try { _g.ApplyWave(we.Wave, we.Huge, we.Flags, we.Sounds, we.Banner); }
                finally { _effectCmd = false; }
                break;
            case HitFlashes hf:
                if (!InLevel) break;
                _effectCmd = true;
                try { foreach (var e in hf.Entries) if (_ids.TryHandle(e.NetId, out var hitHandle)) _g.Flash(hitHandle, e.Flash); }
                finally { _effectCmd = false; }
                break;
            case NumberPops np:
                if (!InLevel) break;
                _effectCmd = true;
                try { foreach (var e in np.Entries) _g.ShowNumberPop(Quant.Unpack(e.X), Quant.Unpack(e.Y), e.Text, e.Color, e.MoveType); }
                finally { _effectCmd = false; }
                break;
            case EffectChanged ec:
                if (!InLevel || !_ids.TryHandle(ec.NetId, out var fxHandle)) break;
                _effectCmd = true;
                try { _g.ApplyEffect(fxHandle, ec.EffectType, ec.Added, ec.Duration, ec.Value); }
                finally { _effectCmd = false; }
                break;
            case MowerStarted ms:
                if (InLevel && !_g.StartMower(ms.Row)) Log?.Invoke($"no mower to start in lane {ms.Row}");
                break;
            case SpeedChange sc:
                if (!InLevel || sc.Speed < 0 || float.IsNaN(sc.Speed)) break;
                if (sc.Speed == 0 && !_hostPaused) Notice?.Invoke("The host paused the game.");
                else if (sc.Speed > 0 && _hostPaused) Notice?.Invoke("The host is playing again.");
                _hostPaused = sc.Speed == 0;
                _g.SetSpeed(sc.Speed);
                break;
            case EntityAction a:
                if (!InLevel || !_ids.TryHandle(a.NetId, out var ah)) break;
                _actionCmd = true;
                try { if (!_g.RunAction(ah, a.ActionId)) Log?.Invoke($"action {a.ActionId} could not run on {a.NetId}"); }
                finally { _actionCmd = false; }
                break;
            case ZombieCall zc:
                if (!InLevel || !_ids.TryHandle(zc.NetId, out var zch)) break;
                _actionCmd = true;
                try { if (!_g.RunZombieCall(zch, zc.Call, zc.Arg, zc.Flags)) Log?.Invoke($"zombie call {zc.Call} could not run on {zc.NetId}"); }
                finally { _actionCmd = false; }
                break;
            case Died d:
                if (_ids.TryHandle(d.NetId, out var dh)) Kill((EntityKind)d.EntityKind, dh, d.How);
                _ids.Forget(d.NetId);
                break;
            case Snapshot s:
                Measure(s);
                foreach (var e in s.Changed)
                    if (e.Kind != EntityKind.Bullet && _ids.TryHandle(e.NetId, out var h)) _smooth.Target(h, Quant.Unpack(e.X), Quant.Unpack(e.Y), e.Hp);
                break;
            case Fingerprint f: CheckFingerprint(f); break;
            case AnimSnapshot an:
                if (!InLevel) break;
                _g.ReadEntities(_read);
                foreach (var e in an.Entries)
                {
                    if (!_ids.TryHandle(e.NetId, out var animHandle) || !_g.TryReadAnim(animHandle, out var mine)) continue;
                    var kind = _read.FirstOrDefault(x => x.handle == animHandle).kind;
                    if (kind == 0) continue;
                    var host = new AnimInfo(e.StateHash, e.Phase / (float)ushort.MaxValue, e.SpeedX100 / 100f);
                    _anim[kind].Add(host, mine);
                    if (AnimOff(host, mine)) _g.ApplyAnim(animHandle, host);
                }
                break;
            case Resync r: ApplyResync(r); break;
            case LevelEnd l:
                _endCmd = true;
                try { if (l.Quit) _g.ReturnToMenu(); else _g.EndLevel(l.Won); }
                finally { _endCmd = false; }
                InLevel = false;
                _hostPaused = false;
                if (l.Quit) Notice?.Invoke("The host left the level.");
                break;
        }
    }

    void EnterLevel(in LevelEnter l)
    {
        _ids.Clear();
        _smooth.Clear();
        OutOfSync = false;
        InLevel = true;
        _g.EnterLevel(new LevelInfo(l.LevelType, l.LevelNumber, l.Seed, l.Speed, l.WaveBlob));
    }

    /// <summary>Compares the host's snapshot with this game's copies before any correction is applied.</summary>
    void Measure(in Snapshot s)
    {
        if (!InLevel || s.Changed.Length == 0) return;
        _g.ReadEntities(_read);
        _local.Clear();
        foreach (var (h, _, x, y, hp) in _read) _local[h] = (x, y, hp);
        foreach (var e in s.Changed)
        {
            if (!_ids.TryHandle(e.NetId, out var h) || !_local.TryGetValue(h, out var mine)) continue;
            float dx = Quant.Unpack(e.X) - mine.x, dy = Quant.Unpack(e.Y) - mine.y;
            _stats[e.Kind].Add(MathF.Sqrt(dx * dx + dy * dy), e.Hp != mine.hp, e.NetId);
        }
    }

    /// <summary>Another clip, another speed, or more than 2% of a cycle apart (smaller jumps would show as a pop).</summary>
    static bool AnimOff(in AnimInfo host, in AnimInfo mine)
    {
        if (host.StateHash != mine.StateHash || MathF.Abs(host.Speed - mine.Speed) > 0.05f) return true;
        float d = MathF.Abs(host.NormalizedTime - (mine.NormalizedTime - MathF.Floor(mine.NormalizedTime)));
        return MathF.Min(d, 1 - d) > 0.02f;
    }

    void CheckFingerprint(in Fingerprint f)
    {
        if (!InLevel) return;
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
            Kill(kind, h);
        }
        _ids.Clear();
        foreach (var (h, _, _, _, _) in _read) if (keep.TryNetId(h, out var sid)) _ids.Bind(sid, h);
        _smooth.Clear();

        foreach (var p in r.Plants)
        {
            int h = Spawn(() => _g.SpawnPlant(p.PlantType, p.Col, p.Row));
            if (h < 0) continue;
            _ids.Bind(p.NetId, h);
            SetHp(h, p.Hp);
        }
        foreach (var z in r.Zombies)
        {
            int h = Spawn(() => _g.SpawnZombie(z.ZombieType, z.Row, Quant.Unpack(z.X)));
            if (h < 0) continue;
            _ids.Bind(z.NetId, h);
            SetHp(h, z.Hp);
        }
        _g.Sun = r.Sun;
        OutOfSync = false;
        Log?.Invoke($"resynced: {r.Plants.Length} plants, {r.Zombies.Length} zombies, sun {r.Sun}");
    }

    void SetHp(int handle, long hp)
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
        if (!_rejected) Notice?.Invoke(_welcomed ? HostLeft : NoAnswer);
        if (wasIn) _g.ReturnToMenu();
    }

    void Bind(ushort netId, int handle, string? what)
    {
        if (handle >= 0) _ids.Bind(netId, handle);
        else if (what != null) AskResync($"could not create {what}");
    }
}
