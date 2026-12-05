using System;
using System.Collections.Generic;
using System.Linq;
using FusionCoop.Core.Protocol;
using FusionCoop.Core.Sync;
using Il2Cpp;
using Il2CppPlaceRule;
using UnityEngine;

namespace FusionCoop.Game;

/// <summary>
/// IGameBridge over PvZ Fusion 4.1 (members from docs/notes/4.1-survey.md). Game thread only.
/// Handles are small non-negative numbers the bridge hands out per level (Unity's own instance ids are
/// negative for objects made during play, and the session treats a negative handle as "failed").
/// </summary>
internal sealed class GameBridge : IGameBridge
{
    /// <summary>Sun coin types (NormalSun, BigSun, SmallSun, LittleSun, BlueSun, SmallBlueSun).</summary>
    static readonly HashSet<int> SunTypes = new() { 0, 1, 2, 13, 53, 54 };

    readonly Dictionary<int, Plant> _plants = new();
    readonly Dictionary<int, Zombie> _zombies = new();
    readonly Dictionary<int, CoinSun> _suns = new();
    readonly Dictionary<int, Bullet> _bullets = new();
    readonly Dictionary<int, int> _handleOfId = new();
    readonly Dictionary<int, int> _howDied = new();
    readonly Dictionary<int, SunInfo> _sunArgs = new();

    /// <summary>Death reasons beyond the game's own Plant.DieReason values.</summary>
    public const int Crushed = 1000, Ash = 2000;
    int _nextHandle;

    /// <summary>Set while the bridge enters or ends a level for the host, so the joiner's level patches let it through.</summary>
    public static bool ActingForHost;
    /// <summary>Set while the bridge itself removes something (resync, refusing a self-made plant).</summary>
    public static bool InternalKill;
    /// <summary>The level's game speed, which every player keeps while the level runs.</summary>
    public float LevelSpeed { get; set; } = 1f;

    public string GameVersion => Application.version;

    /// <summary>Joiner: the host's speed, 0 while the host is paused (applied at once, so a pause and its end are too).</summary>
    public void SetSpeed(float speed)
    {
        LevelSpeed = speed;
        Time.timeScale = speed;
    }

    public void ApplyAnim(int handle, in AnimInfo anim)
    {
        Entity? e = _zombies.TryGetValue(handle, out var z) && z != null ? z : _plants.TryGetValue(handle, out var p) && p != null ? p : null;
        var a = e == null ? null : e.anim;
        if (a == null || !a.isActiveAndEnabled) return;
        a.speed = anim.Speed;
        a.Play(anim.StateHash, 0, anim.NormalizedTime);
    }

    /// <summary>Joiner: the host's status effect, through the game's own effect code (speed, tint and overlays follow).</summary>
    public void ApplyEffect(int handle, int effectType, bool added, float duration, float value) => Safe(nameof(ApplyEffect), () =>
    {
        var type = (EffectType)effectType;
        if (Prefs.DevStats.Value) Log.Info($"[effect] {type} {(added ? "on" : "off")} #{handle} as on the host");
        if (_zombies.TryGetValue(handle, out var z) && z != null)
        {
            if (added) EffectManager.SetEffect(z, type, duration, value); else z.RemoveBuff(type);
        }
        else if (_plants.TryGetValue(handle, out var p) && p != null)
        {
            if (added) EffectManager.SetEffect(p, type, duration, value); else p.RemoveBuff(type);
        }
        return 0;
    }, 0);

    public bool TryReadPlantState(int handle, out int level, out int shield)
    {
        level = shield = 0;
        if (!_plants.TryGetValue(handle, out var p) || p == null) return false;
        level = p.theLevel;
        shield = p.theShieldHealth;
        return true;
    }

    /// <summary>Joiner: the host's star level through the game's own (free) upgrade, so the star-up shows; and its shield.</summary>
    public void ApplyPlantState(int handle, int level, int shield)
    {
        if (!_plants.TryGetValue(handle, out var p) || p == null) return;
        if (level > p.theLevel) Safe("upgrade", () => p.Upgrade(level, true, false), false);
        if (p.theLevel != level) p.theLevel = level;
        if (p.theShieldHealth != shield) p.theShieldHealth = shield;
    }

