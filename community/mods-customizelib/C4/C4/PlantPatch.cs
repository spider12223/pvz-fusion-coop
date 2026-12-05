using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace C4;

[HarmonyPatch(typeof(Plant), "Die")]
public static class PlantPatch
{
	[HarmonyPrefix]
	public static bool Prefix(Plant __instance, ref Plant.DieReason reason)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		bool flag = (int)__instance.thePlantType == C4.PlantID && (int)reason == 7;
		return !flag;
	}
}
