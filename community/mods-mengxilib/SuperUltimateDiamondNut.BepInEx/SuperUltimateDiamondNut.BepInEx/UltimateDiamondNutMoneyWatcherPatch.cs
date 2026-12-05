using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace SuperUltimateDiamondNut.BepInEx;

[HarmonyPatch(typeof(Board), "Update")]
internal static class UltimateDiamondNutMoneyWatcherPatch
{
	[HarmonyPostfix]
	private static void Postfix()
	{
	}
}