    /// <summary>Joiner: the host's mind control, garlic lane or lane change, through the zombie's own (virtual) method.</summary>
    public bool RunZombieCall(int handle, byte call, int arg, byte flags) => Safe(nameof(RunZombieCall), () =>
    {
        if (!_zombies.TryGetValue(handle, out var z) || z == null) return false;
        switch (call)
        {
            case ZombieCalls.MindControl:
                if (!z.isMindControlled) z.SetMindControl(arg);
                break;
            case ZombieCalls.Garliced when arg is >= 0 and < 16:
                z.Garliced((flags & 1) != 0, (flags & 2) != 0);
                // Garliced picks a random lane and calls ChangeRow (lane and draw layer) itself: the host's lane wins
                if (z.theZombieRow != arg) z.ChangeRow(arg, true);
                z.theZombieRow = arg;
                break;
            case ZombieCalls.ChangeRow when arg is >= 0 and < 16:
                z.ChangeRow(arg, (flags & 1) != 0);
                break;
            default:
                return false;
        }
        Log.Info($"[zombie] call {call} arg {arg} on {z.theZombieType} as on the host, now lane {z.theZombieRow}");
        return true;
    }, false);

    /// <summary>Joiner: the host's hit: a zombie flashes as long as the host's does; a plant flashes once.</summary>
    /// <summary>Dev counters: hits and numbers sent (host) or shown for the host (joiner); the last zombie flash time.</summary>
    internal static int Hits, Pops;
    internal static float LastFlash;

    public void Flash(int handle, float flash) => Safe(nameof(Flash), () =>
    {
        Hits++;
        if (flash > 0) LastFlash = flash;
        if (_zombies.TryGetValue(handle, out var z) && z != null) z.flashTime = flash;
        else if (_plants.TryGetValue(handle, out var p) && p != null) p.FlashOnce();
        return 0;
    }, 0);

    /// <summary>Joiner: the host's damage number, through the game's own pop-up code.</summary>
    public void ShowNumberPop(float x, float y, string text, uint color, byte moveType) => Safe(nameof(ShowNumberPop), () =>
    {
        if (NumberPopManager.Instance is not { } pops || Board.Instance == null) return 0;
        if (GameAPP.config is { damagePop: false }) return 0; // this player turned damage numbers off
        Pops++;
        var c = new Color((color >> 24 & 255) / 255f, (color >> 16 & 255) / 255f, (color >> 8 & 255) / 255f, (color & 255) / 255f);
        pops.SetPopUp(Board.Instance, new Vector2(x, y), text, c, (NumberPopManager.MoveType)moveType);
        return 0;
    }, 0);

    /// <summary>Joiner: the host's wave cue: wave number for the progress bar, the wave event, sounds, snow and banner.</summary>
    public void ApplyWave(int wave, bool huge, byte flags, ushort[] sounds, string banner) => Safe(nameof(ApplyWave), () =>
    {
        if (Board.Instance is not { } b) return 0;
        b.theWave = wave;
        b.isHugeWave = huge;
        if ((flags & WaveFlags.WaveAdded) != 0) EventManager.TriggerEvent(GameEvent.BoardWaveAdd);
        if ((flags & WaveFlags.BigSnow) != 0) SnowMap.Instance?.BigSnow();
        foreach (var s in sounds) GameAPP.PlaySound(s);
        // only the game's own wave banners (the host names one; nothing else gets loaded)
        if (banner.EndsWith("WavePrefab") && banner.All(char.IsLetterOrDigit) && Resources.Load<GameObject>("Board/RSP/" + banner) is { } prefab)
        {
            var go = UnityEngine.Object.Instantiate(prefab);
            go.name = banner;
            go.transform.SetParent(b.transform);
        }
        Log.Info($"[wave] {wave}{(huge ? " huge" : "")} as on the host {banner}");
        return 0;
    }, 0);

    /// <summary>Joiner: start this lane's mower because the host's started (its own contact never starts it).</summary>
    public bool StartMower(int row) => Safe(nameof(StartMower), () =>
    {
        var board = Board.Instance;
        if (board == null) return false;
        foreach (var m in board.mowerArray)
        {
            if (m == null || m.started || m.theMowerRow != row) continue;
            ActingForHost = true;
            try { m.StartMove(); }
            finally { ActingForHost = false; }
            return true;
        }
        return false;
    }, false);

    public bool TryReadArmor(int handle, out int first, out int second)
    {
        first = second = 0;
        if (!_zombies.TryGetValue(handle, out var z) || z == null) return false;
        first = z.theFirstArmorHealth;
        second = z.theSecondArmorHealth;
        return true;
    }

