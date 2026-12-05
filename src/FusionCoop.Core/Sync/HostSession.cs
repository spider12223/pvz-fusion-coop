using FusionCoop.Core.Net;
using FusionCoop.Core.Protocol;
using FusionCoop.Core.Session;

namespace FusionCoop.Core.Sync;

/// <summary>
/// The host's side of a party. Runs on the game thread: call <see cref="Tick"/> every frame.
/// Player actions (the host's own included) go through the <see cref="ActionArbiter"/>.
/// Spawns, deaths and sun drops are found by diffing the lawn each tick, so the game needs no extra hooks for them.
/// </summary>
public sealed class HostSession
{
    public const double FingerprintEvery = 2.0;
    public const string UnsupportedLevel = "This level is not in co-op yet. To play it alone, leave the party on the Multiplayer sign.";

    readonly IHostTransport _net;
    readonly IGameBridge _g;
    readonly string _modHash, _password;
    readonly int[] _hostPlants;
    readonly NetIds _ids = new();
    readonly ActionArbiter _arbiter;
    readonly SnapshotWriter _snaps = new();
    readonly Dictionary<byte, byte> _connToPlayer = new();
    readonly Dictionary<ushort, (EntityKind kind, int gen)> _alive = new();
    readonly List<(int handle, EntityKind kind, float x, float y, long hp)> _read = new();
    readonly List<ushort> _gone = new();
    int _gen, _lastSun = int.MinValue;
    double _lastFingerprint;

    public HostSession(IHostTransport net, IGameBridge g, Lobby lobby, string modHash, string password, int[] hostPlants)
    {
        _net = net;
        _g = g;
        Lobby = lobby;
        _modHash = modHash;
        _password = password;
        _hostPlants = hostPlants;
        _arbiter = new ActionArbiter(g, new SunBank(g), _ids);
        _hostId = lobby.Players.FirstOrDefault()?.Id ?? 0;
    }

    readonly byte _hostId;
    double _now;

    /// <summary>The friends' cursors (the host's own is not in here).</summary>
    public CursorBoard Cursors { get; } = new();

    /// <summary>The host's own mouse: sent to everyone when it moved (at most 15 times a second).</summary>
    public void SendCursor(double now, float x, float y, byte held, int heldType)
    {
        if (Cursors.Next(now, _hostId, x, y, held, heldType) is { } c) _net.Broadcast(c);
    }

    public Lobby Lobby { get; }

    /// <summary>Dev builds: also send bullet positions in snapshots so joiners can measure bullet drift.</summary>
    public bool IncludeBulletsInSnapshots { get => _snaps.IncludeBullets; set => _snaps.IncludeBullets = value; }

    /// <summary>
    /// Send what every plant's and zombie's animator plays, 4 times a second, so joiners show the same pose
    /// (each game starts a walk cycle at its own point otherwise).
    /// </summary>
    public bool SendAnimations { get; set; } = true;
    double _lastAnim, _lastArmor;
    readonly Dictionary<ushort, (int first, int second)> _armorSent = new();
    readonly Dictionary<ushort, (int level, int shield)> _plantStateSent = new();
    readonly Dictionary<ushort, float> _hits = new();
    readonly List<PopEntry> _pops = new();
    public bool InLevel { get; private set; }
    /// <summary>Things worth showing the player.</summary>
    public event Action<string>? Notice;
    /// <summary>Diagnostics for the log file.</summary>
    public event Action<string>? Log;

    /// <summary>Call when the host's game enters a level. False (with a notice) when co-op can't play it.</summary>
    public bool StartLevel(in LevelInfo lvl)
    {
        if (!_g.IsCoopSupported(lvl)) { Notice?.Invoke(UnsupportedLevel); return false; }
        _ids.Clear();
        _alive.Clear();
        _armorSent.Clear();
        _plantStateSent.Clear();
        _hits.Clear();
        _pops.Clear();
        _snaps.Reset();
        _lastSun = int.MinValue;
        Lobby.ClearReady();
        InLevel = true;
        _net.Broadcast(new LevelEnter(lvl.LevelType, lvl.LevelNumber, lvl.Seed, lvl.Speed, lvl.WaveBlob));
        _net.Broadcast(Lobby.ToMessage());
        Log?.Invoke($"level {lvl.LevelType}-{lvl.LevelNumber} seed {lvl.Seed} speed {lvl.Speed}");
        return true;
    }

