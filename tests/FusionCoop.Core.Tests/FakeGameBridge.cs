using FusionCoop.Core.Protocol;
using FusionCoop.Core.Sync;

namespace FusionCoop.Core.Tests;

/// <summary>
/// A tiny stand-in for the game: a 9x6 lawn, zombies and sun as entities.
/// A plant can go on an empty cell, or fuse onto a cell when (cellType, card) is in <see cref="Fusions"/>.
/// </summary>
public sealed class FakeGameBridge : IGameBridge
{
    public const int Cols = 9, Rows = 6;
    public readonly Dictionary<(int cell, int card), int> Fusions = new();
    public readonly Dictionary<int, int> Costs = new();
    public string GameVersion { get; set; } = "4.2";
    public LevelInfo? CurrentLevel { get; private set; }
    public int Sun { get; set; } = 1000;
    public bool Ended, Won, BackToMenu;
    public float Speed = 1f;
    /// <summary>What each entity's animator plays: (state hash, normalized time, playback speed).</summary>
    public readonly Dictionary<int, AnimInfo> Anims = new();
    public bool TryReadAnim(int handle, out AnimInfo anim) => Anims.TryGetValue(handle, out anim);
    public readonly List<(int handle, AnimInfo anim)> AnimApplied = new();
    /// <summary>Zombie armor: (first: helmet/cone/bucket, second: door/newspaper).</summary>
    public readonly Dictionary<int, (int first, int second)> Armor = new();
    public readonly List<(int handle, int first, int second)> ArmorApplied = new();
    /// <summary>Plant star level and shield health.</summary>
    public readonly Dictionary<int, (int level, int shield)> PlantStates = new();
    public bool TryReadPlantState(int handle, out int level, out int shield)
    {
        (level, shield) = PlantStates.TryGetValue(handle, out var s) ? s : (0, 0);
        return _ents.TryGetValue(handle, out var e) && e.Kind == EntityKind.Plant;
    }
    public void ApplyPlantState(int handle, int level, int shield) => PlantStates[handle] = (level, shield);

    /// <summary>Effects on each entity: type -> (duration, value).</summary>
    public readonly Dictionary<int, Dictionary<int, (float duration, float value)>> Effects = new();
    /// <summary>When set and false, the game's own effects (a snow pea hit) are blocked.</summary>
    public Func<bool>? EffectGate;
    public bool TryLocalEffect(int handle, int type, float duration)
    {
        if (EffectGate != null && !EffectGate()) return false;
        ApplyEffect(handle, type, true, duration, 1f);
        return true;
    }
    public void ApplyEffect(int handle, int effectType, bool added, float duration, float value)
    {
        if (!Effects.TryGetValue(handle, out var fx)) Effects[handle] = fx = new();
        if (added) fx[effectType] = (duration, value); else fx.Remove(effectType);
    }

    public readonly List<(int handle, float flash)> Flashes = new();
    public readonly List<(float x, float y, string text, uint color, byte moveType)> Pops = new();
    public void Flash(int handle, float flash) => Flashes.Add((handle, flash));
    public readonly List<(int wave, bool huge, byte flags, ushort[] sounds, string banner)> Waves = new();
    public void ApplyWave(int wave, bool huge, byte flags, ushort[] sounds, string banner) => Waves.Add((wave, huge, flags, sounds, banner));
    public void ShowNumberPop(float x, float y, string text, uint color, byte moveType) => Pops.Add((x, y, text, color, moveType));
    /// <summary>The game's own hit code flashing something: only allowed when the effect gate is open.</summary>
    public bool TryLocalFlash(int handle)
    {
        if (EffectGate != null && !EffectGate()) return false;
        Flash(handle, 0.1f);
        return true;
    }

    /// <summary>Lanes whose lawn mower has started.</summary>
    public readonly List<int> MowersStarted = new();
    public bool StartMower(int row) { if (MowersStarted.Contains(row)) return false; MowersStarted.Add(row); return true; }
    public bool TryReadArmor(int handle, out int first, out int second)
    {
        (first, second) = Armor.TryGetValue(handle, out var a) ? a : (0, 0);
        return _ents.TryGetValue(handle, out var e) && e.Kind == EntityKind.Zombie;
    }
    public void ApplyArmor(int handle, int first, int second) { Armor[handle] = (first, second); ArmorApplied.Add((handle, first, second)); }
    public void ApplyAnim(int handle, in AnimInfo anim) { Anims[handle] = anim; AnimApplied.Add((handle, anim)); }
    public void SetSpeed(float speed) => Speed = speed;
    /// <summary>When set and false, the game's own spawns are blocked (what the mod's patch does on joiners).</summary>
    public Func<bool>? SpawnGate;
    /// <summary>When set and false, removing plants/zombies is blocked (what the mod's death patch does on joiners).</summary>
    public Func<bool>? DeathGate;
    /// <summary>Like many Fusion zombies: dying drops a sun.</summary>
    public bool DropSunOnZombieDeath;
    bool DeathBlocked => DeathGate != null && !DeathGate();
    public readonly List<string> Log = new();