    /// <summary>Joiner: the host's armor damage, replayed through the zombie's own armor methods so it cracks and falls the same.</summary>
    public void ApplyArmor(int handle, int first, int second)
    {
        if (!_zombies.TryGetValue(handle, out var z) || z == null) return;
        int f = z.theFirstArmorHealth, s = z.theSecondArmorHealth;
        if (first < f) Safe("armor 1", () => z.FirstArmorTakeDamage(f - first), 0);
        if (second < s) Safe("armor 2", () => z.SecondArmorTakeDamage(s - second), 0);
        if (z.theFirstArmorHealth != first) z.theFirstArmorHealth = first;
        if (z.theSecondArmorHealth != second) z.theSecondArmorHealth = second;
    }

    public bool TryReadAnim(int handle, out AnimInfo anim)
    {
        anim = default;
        Entity? e = _zombies.TryGetValue(handle, out var z) && z != null ? z : _plants.TryGetValue(handle, out var p) && p != null ? p : null;
        var a = e == null ? null : e.anim;
        if (a == null || !a.isActiveAndEnabled) return false;
        var st = a.GetCurrentAnimatorStateInfo(0);
        anim = new AnimInfo(st.fullPathHash, st.normalizedTime, a.speed);
        return true;
    }

    /// <summary>The game's fastest speed option (GameSpeedMgr.Gears), 3 if the list isn't available.</summary>
    public static float MaxGear()
    {
        try
        {
            var gears = GameSpeedMgr.Gears;
            float max = 0;
            if (gears != null) foreach (var g in gears) max = Math.Max(max, g);
            return max > 0 ? max : 3f;
        }
        catch (Exception) { return 3f; }
    }

    public LevelInfo? CurrentLevel =>
        Board.Instance == null ? null
        : new LevelInfo((int)GameAPP.theBoardType, GameAPP.theBoardLevel, 0, Time.timeScale > 0 ? Time.timeScale : 1f, Array.Empty<byte>());

    public bool IsCoopSupported(in LevelInfo level)
    {
        var type = (LevelType)level.LevelType;
        if (type != LevelType.Advanture && !(type == LevelType.NewAdvanture && level.LevelNumber < 1000)) return false;
        var board = Board.Instance;
        if (board == null) return false;
        var t = board.boardTag;
        bool special = t.isConvey || t.isBoss || t.isBoss2 || t.snowBoss || t.HorseBoss || t.imZombieBoss || t.isHammerZombie
            || t.isSquash || t.isTravel || t.isIZ || t.isShooting || t.isBejeweled || t.isChess || t.is2048 || t.isScaryPot
            || t.isTowerDefence || t.isSeedRain || t.isRandomMix || t.isSuperRandom || t.isEndless || t.isTreasure || t.isGarden
            || t.isTutor || t.disableSelectCard || t.isBigMap;
        return !special && ConveyManager.Instance == null;
    }

    /// <summary>New level: forget every handle (they are never reused within a level).</summary>
    public void ResetHandles()
    {
        _plants.Clear();
        _zombies.Clear();
        _suns.Clear();
        _bullets.Clear();
        _handleOfId.Clear();
        _howDied.Clear();
        _sunArgs.Clear();
        _nextHandle = 0;
    }

    /// <summary>Host: remember how this one died. Ash and crushed are kept even if a plain Die follows.</summary>
    public void RecordDeath(UnityEngine.Object o, int how, bool special)
    {
        int h = HandleOf(o);
        if (special || !_howDied.TryGetValue(h, out var old) || (old != Ash && old != Crushed)) _howDied[h] = how;
    }

    public int HowDied(int handle) => _howDied.TryGetValue(handle, out var how) ? how : 0;

    public bool RunAction(int handle, int actionId)
    {
        Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase? target =
            _plants.TryGetValue(handle, out var p) && p != null ? p
            : _zombies.TryGetValue(handle, out var z) && z != null ? z : null;
        return target != null && Hooks.ActionHooks.Run(target, actionId);
    }

    /// <summary>Bullets come from a pool, so one object is many bullets over time: each SetBullet starts a new handle.</summary>
    public void OnBulletCreated(Bullet b)
    {
        _handleOfId.Remove(b.GetInstanceID());
        _bullets[HandleOf(b)] = b;
    }

