using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace WaterPot.BepInEx;

[HarmonyPatch(typeof(CreatePlant), "CheckBox")]
internal static class CreatePlant_CheckBox_WaterPotRestrictionPatch
{
	[HarmonyPrefix]
	public static bool Prefix(int theBoxColumn, int theBoxRow, PlantType theSeedType, ref bool __result, ref bool __state)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		__state = false;
		if (!WaterPotGridUtility.ContainsWaterPotAt(theBoxColumn, theBoxRow))
		{
			return true;
		}
		if ((int)theSeedType == 2012)
		{
			return true;
		}
		if (TypeMgr.IsWaterPlant(theSeedType))
		{
			WaterPotPlacementBypass.Begin(theSeedType);
			__state = true;
			return true;
		}
		if (IsWaterPlantIgnoringBypass(theSeedType))
		{
			return true;
		}
		__result = false;
		return false;
	}

	private static bool IsWaterPlantIgnoringBypass(PlantType plantType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (!WaterPotPlacementBypass.ShouldIgnore(plantType) && !WaterPotFusionBypass.ShouldIgnore(plantType))
		{
			return TypeMgr.IsWaterPlant(plantType);
		}
		return true;
	}

	[HarmonyPostfix]
	public static void Postfix(bool __state)
	{
		if (__state)
		{
			WaterPotPlacementBypass.End();
		}
	}
}
