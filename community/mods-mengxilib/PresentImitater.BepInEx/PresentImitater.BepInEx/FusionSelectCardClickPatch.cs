using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace PresentImitater.BepInEx;

[HarmonyPatch(typeof(TheCard), "OnPointerDown")]
internal static class FusionSelectCardClickPatch
{
	[HarmonyPostfix]
	private static void Postfix(TheCard __instance)
	{
		FusionSelectWindow.OnCardClicked(__instance);
	}
}
