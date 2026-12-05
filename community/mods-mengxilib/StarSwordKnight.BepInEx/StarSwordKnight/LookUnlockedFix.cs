using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace StarSwordKnight;

[HarmonyPatch(typeof(AlmanacPlantMenu), "LookUnlocked")]
public static class LookUnlockedFix
{
	private static void Postfix(AlmanacPlantMenu __instance)
	{
		LookColorFulFix.ShowOurCard(__instance);
	}
}