    /// <summary>The level is over: won, lost, or the host quit it (<paramref name="quit"/>: friends go back to the menu).</summary>
    public void OnLevelEnd(bool won, bool quit = false)
    {
        if (!InLevel) return;
        InLevel = false;
        _net.Broadcast(new LevelEnd(_arbiter.NextSeq(), won, quit));
    }

    public void SetLocalReady(bool ready)
    {
        Lobby.SetReady(0, ready);
        _net.Broadcast(Lobby.ToMessage());
    }

    /// <summary>Starts the battle for everyone when all are ready (or when forced). Returns whether it started.</summary>
    public bool TryStartBattle(bool force)
    {
        if (!force && !Lobby.AllReady) return false;
        Lobby.ClearReady();
        _net.Broadcast(new ForceStart());
        _net.Broadcast(Lobby.ToMessage());
        return true;
    }

    // The host's own clicks. True = handled here; the game must not also do it natively.
    public bool OnLocalPlace(int cardId, int col, int row)
    {
        if (!InLevel) return false;
        Apply(_arbiter.Handle(new PlaceReq(0, cardId, (byte)col, (byte)row, 0)), null);
        return true;
    }

    public bool OnLocalShovel(int col, int row)
    {
        if (!InLevel) return false;
        Apply(_arbiter.Handle(new ShovelReq(0, (byte)col, (byte)row, 0)), null);
        return true;
    }

    public bool OnLocalCollectSun(int handle)
    {
        if (!InLevel) return false;
        if (!_ids.TryNetId(handle, out var id)) id = Register(handle, EntityKind.Sun, broadcast: false);
        Apply(_arbiter.Handle(new CollectSunReq(0, id, 0)), null);
        return true;
    }

    /// <summary>
    /// The host's game ran a one-off action on an entity (an explosion animation event): joiners run it too.
    /// An entity not announced yet (made this very frame) is skipped: joiners don't have it.
    /// </summary>
    public void OnAction(int handle, int actionId)
    {
        if (!InLevel || !_ids.TryNetId(handle, out var id) || !_alive.ContainsKey(id))
        {
            Log?.Invoke($"action {actionId} on unannounced handle {handle} skipped");
            return;
        }
        _net.Broadcast(new EntityAction(_arbiter.NextSeq(), id, (ushort)actionId));
    }

    /// <summary>The host's plant or zombie got (or lost) a status effect: everyone's copy does too.</summary>
    public void OnEffect(int handle, int effectType, bool added, float duration, float value)
    {
        if (!InLevel || effectType is < 0 or > 255 || !_ids.TryNetId(handle, out var id) || !_alive.ContainsKey(id)) return;
        _net.Broadcast(new EffectChanged(_arbiter.NextSeq(), id, (byte)effectType, added, duration, value));
    }

    /// <summary>The host's plant or zombie got hit (it flashes). Batched: one flash per thing per 0.05 s.</summary>
    public void OnHit(int handle, float flash)
    {
        if (InLevel && _ids.TryNetId(handle, out var id) && _alive.ContainsKey(id)) _hits[id] = flash;
    }

    /// <summary>The host's game popped up a number (damage). Batched; past <see cref="Codec.MaxPopEntries"/> per batch they are dropped.</summary>
    public void OnNumberPop(float x, float y, string text, uint color, byte moveType)
    {
        if (InLevel && _pops.Count < Codec.MaxPopEntries) _pops.Add(new PopEntry(Quant.Pack(x), Quant.Pack(y), text ?? "", color, moveType));
    }

    /// <summary>The host's wave code ran a cue (a wave started, a huge-wave warning): everyone's screen shows it.</summary>
    public void OnWave(int wave, bool huge, byte flags, ushort[] sounds, string banner)
    {
        if (!InLevel) return;
        _net.Broadcast(new WaveEvent(_arbiter.NextSeq(), wave, huge, flags, sounds.Length > Codec.MaxWaveSounds ? sounds[..Codec.MaxWaveSounds] : sounds, banner ?? ""));
        Log?.Invoke($"wave {wave}{(huge ? " (huge)" : "")} {banner}");
    }

