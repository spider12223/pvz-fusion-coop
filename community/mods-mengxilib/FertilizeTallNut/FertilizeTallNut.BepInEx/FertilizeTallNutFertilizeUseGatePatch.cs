using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace FertilizeTallNut.BepInEx;

[HarmonyPatch(typeof(Fertilize), "Use", new Type[]
{
	typeof(int),
	typeof(int)
})]
internal static class FertilizeTallNutFertilizeUseGatePatch
{
	[HarmonyPrefix]
	[HarmonyPriority(800)]
	public static void Prefix_CaptureCellBeforeUse(int theColumn, int theRow)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		FertilizeTallNutFertilizeTargetGate.Reset();
		FertilizeTallNutFertilizeTargetGate.HasFertilizeUseContext = true;
		try
		{
			if ((UnityEngine.Object)(object)Board.Instance == null)
			{
				return;
			}
			List<Plant> list = Lawnf.Get1x1Plants(theColumn, theRow);
			if (list == null)
			{
				return;
			}
			PlantType val = (PlantType)1027;
			for (int i = 0; i < list.Count; i++)
			{
				Plant val2 = list[i];
				if (!((UnityEngine.Object)(object)val2 == null) && !val2.isCrashed && val2.thePlantColumn == theColumn && val2.thePlantRow == theRow && val2.thePlantType == val)
				{
					FertilizeTallNutFertilizeTargetGate.CellHadNativeTallNutBeforeFertilize = true;
					break;
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[FertilizeTallNut] Use 门控扫描格子失败: " + ex.Message);
		}
	}
}
