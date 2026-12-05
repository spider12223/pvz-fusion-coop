using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace SuperSunFortress.BepInEx;

[HarmonyPatch(typeof(Mouse), "ReinforcePlant")]
internal static class MouseReinforcePlantPatch
{
	[HarmonyPostfix]
	public static void Postfix(Mouse __instance)
	{
	}
}
