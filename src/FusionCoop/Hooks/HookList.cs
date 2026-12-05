using System.Collections.Generic;

namespace FusionCoop.Hooks;

/// <summary>
/// One game member the mod patches or calls. Args are parameter type names (C# aliases or the type's short name);
/// null means "any member with this name" (fields show up as properties in the Il2Cpp proxies).
/// Names come from docs/notes/4.1-survey.md.
/// </summary>
public sealed record HookTarget(string Class, string Member, params string[]? Args)
{
    public override string ToString() => $"{Class.Replace("Il2Cpp.", "")}.{Member}";
}

/// <summary>Every place the mod touches the game, in one list, checked at startup (spec Goal 5).</summary>
public static class HookList
{
    public static readonly IReadOnlyList<HookTarget> All = new HookTarget[]
    {
        // patched: player actions
        new("Il2Cpp.Mouse", "TryToSetPlantByCard"),
        new("Il2Cpp.Mouse", "SetPlantFromCard", "int", "int", "PlantType"),
        new("Il2Cpp.Shovel", "Use", "Mouse"),
        new("Il2Cpp.CoinSun", "MoveToPosition"),
        // patched: things joiners' games must not do by themselves
        new("Il2Cpp.BoardSpawner", "SummonZombies", "int"),
        new("Il2Cpp.Board", "NewZombieUpdate"),
        new("Il2Cpp.Board", "SunUpdate"),
        new("Il2CppGameLevel.BoardVictory", "OnUpdate", "Board"),
        new("Il2Cpp.Mouse", "theMouseColumn"),
        new("Il2Cpp.Mouse", "theMouseRow"),
        new("Il2Cpp.Mouse", "thePlantTypeOnMouse"),
        new("Il2Cpp.Mouse", "theCardOnMouse"),
        new("Il2Cpp.CardUI", "UseOnce"),
        new("Il2Cpp.CardUI", "PutDown"),
        new("Il2Cpp.CoinSun", "Die"),
        new("Il2Cpp.CoinSun", "theCoinType"),
        new("Il2Cpp.CoinSun", "velocity"),
        new("Il2Cpp.CoinSun", "startPosition"),
        new("Il2Cpp.CoinSun", "isLand"),
        new("Il2Cpp.CreateZombie", "SetZombie", "int", "ZombieType", "float", "bool", "bool"),
        new("Il2Cpp.CreateZombie", "SetZombieWithMindControl", "int", "ZombieType", "float", "bool"),
        new("Il2Cpp.Entity", "anim"),
        new("Il2Cpp.CreateItem", "SetCoin", "int", "int", "int", "int", "Vector3", "bool"),
        new("Il2Cpp.Zombie", "Die", "int"),
        new("Il2Cpp.Plant", "Die", "DieReason"),
        new("Il2Cpp.Plant", "Crashed", "int", "int", "Zombie"),
        new("Il2Cpp.SaveInfo", "SavePlayerData"),
        new("Il2Cpp.Mower", "OnTriggerStay2D", "Collider2D"),
        new("Il2Cpp.EffectManager", "SetEffect", "Zombie", "EffectType", "float", "float"),
        new("Il2Cpp.EffectManager", "SetEffect", "Plant", "EffectType", "float", "float"),
        new("Il2Cpp.Entity", "RemoveBuff", "EffectType"),
        new("Il2Cpp.Plant", "Upgrade", "int", "bool", "bool"),
        new("Il2Cpp.Plant", "theLevel"),
        new("Il2Cpp.Plant", "theShieldHealth"),
        new("Il2Cpp.Mower", "StartMove"),
        new("Il2Cpp.Mower", "started"),
        new("Il2Cpp.Mower", "theMowerRow"),
        new("Il2Cpp.Board", "mowerArray"),
        // patched: level flow, speed, card select
        new("Il2Cpp.UIMgr", "EnterGame", "LevelType", "int", "int", "string"),
        new("Il2Cpp.Lawnf", "SetAward", "Board", "Vector2", "bool", "bool"),
        new("Il2Cpp.UIMgr", "EnterLoseMenu", "string"),
        new("Il2Cpp.Board", "Die"),
        new("Il2Cpp.InGameBtn", "SpeedTrigger"),
        new("Il2Cpp.GameSpeedMgr", "Gears"),
        new("Il2Cpp.StartGameBtn", "OnMouseUp"),
        new("Il2Cpp.PlantDataManager", "IsUnlocked", "PlantType"),
        // called by the bridge
        new("Il2Cpp.Board", "Instance"),
        new("Il2Cpp.Board", "theSun"),
        new("Il2Cpp.Board", "zombieArray"),
        new("Il2Cpp.Board", "boardEntity"),
        new("Il2Cpp.Board", "boardTag"),
        new("Il2Cpp.BoardEntity", "plantArray"),
        new("Il2Cpp.Mouse", "Instance"),
        new("Il2Cpp.CreatePlant", "Instance"),
        new("Il2Cpp.CreatePlant", "CheckMix", "int", "int", "PlantType", "TravelRoguePlantData"),
        new("Il2Cpp.CreatePlant", "SetPlant", "int", "int", "PlantType", "Plant", "Vector2", "bool", "bool", "Plant", "TravelRoguePlantData"),
        new("Il2Cpp.CreateZombie", "Instance"),
        new("Il2Cpp.CreateItem", "Instance"),
        new("Il2Cpp.CreateBullet", "Instance"),
        new("Il2Cpp.CreateBullet", "SetBullet", "float", "float", "int", "BulletType", "BulletMoveWay", "bool"),
        new("Il2Cpp.BoardEntity", "bulletArray"),
        new("Il2Cpp.Bullet", "Die"),
        new("Il2Cpp.Bullet", "dying"),
        new("Il2Cpp.Bullet", "theBulletType"),
        new("Il2Cpp.Bullet", "theBulletRow"),
        new("Il2Cpp.Bullet", "MoveWay"),
        new("Il2Cpp.Bullet", "moveSpeed"),
        new("Il2Cpp.Bullet", "normalSpeed"),
        new("Il2Cpp.Bullet", "trackSpeed"),
        new("Il2Cpp.Bullet", "Damage"),
        new("Il2Cpp.Bullet", "targetZombie"),
        new("Il2Cpp.Bullet", "shootByZombie"),
        new("Il2CppPlaceRule.PlaceManager", "CanPlace", "int", "int", "PlantType"),
        new("Il2Cpp.MixData", "TryGetMix", "PlantType", "PlantType", "PlantType&", "bool"),
        new("Il2Cpp.Lawnf", "GetPlant", "int", "int", "Board"),
        new("Il2Cpp.PlantDataManager", "GetPlantData", "PlantType"),
        new("Il2Cpp.UIMgr", "EnterMainMenu"),
        new("Il2Cpp.GameAPP", "theBoardType"),
        new("Il2Cpp.GameAPP", "theBoardLevel"),
        new("Il2Cpp.InitZombieList", "zombieList"),
        new("Il2Cpp.Zombie", "theHealth"),
        new("Il2Cpp.Zombie", "RemoveFromLink"),
        new("Il2Cpp.Zombie", "SetCarred"),
        new("Il2Cpp.Zombie", "ForceCarred", "PlantType"),
        new("Il2Cpp.Zombie", "ApplyDamage", "DamageType", "int", "PlantType"),
        new("Il2Cpp.Zombie", "TakeDamage", "int", "IDamageMaker", "DamageType", "PlantType", "bool"),
        new("Il2Cpp.Plant", "TakeDamage", "int", "IDamageMaker", "DamageType", "PlantType", "bool"),
        new("Il2Cpp.Zombie", "FirstArmorTakeDamage", "int"),
        new("Il2Cpp.Zombie", "SecondArmorTakeDamage", "int"),
        new("Il2Cpp.Zombie", "BodyTakeDamage", "int"),
        new("Il2Cpp.Zombie", "theFirstArmorHealth"),
        new("Il2Cpp.Zombie", "theSecondArmorHealth"),
        new("Il2Cpp.Plant", "ReplaceSprite"),
        new("Il2Cpp.Plant", "thePlantHealth"),
        new("Il2Cpp.CoinSun", "sunPrice"),
    };
}