    readonly int[,] _cell = new int[Cols, Rows];
    readonly int[,] _cellHandle = new int[Cols, Rows];
    readonly Dictionary<int, Ent> _ents = new();
    int _nextHandle = 1;

    public sealed class Ent { public EntityKind Kind; public float X, Y; public long Hp; public int Type; public int Col = -1, Row = -1; public int Value; public BulletInfo Bullet; public SunInfo Sun; }

    /// <summary>Death reasons the host's "game" recorded, by handle (what HowDied reports).</summary>
    public readonly Dictionary<int, int> DeathReasons = new();
    /// <summary>Every Kill this game received: (handle, how).</summary>
    public readonly List<(int handle, int how)> Kills = new();
    /// <summary>Every action this game ran: (handle, actionId).</summary>
    public readonly List<(int handle, int action)> Actions = new();
    /// <summary>When set and false, the game's own actions (an explosion animation event) are blocked.</summary>
    public Func<bool>? ActionGate;

    /// <summary>The fake's "plant" reaching its explode frame by itself.</summary>
    public bool TryLocalAction(int handle, int actionId)
    {
        if (ActionGate != null && !ActionGate()) return false;
        return RunAction(handle, actionId);
    }

    public readonly List<(int handle, byte call, int arg, byte flags)> ZombieCalls = new();
    public bool RunZombieCall(int handle, byte call, int arg, byte flags)
    {
        if (!_ents.ContainsKey(handle)) return false;
        ZombieCalls.Add((handle, call, arg, flags));
        return true;
    }

    public bool RunAction(int handle, int actionId)
    {
        if (!_ents.ContainsKey(handle)) return false;
        Actions.Add((handle, actionId));
        return true;
    }

    public int HowDied(int handle) => DeathReasons.TryGetValue(handle, out var how) ? how : 0;

    public bool TryDescribeSun(int handle, out SunInfo info)
    {
        info = default;
        if (!_ents.TryGetValue(handle, out var e) || e.Kind != EntityKind.Sun) return false;
        info = e.Sun with { X = e.X, Y = e.Y, Value = e.Value };
        return true;
    }

    /// <summary>A bullet the fake's own "plants" fire (on a joiner this is blocked like any self-made spawn).</summary>
    public int FireBullet(in BulletInfo b)
    {
        if (SpawnGate != null && !SpawnGate()) return -1;
        int h = _nextHandle++;
        _ents[h] = new Ent { Kind = EntityKind.Bullet, X = b.X, Y = b.Y, Row = b.Row, Type = b.Type, Hp = b.Damage, Bullet = b };
        return h;
    }

    public int SpawnBullet(in BulletInfo b) => FireBullet(b);

    public bool TryDescribeBullet(int handle, out BulletInfo info)
    {
        info = default;
        if (!_ents.TryGetValue(handle, out var e) || e.Kind != EntityKind.Bullet) return false;
        info = e.Bullet with { X = e.X, Y = e.Y };
        return true;
    }

    public FakeGameBridge()
    {
        for (int c = 0; c < Cols; c++) for (int r = 0; r < Rows; r++) _cell[c, r] = -1;
    }

    public IReadOnlyDictionary<int, Ent> Entities => _ents;
    public int CellType(int col, int row) => _cell[col, row];
    public int CellHandle(int col, int row) => _cell[col, row] < 0 ? -1 : _cellHandle[col, row];

    public bool IsCoopSupported(in LevelInfo level) => level.LevelType == 0;
    public void EnterLevel(in LevelInfo level) { CurrentLevel = level; Log.Add($"enter {level.LevelNumber}"); }
    public int CardCost(int cardId) => Costs.TryGetValue(cardId, out var c) ? c : 100;

    public bool CanPlace(int cardId, int col, int row) =>
        InGrid(col, row) && (_cell[col, row] < 0 || Fusions.ContainsKey((_cell[col, row], cardId)));