    internal int HandleOf(UnityEngine.Object o)
    {
        int id = o.GetInstanceID();
        if (!_handleOfId.TryGetValue(id, out int h)) _handleOfId[id] = h = _nextHandle++;
        return h;
    }

    public void EnterLevel(in LevelInfo level)
    {
        ResetHandles();
        LevelSpeed = level.Speed;
        ActingForHost = true;
        try
        {
            if (Board.Instance != null) Board.Instance.Die();
            UIMgr.EnterGame((LevelType)level.LevelType, level.LevelNumber, -1, null);
        }
        finally { ActingForHost = false; }
    }

    public int Sun
    {
        get => Board.Instance != null ? Board.Instance.theSun : 0;
        set { if (Board.Instance != null) Board.Instance.theSun = value; }
    }

    public int CardCost(int cardId)
    {
        var data = PlantDataManager.GetPlantData((PlantType)cardId);
        return data != null ? data.cost : 0;
    }

    public bool CanPlace(int cardId, int col, int row)
    {
        var board = Board.Instance;
        if (board == null) return false;
        var type = (PlantType)cardId;
        if (PlaceManager.CanPlace(col, row, type)) return true;
        var there = Lawnf.GetPlant(col, row, board);
        return there != null && MixData.TryGetMix(there.thePlantType, type, out _, true);
    }

    /// <summary>Host, for a joiner's request: fuse onto the plant there when a recipe exists, otherwise plant.</summary>
    public int Place(int cardId, int col, int row) => Safe(nameof(Place), () =>
    {
        var board = Board.Instance;
        if (board == null || CreatePlant.Instance == null) return -1;
        var type = (PlantType)cardId;
        var there = Lawnf.GetPlant(col, row, board);
        var made = there != null && MixData.TryGetMix(there.thePlantType, type, out _, true)
            ? CreatePlant.Instance.CheckMix(col, row, type, null)
            : CreatePlant.Instance.SetPlant(col, row, type, null, default, false, true, null, null);
        if (made == null) Log.Debug($"Place {type} at {col},{row} made nothing ({Why(col, row)})");
        return Track(made);
    }, -1);

    public bool Shovel(int col, int row)
    {
        var plant = Board.Instance == null ? null : Lawnf.GetPlant(col, row, Board.Instance);
        if (plant == null) return false;
        plant.Die(Plant.DieReason.ByShovel);
        return true;
    }

    public int CollectSun(int handle)
    {
        if (!_suns.TryGetValue(handle, out var sun) || sun == null) return -1;
        int value = sun.sunPrice;
        _suns.Remove(handle);
        sun.Die();
        return value;
    }

    public int SpawnZombie(int zombieType, int row, float x) => Safe(nameof(SpawnZombie), () =>
    {
        if (CreateZombie.Instance == null) return -1;
        var z = CreateZombie.Instance.SetZombie(row, (ZombieType)zombieType, x, false, false);
        if (z == null) Log.Debug($"SpawnZombie {(ZombieType)zombieType} row {row} x {x:F2} made nothing (status {GameAPP.theGameStatus})");
        return Track(z);
    }, -1);

    /// <summary>Joiner: the host's exact SetCoin call, so the sun appears and falls the same way.</summary>
    public int SpawnSun(in SunInfo s)
    {
        var a = s;
        return Safe(nameof(SpawnSun), () =>
        {
            if (CreateItem.Instance == null) return -1;
            var go = CreateItem.Instance.SetCoin(a.Col, a.Row, a.ItemType, a.MoveType, new Vector3(a.X, a.Y, 0f), a.FreeSet);
            var sun = go == null ? null : go.GetComponent<CoinSun>();
            if (sun == null) return -1;
            sun.sunPrice = a.Value;
            var p = sun.transform.position;
            sun.transform.position = new Vector3(a.X, a.Y, p.z);  // where the host's sun is now
            sun.velocity = new Vector2(a.VelX, a.VelY);             // the arc its maker picked on the host
            sun.startPosition = new Vector2(a.StartX, a.StartY);
            sun.isLand = a.IsLand;
            return Track(sun);
        }, -1);
    }

