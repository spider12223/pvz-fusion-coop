using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace SuperUltimateDiamondNut.BepInEx;

[HarmonyPatch(typeof(BlackFootballZombie), "AttackEffect")]
internal static class SuperUltimateDiamondNutBlackFootballAttackEffectPatch
{
	[HarmonyPrefix]
	private static bool Prefix(Plant plant)
	{
		return !SuperUltimateDiamondNutProtectUtil.IsProtectedPlant(plant);
	}
}