    public int Place(int cardId, int col, int row)
    {
        if (!CanPlace(cardId, col, row)) return -1;
        if (_cell[col, row] >= 0 && DeathBlocked) return -1; // fusing removes the old plant
        int type = _cell[col, row] < 0 ? cardId : Fusions[(_cell[col, row], cardId)];
        if (_cell[col, row] >= 0) _ents.Remove(_cellHandle[col, row]); // fusion replaces the old plant
        int h = _nextHandle++;
        _ents[h] = new Ent { Kind = EntityKind.Plant, Type = type, Col = col, Row = row, X = col, Y = row, Hp = 300 };
        _cell[col, row] = type;
        _cellHandle[col, row] = h;
        return h;
    }

    public int SpawnPlant(int plantType, int col, int row)
    {
        if (SpawnGate != null && !SpawnGate()) return -1;
        if (!InGrid(col, row) || _cell[col, row] >= 0) return -1;
        int h = _nextHandle++;
        _ents[h] = new Ent { Kind = EntityKind.Plant, Type = plantType, Col = col, Row = row, X = col, Y = row, Hp = 300 };
        _cell[col, row] = plantType;
        _cellHandle[col, row] = h;
        return h;
    }

    public bool Shovel(int col, int row)
    {
        if (!InGrid(col, row) || _cell[col, row] < 0 || DeathBlocked) return false;
        _ents.Remove(_cellHandle[col, row]);
        _cell[col, row] = -1;
        return true;
    }

    public int CollectSun(int handle)
    {
        if (!_ents.TryGetValue(handle, out var e) || e.Kind != EntityKind.Sun) return -1;
        _ents.Remove(handle);
        return e.Value;
    }

    public int SpawnZombie(int zombieType, int row, float x)
    {
        if (SpawnGate != null && !SpawnGate()) return -1;
        int h = _nextHandle++;
        _ents[h] = new Ent { Kind = EntityKind.Zombie, Type = zombieType, Row = row, X = x, Y = row, Hp = 270 };
        return h;
    }

    public int SpawnSun(float x, float y, int value) => SpawnSun(new SunInfo(x, y, value, 0, 0, 0, 0, false, 0, 0, x, y, false));

    public int SpawnSun(in SunInfo s)
    {
        if (SpawnGate != null && !SpawnGate()) return -1;
        int h = _nextHandle++;
        _ents[h] = new Ent { Kind = EntityKind.Sun, X = s.X, Y = s.Y, Value = s.Value, Sun = s };
        return h;
    }

    public void Kill(EntityKind kind, int handle) => Kill(kind, handle, 0);

    public void Kill(EntityKind kind, int handle, int how)
    {
        Kills.Add((handle, how));
        if (!_ents.TryGetValue(handle, out var e) || e.Kind != kind) return;
        if (kind != EntityKind.Sun && DeathBlocked) return;
        if (kind == EntityKind.Zombie && DropSunOnZombieDeath) SpawnSun(e.X, e.Y, 25);
        if (kind == EntityKind.Plant && e.Col >= 0 && _cellHandle[e.Col, e.Row] == handle) _cell[e.Col, e.Row] = -1;
        _ents.Remove(handle);
    }

    public void ReadEntities(List<(int handle, EntityKind kind, float x, float y, long hp)> into)
    {
        into.Clear();
        foreach (var (h, e) in _ents) into.Add((h, e.Kind, e.X, e.Y, e.Hp));
    }

    public void ApplyCorrection(int handle, float x, float y, long hp)
    {
        if (!_ents.TryGetValue(handle, out var e)) return;
        e.X = x; e.Y = y; e.Hp = hp;
    }

    public IEnumerable<(int col, int row, int plantType)> PlantGrid()
    {
        for (int c = 0; c < Cols; c++)
            for (int r = 0; r < Rows; r++)
                if (_cell[c, r] >= 0) yield return (c, r, _cell[c, r]);
    }

    public int ZombieCount => _ents.Values.Count(e => e.Kind == EntityKind.Zombie);

    public void EndLevel(bool won) { Ended = true; Won = won; CurrentLevel = null; }

    public void ReturnToMenu() { BackToMenu = true; CurrentLevel = null; }

    public (int type, int col, int row) Describe(int handle) =>
        _ents.TryGetValue(handle, out var e)
            ? (e.Kind == EntityKind.Sun ? e.Value : e.Type, e.Kind == EntityKind.Plant ? e.Col : -1, e.Kind == EntityKind.Sun ? -1 : e.Row)
            : (-1, -1, -1);

    static bool InGrid(int col, int row) => col >= 0 && col < Cols && row >= 0 && row < Rows;
}