    public bool TryDescribeSun(int handle, out SunInfo info)
    {
        info = default;
        if (!_sunArgs.TryGetValue(handle, out var args) || !_suns.TryGetValue(handle, out var sun) || sun == null) return false;
        var pos = sun.transform.position;
        info = args with
        {
            X = pos.x, Y = pos.y, Value = sun.sunPrice,
            VelX = sun.velocity.x, VelY = sun.velocity.y, StartX = sun.startPosition.x, StartY = sun.startPosition.y, IsLand = sun.isLand,
        };
        return true;
    }

    public int SpawnPlant(int plantType, int col, int row) => Safe(nameof(SpawnPlant), () =>
    {
        if (CreatePlant.Instance == null) return -1;
        var p = CreatePlant.Instance.SetPlant(col, row, (PlantType)plantType, null, default, true, false, null, null);
        if (p == null) Log.Debug($"SpawnPlant {(PlantType)plantType} at {col},{row} made nothing ({Why(col, row)})");
        return Track(p);
    }, -1);

    static string Why(int col, int row)
    {
        var board = Board.Instance;
        var there = board == null ? null : Lawnf.GetPlant(col, row, board);
        return $"status {GameAPP.theGameStatus}, cell has {(there == null ? "nothing" : there.thePlantType.ToString())}";
    }

    static string FirstLine(string s) { int i = s.IndexOf((char)10); return i < 0 ? s : s[..i]; }

    /// <summary>Game calls can throw (a null inside native code). Never let that break the session's tick.</summary>
    static T Safe<T>(string what, Func<T> call, T fallback)
    {
        try { return call(); }
        catch (Exception e) { Log.Warn($"{what} failed: {e.GetType().Name}: {FirstLine(e.Message)}"); return fallback; }
    }

    public void Kill(EntityKind kind, int handle, int how)
    {
        switch (kind)
        {
            case EntityKind.Plant when _plants.Remove(handle, out var p) && p != null: KillPlant(p, how); break;
            case EntityKind.Zombie when (_zombies.Remove(handle, out var z) && z != null) || (z = FindZombie(handle)) != null: KillZombie(z, how); break;
            case EntityKind.Zombie: Log.Warn($"[death] no zombie for handle {handle} (how {how})"); break;
            case EntityKind.Sun when _suns.Remove(handle, out var s) && s != null: s.Die(); break;
            case EntityKind.Bullet when _bullets.Remove(handle, out var b) && b != null && !b.dying: b.Die(); break;
        }
    }

    /// <summary>A zombie no longer listed by ReadEntities (dying here already): look it up on the board.</summary>
    Zombie? FindZombie(int handle)
    {
        if (Board.Instance == null) return null;
        foreach (var z in Board.Instance.zombieArray)
            if (z != null && HandleOf(z) == handle) return z;
        return null;
    }

    static bool Dying(Zombie z) => z.theStatus == ZombieStatus.Dying;

    /// <summary>
    /// The host's zombie started dying: so does this one, with its own death animation, and the game takes it off
    /// the board when that ends, as on the host. Only a zombie that was already dying here (its own death started
    /// and Die was blocked) ignores Die: that one is taken off the board here.
    /// </summary>
    static void KillZombie(Zombie z, int how)
    {
        bool wasDying = Dying(z);
        if (how != 0) Log.Debug($"[death] zombie {z.theZombieType} dies as on the host (how {how})");
        if (how == Ash) Safe("ash", () => { z.ForceCarred(PlantType.Nothing); return 0; }, 0); // the ash effect, as on the host
        z.Die(how == Ash ? 0 : how);
        if (z == null || !wasDying || Board.Instance == null || !Board.Instance.zombieArray.Contains(z)) return;
        Log.Info($"[death] {z.theZombieType} was already dying here: taken off the board");
        z.RemoveFromLink();
        Board.Instance.zombieArray.Remove(z); // Destroy only lands at the end of the frame
        UnityEngine.Object.Destroy(z.gameObject);
    }

    static void KillPlant(Plant p, int how)
    {
        if (how == Crushed) Safe("crush", () => { p.Crashed(0, 0, null); return 0; }, 0); // flattened, as on the host
        if (p != null && !p.dying) p.Die(Enum.IsDefined(typeof(Plant.DieReason), how) ? (Plant.DieReason)how : Plant.DieReason.Default);
    }

