using System;
using System.Linq;
using System.Reflection;
using FusionCoop.Game;
using HarmonyLib;
using Il2Cpp;
using Il2CppGameLevel;
using UnityEngine;

namespace FusionCoop.Hooks;

// Harmony patches on 4.1. Every target is also in HookList. Patches never throw into the game:
// each body is small and falls back to the game's own behavior when no party is running.

/// <summary>Helpers the patches share.</summary>
internal static class Party
{
    public static bool BlockEffect => JoinerInLevel && !Mod.Join!.AllowLocalEffect;
    public static bool JoinerInLevel => Mod.Join is { InLevel: true };
    public static bool InLevel => JoinerInLevel || Mod.Host is { InLevel: true };
    public static bool BlockSpawn => JoinerInLevel && !Mod.Join!.AllowLocalSpawn;
    public static bool BlockDeath => JoinerInLevel && !Mod.Join!.AllowLocalDeath && !GameBridge.InternalKill;
    public static bool BlockLevelEnd => JoinerInLevel && !Mod.Join!.AllowLocalLevelEnd && !GameBridge.ActingForHost;
}

// ---- the joiner's own clicks become requests to the host ----

[HarmonyPatch(typeof(Mouse), "TryToSetPlantByCard")]
internal static class PlacePatch
{
    static bool Prefix(Mouse __instance)
    {
        var j = Mod.Join;
        if (j is not { InLevel: true }) return true;
        var card = __instance.theCardOnMouse;
        if (!j.OnLocalPlace((int)__instance.thePlantTypeOnMouse, __instance.theMouseColumn, __instance.theMouseRow)) return true;
        try { card?.UseOnce(); card?.PutDown(); } catch (Exception e) { Log.Debug($"card after place: {e.Message}"); }
        return false; // the host places it; it arrives as PlantSpawned
    }
}

[HarmonyPatch(typeof(Shovel), nameof(Shovel.Use), typeof(Mouse))]
internal static class ShovelPatch
{
    static bool Prefix(Mouse mouse)
    {
        var j = Mod.Join;
        return j is not { InLevel: true } || !j.OnLocalShovel(mouse.theMouseColumn, mouse.theMouseRow);
    }
}

[HarmonyPatch(typeof(CoinSun), "MoveToPosition")]
internal static class SunCollectPatch
{
    static bool Prefix(CoinSun __instance)
    {
        var j = Mod.Join;
        if (j is not { InLevel: true }) return true;
        if (Mod.Bridge.TryHandle(__instance, out int h)) j.OnLocalCollectSun(h);
        __instance.Die(); // the host adds it to the shared sun; never count it here
        return false;
    }
}

// ---- things the joiner's game must not do by itself ----

[HarmonyPatch(typeof(Board), "NewZombieUpdate")]
internal static class WavePatch { static bool Prefix() => !Party.BlockSpawn; }

[HarmonyPatch(typeof(BoardSpawner), nameof(BoardSpawner.SummonZombies), typeof(int))]
internal static class SummonPatch { static bool Prefix() => !Party.BlockSpawn; }

/// <summary>
/// Catch-all: zombies made by other zombies, graves or Gargantuars' imps also go through these two. On a joiner
/// any zombie its own game makes is taken off the board at once; only the host's ZombieSpawned may add one.
/// </summary>
[HarmonyPatch(typeof(CreateZombie), nameof(CreateZombie.SetZombie))]
internal static class SelfMadeZombiePatch
{
    static void Postfix(Zombie __result) => Remove(__result);

    internal static void Remove(Zombie z)
    {
        if (z == null || !Party.BlockSpawn) return;
        Log.Debug($"[blocked] the game made a {z.theZombieType} by itself on this joiner");
        z.RemoveFromLink();
        UnityEngine.Object.Destroy(z.gameObject);
    }
}

[HarmonyPatch(typeof(CreateZombie), nameof(CreateZombie.SetZombieWithMindControl))]
internal static class SelfMadeMindZombiePatch { static void Postfix(Zombie __result) => SelfMadeZombiePatch.Remove(__result); }

[HarmonyPatch(typeof(Board), "SunUpdate")]
internal static class SkySunPatch { static bool Prefix() => !Party.BlockSpawn; }

[HarmonyPatch(typeof(CreateItem), nameof(CreateItem.SetCoin))]
internal static class CoinPatch
{
    static void Postfix(GameObject __result, int theColumn, int theRow, int theItemType, int theMoveType, Vector3 pos, bool freeSet)
    {
        if (__result == null) return;
        if (Party.BlockSpawn && GameBridge.IsSunCoin(__result))
        {
            // a sunflower or zombie drop on a joiner: the host announces its own
            __result.GetComponent<CoinSun>()?.Die();
            return;
        }
        Mod.Bridge.OnCoinCreated(__result, theColumn, theRow, theItemType, theMoveType, pos, freeSet);
    }
}

