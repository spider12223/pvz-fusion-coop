using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace CherryFume.BepInEx;

[HarmonyPatch(typeof(Board), "Start")]
internal static class CherryFumeBoardStartPatch
{
	[HarmonyPostfix]
	private static void Postfix()
	{
		CherrySporeDeathTracker.Clear();
		CherryFumePlantDeath.Clear();
	}
}
