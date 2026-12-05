using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace WaterPot.BepInEx;

[HarmonyPatch(typeof(CreatePlant), "CheckMix")]
internal static class CreatePlant_CheckMix_WaterPotPatch
{
	[HarmonyPrefix]
	public static void Prefix(int theColumn, int theRow)
	{
		if (!TryCollectOverrideTypes(theColumn, theRow, out var types))
		{
			WaterPotFusionBypass.End();
		}
		else
		{
			WaterPotFusionBypass.Begin(types);
		}
	}

	[HarmonyPostfix]
	public static void Postfix()
	{
		WaterPotFusionBypass.End();
	}

	internal static bool TryCollectOverrideTypes(int column, int row, out System.Collections.Generic.List<PlantType> types)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between Unknown and I4
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		types = null;
		Il2CppSystem.Collections.Generic.List<Plant> list = Lawnf.Get1x1Plants(column, row);
		if (list == null || list.Count == 0)
		{
			return false;
		}
		bool flag = false;
		for (int i = 0; i < list.Count; i++)
		{
			Plant val = list[i];
			if ((Object)(object)val == null)
			{
				continue;
			}
			if ((int)val.thePlantType == 2012)
			{
				flag = true;
			}
			else if (TypeMgr.IsWaterPlant(val.thePlantType))
			{
				if (types == null)
				{
					types = new System.Collections.Generic.List<PlantType>();
				}
				types.Add(val.thePlantType);
			}
		}
		if (flag && types != null)
		{
			return types.Count > 0;
		}
		return false;
	}
}