[HarmonyPatch(typeof(CreateBullet), nameof(CreateBullet.SetBullet))]
internal static class BulletPatch
{
    static void Postfix(Bullet __result)
    {
        if (__result == null) return;
        // on a joiner the plants still "shoot", but only the host's BulletSpawned may put a bullet on the lawn
        if (Party.BlockSpawn) { __result.Die(); return; }
        Mod.Bridge.OnBulletCreated(__result);
    }
}

[HarmonyPatch(typeof(CreatePlant), nameof(CreatePlant.SetPlant),
    typeof(int), typeof(int), typeof(PlantType), typeof(Plant), typeof(Vector2), typeof(bool), typeof(bool), typeof(Plant), typeof(TravelRoguePlantData))]
internal static class SelfMadePlantPatch
{
    static void Postfix(Plant __result)
    {
        if (__result == null || !Party.BlockSpawn) return;
        // a Sun-shroom growing up, a wheat change...: on a joiner only the host's PlantSpawned may add plants
        GameBridge.InternalKill = true;
        try { __result.Die(Plant.DieReason.Default); }
        finally { GameBridge.InternalKill = false; }
    }
}

// ---- status effects (freeze, slow, butter, poison...): one dispatch point each for zombies and plants ----

[HarmonyPatch(typeof(EffectManager), nameof(EffectManager.SetEffect), typeof(Zombie), typeof(EffectType), typeof(float), typeof(float))]
internal static class ZombieEffectPatch
{
    static bool Prefix() => !Party.BlockEffect; // a joiner's own snow pea hit doesn't slow it: the host's does
    static void Postfix(Zombie zombie, EffectType effectType, float duration, float value) => Mod.OnHostEffect(zombie, (int)effectType, true, duration, value);
}

[HarmonyPatch(typeof(EffectManager), nameof(EffectManager.SetEffect), typeof(Plant), typeof(EffectType), typeof(float), typeof(float))]
internal static class PlantEffectPatch
{
    static bool Prefix() => !Party.BlockEffect;
    static void Postfix(Plant plant, EffectType effectType, float duration, float value) => Mod.OnHostEffect(plant, (int)effectType, true, duration, value);
}

[HarmonyPatch(typeof(Entity), nameof(Entity.RemoveBuff), typeof(EffectType))]
internal static class RemoveEffectPatch
{
    static bool Prefix() => !Party.BlockEffect;
    static void Postfix(Entity __instance, EffectType effectType, bool __result)
    {
        if (__result) Mod.OnHostEffect(__instance, (int)effectType, false, 0, 0);
    }
}

// ---- lawn mowers: only the host's start by contact; joiners start theirs when the host's did ----

[HarmonyPatch(typeof(Mower), "OnTriggerStay2D")]
internal static class MowerContactPatch
{
    static bool Prefix(Mower __instance, out bool __state)
    {
        __state = __instance.started;
        return !Party.JoinerInLevel; // a joiner's zombie touching its mower changes nothing; the host decides
    }

    static void Postfix(Mower __instance, bool __state)
    {
        if (!__state && __instance.started) Mod.OnHostMowerStarted(__instance.theMowerRow);
    }
}

[HarmonyPatch(typeof(Mower), nameof(Mower.StartMove))]
internal static class MowerStartPatch
{
    static bool Prefix(Mower __instance, out bool __state)
    {
        __state = __instance.started;
        return !Party.JoinerInLevel || GameBridge.ActingForHost;
    }

    static void Postfix(Mower __instance, bool __state)
    {
        if (!__state && __instance.started) Mod.OnHostMowerStarted(__instance.theMowerRow);
    }
}

[HarmonyPatch(typeof(SaveInfo), nameof(SaveInfo.SavePlayerData))]
internal static class SavePatch
{
    static bool Prefix() => Mod.Join == null; // a joiner plays with the host's plants: never write their save
}

[HarmonyPatch(typeof(PlantDataManager), nameof(PlantDataManager.IsUnlocked), typeof(PlantType))]
internal static class UnlockPatch
{
    static bool Prefix(PlantType plantType, ref bool __result)
    {
        var plants = Mod.Join?.HostPlants;
        if (plants == null || plants.Length == 0) return true;
        __result = Array.IndexOf(plants, (int)plantType) >= 0; // pick from the host's plants
        return false;
    }
}

// ---- level flow ----

[HarmonyPatch(typeof(UIMgr), nameof(UIMgr.EnterGame))]
internal static class EnterGamePatch
{
    static bool Prefix()
    {
        if (Mod.Join == null || GameBridge.ActingForHost) return true;
        Mod.Notice("In a party the host picks the level. Press F9 to leave the party.");
        return false;
    }

    static void Postfix() => Mod.OnHostEnteredLevel();
}