    /// <summary>The host's zombie was mind-controlled, ate garlic and turned to a lane, or changed lane: everyone's does.</summary>
    public void OnZombieCall(int handle, byte call, int arg, byte flags)
    {
        if (!InLevel || !_ids.TryNetId(handle, out var id) || !_alive.ContainsKey(id)) return;
        _net.Broadcast(new ZombieCall(_arbiter.NextSeq(), id, call, arg, flags));
    }

    void SendHits()
    {
        if (_hits.Count > 0)
        {
            _net.Broadcast(new HitFlashes(_arbiter.LastSeq, _hits.Select(kv => new HitEntry(kv.Key, kv.Value)).Take(Codec.MaxHitEntries).ToArray()));
            _hits.Clear();
        }
        if (_pops.Count > 0)
        {
            _net.Broadcast(new NumberPops(_arbiter.LastSeq, _pops.ToArray()));
            _pops.Clear();
        }
    }

    /// <summary>The host's lawn mower in this lane started: everyone's does.</summary>
    public void OnMowerStarted(int row)
    {
        if (!InLevel || row < 0 || row > 255) return;
        _net.Broadcast(new MowerStarted(_arbiter.NextSeq(), (byte)row));
        Log?.Invoke($"mower started in lane {row}");
    }

    /// <summary>The host changed the game speed during the level: everyone follows. 0 is the host's pause.</summary>
    public void OnSpeedChanged(float speed)
    {
        if (!InLevel || speed < 0 || float.IsNaN(speed)) return;
        _net.Broadcast(new SpeedChange(_arbiter.NextSeq(), speed));
        Log?.Invoke(speed == 0 ? "paused" : $"speed {speed}");
    }

    public void Tick(double now, float dt)
    {
        _now = now;
        while (_net.TryReceive(out var e)) Handle(e);
        Cursors.DropStale(now);
        if (!InLevel) return;

        DiffLawn();
        if (_g.Sun != _lastSun)
        {
            _lastSun = _g.Sun;
            _net.Broadcast(new SunTotal(_arbiter.LastSeq, _lastSun));
        }
        if (SendAnimations && now - _lastAnim >= 0.25) { _lastAnim = now; SendAnimSnapshot(); }
        if (now - _lastArmor >= 0.05) { _lastArmor = now; SendArmorChanges(); SendPlantStateChanges(); SendHits(); }
        if (_snaps.Next(now, _g, _ids) is { } snap)
            _net.Broadcast(snap with { Seq = _arbiter.LastSeq });
        if (now - _lastFingerprint >= FingerprintEvery)
        {
            _lastFingerprint = now;
            _net.Broadcast(new Fingerprint(_arbiter.LastSeq, LawnFingerprint.Of(_g)));
        }
    }

    void Handle(in Inbound e)
    {
        switch (e.Event)
        {
            case NetEvent.Connected:
                Log?.Invoke($"connection {e.ConnId} opened");
                return;
            case NetEvent.Disconnected:
                if (_connToPlayer.Remove(e.ConnId, out var gone))
                {
                    Cursors.Forget(gone);
                    string name = Lobby.Players.FirstOrDefault(p => p.Id == gone)?.Name ?? $"Player {gone}";
                    Lobby.Remove(gone);
                    _net.Broadcast(Lobby.ToMessage());
                    Notice?.Invoke($"{name} left.");
                }
                return;
        }

        if (e.Msg is Hello hello) { Welcome(e.ConnId, hello); return; }
        if (!_connToPlayer.TryGetValue(e.ConnId, out var pid)) return; // nothing but Hello before Welcome

        switch (e.Msg)
        {
            case Ready r:
                Lobby.SetReady(pid, r.IsReady);
                _net.Broadcast(Lobby.ToMessage());
                break;
            case PlaceReq r:
                Answer(e.ConnId, InLevel ? _arbiter.Handle(r with { PlayerId = pid }) : new Rejected(r.ClientTag, _g.CardCost(r.CardId)));
                break;
            case ShovelReq r:
                Answer(e.ConnId, InLevel ? _arbiter.Handle(r with { PlayerId = pid }) : new Rejected(r.ClientTag, 0));
                break;
            case CollectSunReq r:
                Answer(e.ConnId, InLevel ? _arbiter.Handle(r with { PlayerId = pid }) : new Rejected(r.ClientTag, 0));
                break;
            case ResyncReq:
                if (InLevel) { DiffLawn(); _net.Send(e.ConnId, BuildResync()); Log?.Invoke($"resync sent to player {pid}"); }
                break;
            case Leave:
                _net.Kick(e.ConnId, "You left the party.");
                break;
            case Cursor c:
                var stamped = c with { PlayerId = pid }; // a friend can only move its own cursor
                Cursors.Update(stamped, _now);
                _net.Broadcast(stamped, except: e.ConnId);
                break;
        }
    }

