namespace FusionCoop.Core.Protocol;

public enum MessageType : byte
{
    Hello = 1, Welcome, Reject, Ping, LobbyState, Ready, ForceStart, LevelEnter,
    PlaceReq, ShovelReq, CollectSunReq, Applied, Rejected, SunTotal, ZombieSpawned,
    Died, SunDropped, LevelEnd, Snapshot, Fingerprint, ResyncReq, Resync, Cursor, Leave,
    HostPlants, PlantSpawned, BulletSpawned, EntityAction, SpeedChange, AnimSnapshot, ArmorUpdate, MowerStarted, EffectChanged, PlantStateUpdate, HitFlashes, NumberPops, WaveEvent, ZombieCall,
}
