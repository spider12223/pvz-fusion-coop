namespace FusionCoop.Core.Protocol;

public interface IMessage { MessageType Type { get; } }

public enum EntityKind : byte { Plant = 1, Zombie = 2, Sun = 3, Bullet = 4 }

/// <summary>One entity in a snapshot. X and Y are packed with <see cref="Quant"/>.</summary>
public struct EntityState
{
    public ushort NetId;
    public EntityKind Kind;
    public ushort X, Y;
    public long Hp; // zombie body health is a long in Fusion
}

/// <summary>Action kinds carried by <see cref="Applied.Kind"/>.</summary>
public static class ActionKind
{
    public const byte Place = 1, Shovel = 2, CollectSun = 3;
}

public readonly record struct LobbyPlayer(byte Id, string Name, byte Color, bool Ready);
public readonly record struct PlantCell(ushort NetId, int PlantType, byte Col, byte Row, long Hp);
public readonly record struct ZombieCell(ushort NetId, int ZombieType, byte Row, ushort X, long Hp);

public readonly record struct Hello(ushort Protocol, string ModHash, string GameVersion, string Name, string Password) : IMessage { public MessageType Type => MessageType.Hello; }
public readonly record struct Welcome(byte PlayerId, byte Color) : IMessage { public MessageType Type => MessageType.Welcome; }
public readonly record struct Reject(string Reason) : IMessage { public MessageType Type => MessageType.Reject; }
public readonly record struct Ping() : IMessage { public MessageType Type => MessageType.Ping; }
public readonly record struct LobbyState(LobbyPlayer[] Players) : IMessage { public MessageType Type => MessageType.LobbyState; }
public readonly record struct Ready(byte PlayerId, bool IsReady) : IMessage { public MessageType Type => MessageType.Ready; }
public readonly record struct ForceStart() : IMessage { public MessageType Type => MessageType.ForceStart; }
public readonly record struct LevelEnter(int LevelType, int LevelNumber, int Seed, float Speed, byte[] WaveBlob) : IMessage { public MessageType Type => MessageType.LevelEnter; }
public readonly record struct PlaceReq(byte PlayerId, int CardId, byte Col, byte Row, uint ClientTag) : IMessage { public MessageType Type => MessageType.PlaceReq; }
public readonly record struct ShovelReq(byte PlayerId, byte Col, byte Row, uint ClientTag) : IMessage { public MessageType Type => MessageType.ShovelReq; }
public readonly record struct CollectSunReq(byte PlayerId, ushort NetId, uint ClientTag) : IMessage { public MessageType Type => MessageType.CollectSunReq; }
/// <summary>An action the host applied. A = card id for Place, sun value for CollectSun.</summary>
public readonly record struct Applied(uint Seq, byte PlayerId, byte Kind, ushort NetId, int A, byte Col, byte Row, uint ClientTag) : IMessage { public MessageType Type => MessageType.Applied; }
public readonly record struct Rejected(uint ClientTag, int Refund) : IMessage { public MessageType Type => MessageType.Rejected; }
public readonly record struct SunTotal(uint Seq, int Sun) : IMessage { public MessageType Type => MessageType.SunTotal; }
public readonly record struct ZombieSpawned(uint Seq, ushort NetId, int ZombieType, byte Row, ushort X) : IMessage { public MessageType Type => MessageType.ZombieSpawned; }
/// <summary>An entity left the host's lawn. How = the game's own death reason (burned, crushed, mixed...), replayed by joiners.</summary>
public readonly record struct Died(uint Seq, byte EntityKind, ushort NetId, int How) : IMessage { public MessageType Type => MessageType.Died; }
/// <summary>A sun the host's game made, with the exact arguments its CreateItem.SetCoin call used.</summary>
public readonly record struct SunDropped(uint Seq, ushort NetId, ushort X, ushort Y, int Value, byte Col, byte Row, int ItemType, int MoveType, bool FreeSet,
    float VelX, float VelY, ushort StartX, ushort StartY, bool IsLand) : IMessage { public MessageType Type => MessageType.SunDropped; }
/// <summary>The level is over on the host: won or lost, or <paramref name="Quit"/> (the host left it; friends go back to the menu).</summary>
public readonly record struct LevelEnd(uint Seq, bool Won, bool Quit = false) : IMessage { public MessageType Type => MessageType.LevelEnd; }
public readonly record struct Snapshot(uint Seq, EntityState[] Changed) : IMessage { public MessageType Type => MessageType.Snapshot; }
public readonly record struct Fingerprint(uint Seq, ulong Hash) : IMessage { public MessageType Type => MessageType.Fingerprint; }
public readonly record struct ResyncReq(uint LastSeq) : IMessage { public MessageType Type => MessageType.ResyncReq; }
public readonly record struct Resync(uint Seq, int Sun, PlantCell[] Plants, ZombieCell[] Zombies) : IMessage { public MessageType Type => MessageType.Resync; }
/// <summary>A player's mouse in packed world units and what it holds (<see cref="CursorHeld"/>; HeldType: the plant type).</summary>
public readonly record struct Cursor(byte PlayerId, ushort X, ushort Y, byte Held = CursorHeld.None, int HeldType = 0) : IMessage { public MessageType Type => MessageType.Cursor; }
public static class CursorHeld { public const byte None = 0, Plant = 1, Shovel = 2, Glove = 3, Hammer = 4; }
public readonly record struct Leave(byte PlayerId) : IMessage { public MessageType Type => MessageType.Leave; }
public readonly record struct HostPlants(int[] PlantIds) : IMessage { public MessageType Type => MessageType.HostPlants; }
/// <summary>A plant appeared in the host's game (any cause: a player, a fusion, a Sun-shroom growing up). Joiners create exactly this.</summary>
/// <summary>A bullet fired in the host's game, with what joiners need to fly it the same way. TargetNetId 0 = none.</summary>
public readonly record struct BulletSpawned(uint Seq, ushort NetId, int BulletType, byte Row, byte MoveWay, ushort X, ushort Y,
    float MoveSpeed, float NormalSpeed, float TrackSpeed, int Damage, ushort TargetNetId, bool FromZombie) : IMessage { public MessageType Type => MessageType.BulletSpawned; }