    void Welcome(byte connId, in Hello h)
    {
        if (_connToPlayer.ContainsKey(connId)) return;
        var reject = Handshake.Check(h, _modHash, _g.GameVersion, _password, InLevel);
        if (reject == null && Lobby.Players.Count >= Codec.MaxPlayers) reject = new Reject("Party is full (6 players).");
        if (reject is { } r) { _net.Kick(connId, r.Reason); Log?.Invoke($"refused {h.Name}: {r.Reason}"); return; }

        var p = Lobby.Add(h.Name);
        _connToPlayer[connId] = p.Id;
        _net.Send(connId, new Welcome(p.Id, p.Color));
        _net.Send(connId, new HostPlants(_hostPlants));
        _net.Broadcast(Lobby.ToMessage());
        Notice?.Invoke($"{p.Name} joined.");
    }

    void Answer(byte connId, IMessage result) => Apply(result, connId);

    /// <summary>Applied goes to every joiner; Rejected only to the one who asked.</summary>
    void Apply(IMessage result, byte? requester)
    {
        if (result is Applied a)
        {
            if (a.Kind == ActionKind.CollectSun) _alive.Remove(a.NetId);
            _net.Broadcast(a);
        }
        else if (requester is { } c) _net.Send(c, result);
    }

    /// <summary>
    /// Announces what changed on the host's lawn since last tick: deaths first (so a fusion's parents are gone
    /// before its result arrives), then every new plant, zombie and sun.
    /// </summary>
    void DiffLawn()
    {
        _g.ReadEntities(_read);
        _gen++;
        foreach (var (handle, kind, _, _, _) in _read)
            if (_ids.TryNetId(handle, out var id) && _alive.ContainsKey(id)) _alive[id] = (kind, _gen);
        _gone.Clear();
        foreach (var (id, v) in _alive) if (v.gen != _gen) _gone.Add(id);
        foreach (var id in _gone)
        {
            var kind = _alive[id].kind;
            int how = _ids.TryHandle(id, out var gh) ? _g.HowDied(gh) : 0;
            _alive.Remove(id);
            _armorSent.Remove(id);
            _plantStateSent.Remove(id);
            _ids.Forget(id);
            _net.Broadcast(new Died(_arbiter.NextSeq(), (byte)kind, id, how));
        }
        foreach (var (handle, kind, x, y, _) in _read)
            if (!_ids.TryNetId(handle, out var id) || !_alive.ContainsKey(id)) Register(handle, kind, broadcast: true, x, y);
    }

    ushort Register(int handle, EntityKind kind, bool broadcast, float x = 0, float y = 0)
    {
        var id = _ids.Assign(handle);
        _alive[id] = (kind, _gen);
        if (!broadcast) return id;
        var d = _g.Describe(handle);
        switch (kind)
        {
            case EntityKind.Zombie:
                _net.Broadcast(new ZombieSpawned(_arbiter.NextSeq(), id, d.type, (byte)Math.Max(0, d.row), Quant.Pack(x)));
                break;
            case EntityKind.Sun:
                var s = _g.TryDescribeSun(handle, out var si) ? si : new SunInfo(x, y, d.type, 0, 0, 0, 0, false, 0, 0, x, y, false);
                _net.Broadcast(new SunDropped(_arbiter.NextSeq(), id, Quant.Pack(s.X), Quant.Pack(s.Y), s.Value,
                    (byte)Math.Clamp(s.Col, 0, 255), (byte)Math.Clamp(s.Row, 0, 255), s.ItemType, s.MoveType, s.FreeSet,
                    s.VelX, s.VelY, Quant.Pack(s.StartX), Quant.Pack(s.StartY), s.IsLand));
                break;
            case EntityKind.Bullet:
                if (!_g.TryDescribeBullet(handle, out var b)) break;
                ushort target = b.TargetHandle >= 0 && _ids.TryNetId(b.TargetHandle, out var t) ? t : (ushort)0;
                _net.Broadcast(new BulletSpawned(_arbiter.NextSeq(), id, b.Type, (byte)b.Row, (byte)b.MoveWay, Quant.Pack(b.X), Quant.Pack(b.Y),
                    b.MoveSpeed, b.NormalSpeed, b.TrackSpeed, b.Damage, target, b.FromZombie));
                break;
            default:
                _net.Broadcast(new PlantSpawned(_arbiter.NextSeq(), id, d.type, (byte)d.col, (byte)d.row));
                break;
        }
        return id;
    }