    public void ReadEntities(List<(int handle, EntityKind kind, float x, float y, long hp)> into)
    {
        into.Clear();
        _plants.Clear();
        _zombies.Clear();
        var board = Board.Instance;
        if (board == null) return;
        foreach (var p in board.boardEntity.plantArray)
        {
            if (p == null || p.dying) continue;
            int h = HandleOf(p);
            _plants[h] = p;
            var pos = p.transform.position;
            into.Add((h, EntityKind.Plant, pos.x, pos.y, p.thePlantHealth));
        }
        foreach (var z in board.zombieArray)
        {
            // a dying zombie is still on the board for its death animation, but it no longer counts: its death is
            // announced when it starts, so every screen plays it together
            if (z == null || z.isPreview || Dying(z)) continue;
            int h = HandleOf(z);
            _zombies[h] = z;
            var pos = z.transform.position;
            into.Add((h, EntityKind.Zombie, pos.x, pos.y, z.theHealth));
        }
        _bullets.Clear();
        foreach (var b in board.boardEntity.bulletArray)
        {
            if (b == null || b.dying) continue;
            int h = HandleOf(b);
            _bullets[h] = b;
            var pos = b.transform.position;
            into.Add((h, EntityKind.Bullet, pos.x, pos.y, b.Damage));
        }
        PruneSuns();
        foreach (var (h, s) in _suns)
        {
            var pos = s.transform.position;
            into.Add((h, EntityKind.Sun, pos.x, pos.y, s.sunPrice));
        }
    }

    public bool TryDescribeBullet(int handle, out BulletInfo info)
    {
        info = default;
        if (!_bullets.TryGetValue(handle, out var b) || b == null) return false;
        var pos = b.transform.position;
        var target = b.targetZombie;
        info = new BulletInfo((int)b.theBulletType, b.theBulletRow, (int)b.MoveWay, pos.x, pos.y, b.moveSpeed, b.normalSpeed, b.trackSpeed,
            b.Damage, target == null ? -1 : HandleOf(target), b.shootByZombie);
        return true;
    }

    public int SpawnBullet(in BulletInfo info)
    {
        var copy = info;
        return Safe(nameof(SpawnBullet), () =>
        {
            if (CreateBullet.Instance == null) return -1;
            var b = CreateBullet.Instance.SetBullet(copy.X, copy.Y, copy.Row, (BulletType)copy.Type, (BulletMoveWay)copy.MoveWay, copy.FromZombie);
            if (b == null) return -1;
            b.moveSpeed = copy.MoveSpeed;
            b.normalSpeed = copy.NormalSpeed;
            b.trackSpeed = copy.TrackSpeed;
            b.Damage = copy.Damage;
            b.shootByZombie = copy.FromZombie;
            if (copy.TargetHandle >= 0 && _zombies.TryGetValue(copy.TargetHandle, out var z) && z != null) b.targetZombie = z;
            return HandleOf(b); // the SetBullet patch already gave it a fresh handle
        }, -1);
    }

    public void ApplyCorrection(int handle, float x, float y, long hp)
    {
        if (_zombies.TryGetValue(handle, out var z) && z != null)
        {
            var pos = z.transform.position;
            z.transform.position = new Vector3(x, y, pos.z);
            long mine = z.theHealth;
            // At 0 this game would start the zombie's death by itself, blocked halfway: the host's Died kills it.
            if (hp < 1) hp = 1;
            // the host's damage, replayed the game's way so arms and heads drop the same
            if (hp < mine && hp > 0) Safe("body damage", () => { z.BodyTakeDamage((int)Math.Min(mine - hp, int.MaxValue)); return 0; }, 0);
            if (z.theHealth != hp) z.theHealth = hp;
        }
        else if (_plants.TryGetValue(handle, out var p) && p != null)
        {
            int target = (int)Math.Clamp(hp, int.MinValue, int.MaxValue); // plants don't move
            if (p.thePlantHealth == target) return;
            p.thePlantHealth = target;
            Safe("plant sprite", () => { p.ReplaceSprite(); return 0; }, 0); // Wall-nut cracks and the like follow the health
        }
        else if (_suns.TryGetValue(handle, out var s) && s != null)
        {
            var pos = s.transform.position;
            s.transform.position = new Vector3(x, y, pos.z); // you click suns where you see them
        }
    }

    public IEnumerable<(int col, int row, int plantType)> PlantGrid()
    {
        var board = Board.Instance;
        if (board == null) yield break;
        foreach (var p in board.boardEntity.plantArray)
            if (p != null && !p.dying) yield return (p.thePlantColumn, p.thePlantRow, (int)p.thePlantType);
    }