[HarmonyPatch(typeof(BoardVictory), nameof(BoardVictory.OnUpdate))]
internal static class VictoryCheckPatch { static bool Prefix() => !Party.JoinerInLevel; } // the host decides the win

[HarmonyPatch(typeof(Lawnf), nameof(Lawnf.SetAward))]
internal static class WinPatch
{
    static void Postfix() { if (Mod.Host is { InLevel: true } h) h.OnLevelEnd(won: true); }
}

[HarmonyPatch(typeof(UIMgr), nameof(UIMgr.EnterLoseMenu))]
internal static class LosePatch
{
    static bool Prefix()
    {
        if (Party.BlockLevelEnd) return false; // a zombie reached the house only on this PC
        if (Mod.Host is { InLevel: true } h) h.OnLevelEnd(won: false);
        return true;
    }
}

[HarmonyPatch(typeof(Board), nameof(Board.Die))]
internal static class LeaveLevelPatch
{
    static void Prefix() { if (Mod.Host is { InLevel: true } h) h.OnLevelEnd(won: false); } // the host quit the level
}

[HarmonyPatch(typeof(InGameBtn), "SpeedTrigger")]
internal static class SpeedButtonPatch { static bool Prefix() => !Party.JoinerInLevel; } // the host's speed button sets everyone's speed

[HarmonyPatch(typeof(StartGameBtn), nameof(StartGameBtn.OnMouseUp))]
internal static class LetsRockPatch
{
    static bool Prefix(StartGameBtn __instance) => Mod.OnLetsRock(__instance);
}

// ---- deaths: only the base Plant.Die, Zombie.Die and Plant.Crashed are patched. Every override calls the base
// (docs/notes/4.1-survey.md item 5), and many overrides share one compiled body with unrelated methods (COMDAT
// folding): patching those made code that runs every frame jump into these prefixes and crashed the game.
// shortcut: an override's own effects before it calls base still play on joiners; patch individual overrides
// only after checking their native bodies are not shared (ActionHooks shows how).
// The host records how each one died, so joiners replay the same death.

[HarmonyPatch(typeof(Zombie), nameof(Zombie.Die), typeof(int))]
internal static class ZombieDiePatch
{
    static bool Prefix(Zombie __instance, int reason)
    {
        if (Party.BlockDeath) return false;
        if (Mod.Host is { InLevel: true }) Mod.Bridge.RecordDeath(__instance, reason, special: false);
        return true;
    }
}

[HarmonyPatch(typeof(Plant), nameof(Plant.Die), typeof(Plant.DieReason))]
internal static class PlantDiePatch
{
    static bool Prefix(Plant __instance, Plant.DieReason reason)
    {
        if (Party.BlockDeath) return false;
        if (Mod.Host is { InLevel: true }) Mod.Bridge.RecordDeath(__instance, (int)reason, special: false);
        return true;
    }
}

[HarmonyPatch(typeof(Plant), nameof(Plant.Crashed))]
internal static class PlantCrashedPatch
{
    static bool Prefix(Plant __instance)
    {
        if (Party.BlockDeath) return false;
        if (Mod.Host is { InLevel: true }) Mod.Bridge.RecordDeath(__instance, GameBridge.Crushed, special: true);
        return true;
    }
}

/// <summary>Every burned-to-ash death goes through SetCarred (from Charred, ForceCarred and ApplyDamage).</summary>
[HarmonyPatch(typeof(Zombie), nameof(Zombie.SetCarred))]
internal static class AshPatch
{
    static bool Prefix(Zombie __instance)
    {
        if (Party.BlockDeath) return false;
        if (Mod.Host is { InLevel: true }) Mod.Bridge.RecordDeath(__instance, GameBridge.Ash, special: true);
        return true;
    }
}

/// <summary>
/// On a joiner, hits don't change health: zombie and plant health (armor too) come from the host and the host's
/// damage is replayed through the game's own damage methods (GameBridge.ApplyCorrection / ApplyArmor).
/// </summary>
[HarmonyPatch]
internal static class NoLocalDamagePatch
{
    static System.Collections.Generic.IEnumerable<MethodBase> TargetMethods()
    {
        yield return AccessTools.DeclaredMethod(typeof(Zombie), nameof(Zombie.TakeDamage));
        yield return AccessTools.DeclaredMethod(typeof(Plant), nameof(Plant.TakeDamage));
    }

    static bool Prefix() => !Party.JoinerInLevel;
}

/// <summary>On a joiner, local damage never kills: the zombie keeps at least 1 health until the host's copy dies.</summary>
[HarmonyPatch(typeof(Zombie), nameof(Zombie.ApplyDamage))]
internal static class DamagePatch
{
    static void Prefix(Zombie __instance, ref int dmg)
    {
        if (!Party.BlockDeath) return;
        long hp = __instance.theHealth;
        if (dmg >= hp) dmg = (int)Math.Max(0, hp - 1);
    }
}