    /// <summary>Armor that changed since it was last sent (new zombies included), 20 times a second at most.</summary>
    void SendArmorChanges()
    {
        List<ArmorEntry>? changed = null;
        foreach (var (handle, kind, _, _, _) in _read)
        {
            if (kind != EntityKind.Zombie || !_ids.TryNetId(handle, out var id) || !_g.TryReadArmor(handle, out int f, out int s)) continue;
            if (_armorSent.TryGetValue(id, out var sent) && sent == (f, s)) continue;
            _armorSent[id] = (f, s);
            (changed ??= new()).Add(new ArmorEntry(id, f, s));
            if (changed.Count >= Codec.MaxArmorEntries) break;
        }
        if (changed != null) _net.Broadcast(new ArmorUpdate(_arbiter.LastSeq, changed.ToArray()));
    }

    /// <summary>Plant star levels and shields that changed since they were last sent (new plants included).</summary>
    void SendPlantStateChanges()
    {
        List<PlantStateEntry>? changed = null;
        foreach (var (handle, kind, _, _, _) in _read)
        {
            if (kind != EntityKind.Plant || !_ids.TryNetId(handle, out var id) || !_g.TryReadPlantState(handle, out int level, out int shield)) continue;
            if (_plantStateSent.TryGetValue(id, out var sent) && sent == (level, shield)) continue;
            _plantStateSent[id] = (level, shield);
            (changed ??= new()).Add(new PlantStateEntry(id, level, shield));
            if (changed.Count >= Codec.MaxPlantStateEntries) break;
        }
        if (changed != null) _net.Broadcast(new PlantStateUpdate(_arbiter.LastSeq, changed.ToArray()));
    }

    void SendAnimSnapshot()
    {
        var entries = new List<AnimEntry>();
        foreach (var (handle, kind, _, _, _) in _read)
        {
            if (kind is not (EntityKind.Plant or EntityKind.Zombie) || entries.Count >= Codec.MaxAnimEntries) continue;
            if (!_ids.TryNetId(handle, out var id) || !_g.TryReadAnim(handle, out var a)) continue;
            float frac = a.NormalizedTime - MathF.Floor(a.NormalizedTime);
            entries.Add(new AnimEntry(id, a.StateHash, (ushort)Math.Round(frac * ushort.MaxValue), (ushort)Math.Clamp(Math.Round(a.Speed * 100), 0, ushort.MaxValue)));
        }
        if (entries.Count > 0) _net.Broadcast(new AnimSnapshot(_arbiter.LastSeq, entries.ToArray()));
    }

    Resync BuildResync()
    {
        var plants = new List<PlantCell>();
        var zombies = new List<ZombieCell>();
        foreach (var (handle, kind, x, _, hp) in _read)
        {
            if (!_ids.TryNetId(handle, out var id)) continue;
            var d = _g.Describe(handle);
            if (kind == EntityKind.Plant && plants.Count < Codec.MaxResyncPlants)
                plants.Add(new PlantCell(id, d.type, (byte)d.col, (byte)d.row, hp));
            else if (kind == EntityKind.Zombie && zombies.Count < Codec.MaxResyncZombies)
                zombies.Add(new ZombieCell(id, d.type, (byte)Math.Max(0, d.row), Quant.Pack(x), hp));
        }
        return new Resync(_arbiter.LastSeq, _g.Sun, plants.ToArray(), zombies.ToArray());
    }
}