/// <summary>The host's plant or zombie ran a one-off action (an explosion animation event); joiners run it on their copy.</summary>
public readonly record struct EntityAction(uint Seq, ushort NetId, ushort ActionId) : IMessage { public MessageType Type => MessageType.EntityAction; }
/// <summary>The host changed the game speed mid-level (its speed button); everyone plays at the host's speed.</summary>
public readonly record struct SpeedChange(uint Seq, float Speed) : IMessage { public MessageType Type => MessageType.SpeedChange; }
/// <summary>Dev builds: what one entity's animator plays on the host. Phase = fraction of the clip's cycle in 1/65535.</summary>
public readonly record struct AnimEntry(ushort NetId, int StateHash, ushort Phase, ushort SpeedX100);
public readonly record struct AnimSnapshot(uint Seq, AnimEntry[] Entries) : IMessage { public MessageType Type => MessageType.AnimSnapshot; }
/// <summary>A zombie's armor on the host: First = helmet/cone/bucket, Second = door/newspaper (health left).</summary>
public readonly record struct ArmorEntry(ushort NetId, int First, int Second);
/// <summary>Armor that changed on the host since the last update; joiners replay the damage so the armor looks the same.</summary>
public readonly record struct ArmorUpdate(uint Seq, ArmorEntry[] Entries) : IMessage { public MessageType Type => MessageType.ArmorUpdate; }
/// <summary>The host's lawn mower in this lane started; joiners start theirs (they never start one by contact themselves).</summary>
public readonly record struct MowerStarted(uint Seq, byte Row) : IMessage { public MessageType Type => MessageType.MowerStarted; }
/// <summary>A status effect (freeze, slow, butter, poison...) was added to or removed from the host's plant or zombie.</summary>
public readonly record struct EffectChanged(uint Seq, ushort NetId, byte EffectType, bool Added, float Duration, float Value) : IMessage { public MessageType Type => MessageType.EffectChanged; }
/// <summary>A plant's star level and shield health on the host.</summary>
public readonly record struct PlantStateEntry(ushort NetId, int Level, int Shield);
public readonly record struct PlantStateUpdate(uint Seq, PlantStateEntry[] Entries) : IMessage { public MessageType Type => MessageType.PlantStateUpdate; }

/// <summary>Something got hit on the host: a zombie flashes for Flash seconds; a plant flashes once.</summary>
public readonly record struct HitEntry(ushort NetId, float Flash);
public readonly record struct HitFlashes(uint Seq, HitEntry[] Entries) : IMessage { public MessageType Type => MessageType.HitFlashes; }

/// <summary>A number the host's game popped up (damage), at a packed world position, with its RGBA color.</summary>
public readonly record struct PopEntry(ushort X, ushort Y, string Text, uint Color, byte MoveType);
/// <summary>
/// The host's wave code ran a cue: wave number and huge flag after it, what it did (<see cref="WaveFlags"/>),
/// the sounds it played and the banner it showed ("HugeWavePrefab", "" for none).
/// </summary>
public readonly record struct WaveEvent(uint Seq, int Wave, bool Huge, byte Flags, ushort[] Sounds, string Banner) : IMessage { public MessageType Type => MessageType.WaveEvent; }
public static class WaveFlags { public const byte WaveAdded = 1, BigSnow = 2; }

/// <summary>
/// A zombie method the host's game ran that changes how the zombie looks or where it goes, replayed on joiners
/// (<see cref="ZombieCalls"/>). Arg: mind-control level, or the lane the zombie goes to. Flags: the call's bool arguments.
/// </summary>
public readonly record struct ZombieCall(uint Seq, ushort NetId, byte Call, int Arg, byte Flags) : IMessage { public MessageType Type => MessageType.ZombieCall; }
public static class ZombieCalls { public const byte MindControl = 1, Garliced = 2, ChangeRow = 3; }

public readonly record struct NumberPops(uint Seq, PopEntry[] Entries) : IMessage { public MessageType Type => MessageType.NumberPops; }
public readonly record struct PlantSpawned(uint Seq, ushort NetId, int PlantType, byte Col, byte Row) : IMessage { public MessageType Type => MessageType.PlantSpawned; }
