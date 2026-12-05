using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace SuperUltimateDiamondNut.BepInEx;

[HarmonyPatch(typeof(UltimateFootballZombie), "AttackEffect")]
internal static class SuperUltimateDiamondNutUltimateFootballAttackEffectPatch
{
	[HarmonyPrefix]
	private static bool Prefix(Plant plant)
	{
		return !SuperUltimateDiamondNutProtectUtil.IsProtectedPlant(plant);
	}
}