    public int ZombieCount
    {
        get
        {
            var board = Board.Instance;
            if (board == null) return 0;
            int n = 0;
            foreach (var z in board.zombieArray) if (z != null && !z.isPreview && !Dying(z)) n++;
            return n;
        }
    }

    public (int type, int col, int row) Describe(int handle)
    {
        if (_plants.TryGetValue(handle, out var p) && p != null) return ((int)p.thePlantType, p.thePlantColumn, p.thePlantRow);
        if (_zombies.TryGetValue(handle, out var z) && z != null) return ((int)z.theZombieType, -1, z.theZombieRow);
        if (_suns.TryGetValue(handle, out var s) && s != null) return (s.sunPrice, -1, -1);
        if (_bullets.TryGetValue(handle, out var b) && b != null) return ((int)b.theBulletType, (int)b.MoveWay, b.theBulletRow);
        return (-1, -1, -1);
    }

    public void EndLevel(bool won)
    {
        ActingForHost = true;
        try
        {
            if (won && Board.Instance != null) Lawnf.SetAward(Board.Instance, Vector2.zero, false, false);
            else if (!won) UIMgr.EnterLoseMenu("");
        }
        finally { ActingForHost = false; }
    }

    public void ReturnToMenu()
    {
        ActingForHost = true;
        try
        {
            if (Board.Instance != null) Board.Instance.Die();
            UIMgr.EnterMainMenu();
        }
        finally { ActingForHost = false; }
    }

    /// <summary>One line per zombie on the board, for diagnosing desyncs.</summary>
    public string DumpZombies()
    {
        var board = Board.Instance;
        if (board == null) return "no board";
        var parts = new List<string>();
        foreach (var z in board.zombieArray)
        {
            if (z == null) { parts.Add("null"); continue; }
            parts.Add($"{z.theZombieType}@r{z.theZombieRow} x={z.transform.position.x:F2} hp={z.theHealth} alive={z.Alive} status={z.theStatus}{(z.isPreview ? " preview" : "")}");
        }
        return parts.Count == 0 ? "none" : string.Join(" | ", parts);
    }

    /// <summary>Called by the SetCoin patch for every coin; keeps the suns (there is no board list of them) and the call's arguments.</summary>
    public void OnCoinCreated(GameObject coin, int col, int row, int itemType, int moveType, Vector3 pos, bool freeSet)
    {
        var sun = coin == null ? null : coin.GetComponent<CoinSun>();
        if (sun == null || !SunTypes.Contains(sun.theCoinType)) return;
        int h = HandleOf(sun);
        _suns[h] = sun;
        _sunArgs[h] = new SunInfo(pos.x, pos.y, sun.sunPrice, col, row, itemType, moveType, freeSet, 0, 0, pos.x, pos.y, false);
    }

    public bool TryHandle(CoinSun sun, out int handle)
    {
        handle = sun == null ? -1 : HandleOf(sun);
        return handle >= 0 && _suns.ContainsKey(handle);
    }

    public static bool IsSunCoin(GameObject coin)
    {
        var sun = coin == null ? null : coin.GetComponent<CoinSun>();
        return sun != null && SunTypes.Contains(sun.theCoinType);
    }

    /// <summary>Plants the host has unlocked, sent to joiners for their card pick.</summary>
    public int[] UnlockedPlants() =>
        Enum.GetValues<PlantType>().Where(t => (int)t >= 0 && SafeUnlocked(t)).Select(t => (int)t).Distinct().ToArray();

    static bool SafeUnlocked(PlantType t)
    {
        try { return PlantDataManager.IsUnlocked(t); }
        catch (Exception) { return false; }
    }

    void PruneSuns()
    {
        List<int>? dead = null;
        foreach (var (h, s) in _suns) if (s == null) (dead ??= new()).Add(h);
        if (dead != null) foreach (var h in dead) _suns.Remove(h);
    }

    int Track(Plant? p)
    {
        if (p == null) return -1;
        int h = HandleOf(p);
        _plants[h] = p;
        return h;
    }

    int Track(Zombie? z)
    {
        if (z == null) return -1;
        int h = HandleOf(z);
        _zombies[h] = z;
        return h;
    }

    int Track(CoinSun s)
    {
        int h = HandleOf(s);
        _suns[h] = s;
        return h;
    }
}
