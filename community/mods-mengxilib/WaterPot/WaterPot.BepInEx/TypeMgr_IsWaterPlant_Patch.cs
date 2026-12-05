using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace WaterPot.BepInEx;

[HarmonyPatch(typeof(TypeMgr), "IsWaterPlant")]
internal static class TypeMgr_IsWaterPlant_Patch
{
	[HarmonyPostfix]
	public static void Postfix(PlantType theSeedType, ref bool __result)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		if (__result && (WaterPotPlacementBypass.ShouldIgnore(theSeedType) || WaterPotFusionBypass.ShouldIgnore(theSeedType)))
		{
			__result = false;
		}
	}
}
