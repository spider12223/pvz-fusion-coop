using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace FertilizeTallNut.BepInEx;

[HarmonyPatch(typeof(Fertilize), "Upgrade")]
internal static class FertilizeTallNutFertilizeUpgradeClearPatch
{
	[HarmonyPostfix]
	[HarmonyPriority(0)]
	public static void Postfix_ClearGate()
	{
		FertilizeTallNutFertilizeTargetGate.Reset();
	}
}
