using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace WaterPot.BepInEx;

[HarmonyPatch(typeof(CreatePlant), "MixFail")]
internal static class CreatePlant_MixFail_WaterPotPatch
{
	[HarmonyPrefix]
	public static bool Prefix(int theBoxColumn, int theBoxRow, PlantType newPlantType, ref bool __result, ref bool __state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		bool flag = TypeMgr.IsWaterPlant(newPlantType);
		bool flag2 = WaterPotGridUtility.ContainsWaterPotAt(theBoxColumn, theBoxRow);
		if (flag & flag2)
		{
			__result = false;
			return false;
		}
		if (!CreatePlant_CheckMix_WaterPotPatch.TryCollectOverrideTypes(theBoxColumn, theBoxRow, out var types))
		{
			WaterPotFusionBypass.End();
			__state = false;
			return true;
		}
		WaterPotFusionBypass.Begin(types);
		__state = true;
		return true;
	}

	[HarmonyPostfix]
	public static void Postfix(bool __state)
	{
		if (__state)
		{
			WaterPotFusionBypass.End();
		}
	}
}
