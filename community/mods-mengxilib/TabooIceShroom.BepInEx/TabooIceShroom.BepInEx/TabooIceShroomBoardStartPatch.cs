using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace TabooIceShroom.BepInEx;

[HarmonyPatch(typeof(Board), "Start")]
internal static class TabooIceShroomBoardStartPatch
{
	[HarmonyPostfix]
	private static void Postfix()
	{
		TabooIceDeathrattleTracker.Clear();
		TabooIceGraveAuraRunner.ResetForLevel();
	}
}
