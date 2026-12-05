using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace IceShroomKing.BepInEx;

[HarmonyPatch(typeof(Board), "Start")]
internal static class IceShroomKingBoardStartPatch
{
	[HarmonyPostfix]
	private static void Postfix()
	{
		IceShroomKingBoardState.ResetForNewLevel();
	}
}
