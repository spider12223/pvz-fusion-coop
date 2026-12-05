using FusionCoop.Core.Protocol;

namespace FusionCoop.Core.Sync;

public readonly record struct LevelInfo(int LevelType, int LevelNumber, int Seed, float Speed, byte[] WaveBlob);

/// <summary>
/// A sun as the host's game made it: position, value, the exact SetCoin arguments, and the motion its maker
/// set right after (a sunflower's random arc), so it flies and lands the same way everywhere.
/// </summary>
public readonly record struct SunInfo(float X, float Y, int Value, int Col, int Row, int ItemType, int MoveType, bool FreeSet,
    float VelX, float VelY, float StartX, float StartY, bool IsLand);

/// <summary>What an entity's animator plays: the state, how far into it (cycles), and the playback speed.</summary>
public readonly record struct AnimInfo(int StateHash, float NormalizedTime, float Speed);

/// <summary>Everything needed to fly a bullet the same way in every game. TargetHandle -1 = no homing target.</summary>
public readonly record struct BulletInfo(int Type, int Row, int MoveWay, float X, float Y, float MoveSpeed, float NormalSpeed,
    float TrackSpeed, int Damage, int TargetHandle, bool FromZombie);

/// <summary>
/// Everything the co-op logic needs from the game. Implemented over 4.2's classes by the mod,
/// and by a fake in tests. Called only on the game thread. Handles are local ints chosen by the bridge:
/// always 0 or more and never reused within a level; -1 means "failed".
/// Sun accounting belongs to the session: <see cref="Place"/> never charges sun and
/// <see cref="CollectSun"/> never adds it; the caller does both through <see cref="Sun"/>.
/// </summary>
public interface IGameBridge
{
    string GameVersion { get; }
    LevelInfo? CurrentLevel { get; }
    bool IsCoopSupported(in LevelInfo level);
    /// <summary>Joiner: open the level the host entered.</summary>
    void EnterLevel(in LevelInfo level);
    int Sun { get; set; }
    int CardCost(int cardId);
    /// <summary>True when the card can go on that cell now, including fusing onto the plant there.</summary>
    bool CanPlace(int cardId, int col, int row);
    /// <summary>Places (or fuses) without charging sun. Returns the new plant's handle, or -1.
    /// On an empty cell any plant type id works, including fused types (used by resync).</summary>
    int Place(int cardId, int col, int row);
    bool Shovel(int col, int row);
    /// <summary>Removes the sun without adding it. Returns its value, or -1 if it is already gone.</summary>
    int CollectSun(int handle);
    /// <summary>Joiner: create a zombie because the host said so.</summary>
    int SpawnZombie(int zombieType, int row, float x);
    int SpawnSun(in SunInfo sun);
    bool TryDescribeSun(int handle, out SunInfo sun);
    /// <summary>Joiner: create exactly this plant type (no fusion, no sun) because the host's game made it. -1 if it can't.</summary>
    int SpawnPlant(int plantType, int col, int row);
    /// <summary>Joiner: fire exactly this bullet because the host's game fired it. -1 if it can't.</summary>
    int SpawnBullet(in BulletInfo bullet);
    bool TryDescribeBullet(int handle, out BulletInfo bullet);
    /// <summary>Removes it the way the host's copy went: how = the game's death reason (see <see cref="HowDied"/>).</summary>
    void Kill(EntityKind kind, int handle, int how);
    /// <summary>Host: how this entity died (its death reason), recorded when it died. 0 = normal.</summary>
    int HowDied(int handle);
    /// <summary>Joiner: run the one-off action the host's copy ran (an explosion). False if this game can't.</summary>
    bool RunAction(int handle, int actionId);
    /// <summary>Joiner: run the host's zombie call (<see cref="ZombieCalls"/>) on this zombie. False if it could not.</summary>
    bool RunZombieCall(int handle, byte call, int arg, byte flags);
    /// <summary>Joiner: play at this game speed (the host's).</summary>
    void SetSpeed(float speed);
    /// <summary>Dev builds: what this plant's or zombie's animator is playing.</summary>
    bool TryReadAnim(int handle, out AnimInfo anim);
    /// <summary>Joiner: play the host's animation state, from the host's point in it, at the host's speed.</summary>
    void ApplyAnim(int handle, in AnimInfo anim);
    /// <summary>A zombie's armor health left: first = helmet/cone/bucket, second = door/newspaper. False if not a zombie.</summary>
    bool TryReadArmor(int handle, out int first, out int second);
    /// <summary>Joiner: bring a zombie's armor to the host's values the game's own way (damage replayed, so it cracks and falls the same).</summary>
    void ApplyArmor(int handle, int first, int second);
    /// <summary>Joiner: start this lane's lawn mower because the host's did. False if there is none (or it already went).</summary>
    bool StartMower(int row);
    /// <summary>Joiner: add (or remove) the status effect the host's copy got, through the game's own effect code.</summary>
    void ApplyEffect(int handle, int effectType, bool added, float duration, float value);
    /// <summary>A plant's star level and shield health. False if not a plant.</summary>
    bool TryReadPlantState(int handle, out int level, out int shield);
    /// <summary>Joiner: bring the plant to the host's star level (the game's own upgrade, free) and shield.</summary>
    void ApplyPlantState(int handle, int level, int shield);

    /// <summary>Joiner: the host's hit: a zombie flashes for <paramref name="flash"/> seconds, a plant flashes once.</summary>
    void Flash(int handle, float flash);
    /// <summary>Joiner: pop up a number (damage) exactly as the host's game did.</summary>
    void ShowNumberPop(float x, float y, string text, uint color, byte moveType);
    /// <summary>Joiner: the host's wave cue: set the wave number, play its sounds, show its banner.</summary>
    void ApplyWave(int wave, bool huge, byte flags, ushort[] sounds, string banner);
    void ReadEntities(List<(int handle, EntityKind kind, float x, float y, long hp)> into);
    void ApplyCorrection(int handle, float x, float y, long hp);
    IEnumerable<(int col, int row, int plantType)> PlantGrid();
    int ZombieCount { get; }
    /// <summary>Plant: (plantType, col, row). Zombie: (zombieType, -1, row). Sun: (value, -1, -1). Unknown: (-1, -1, -1).</summary>
    (int type, int col, int row) Describe(int handle);
    void EndLevel(bool won);
    /// <summary>Leave the level (if any) and go to the main menu.</summary>
    void ReturnToMenu();
}
