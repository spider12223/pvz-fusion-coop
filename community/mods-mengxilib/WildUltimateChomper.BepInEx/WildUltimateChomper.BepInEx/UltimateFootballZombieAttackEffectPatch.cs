using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace WildUltimateChomper.BepInEx;

[HarmonyPatch(typeof(UltimateFootballZombie), "AttackEffect")]
public static class UltimateFootballZombieAttackEffectPatch
{
	[HarmonyPrefix]
	public static bool Prefix(UltimateFootballZombie __instance, ref Plant plant)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if ((int)plant.thePlantType == 5187)
		{
			((Entity)plant).TakeDamage(((Zombie)__instance).theAttackDamage, (IDamageMaker)null, (DamageType)0, (PlantType)(-1), false);
			return false;
		}
		return true;
	}
}
