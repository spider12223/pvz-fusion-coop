using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace MultiplyObsidianNut.BepInEx;

[HarmonyPatch(typeof(TypeMgr), "UncrashablePlant")]
public class TypeMgrPatch
{
	[HarmonyPrefix]
	public static bool Prefix(ref Plant plant, ref bool __result)
	{
		try
		{
			if (IsMultiplyObsidianNut(plant))
			{
				__result = true;
				return false;
			}
			if (HasMultiplyObsidianNutOnField())
			{
				__result = true;
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			Debug.LogError("MultiplyObsidianNut: 检查植物碾压免疫时发生错误: " + ex.Message + "\n" + ex.StackTrace);
			return true;
		}
	}

	private static bool IsMultiplyObsidianNut(Plant plant)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)plant != null)
		{
			return (int)plant.thePlantType == MultiplyObsidianNut.PlantID;
		}
		return false;
	}

	private static bool HasMultiplyObsidianNutOnField()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)Board.Instance != null && Lawnf.GetAllPlants() != null)
			{
				foreach (Plant allPlant in Lawnf.GetAllPlants())
				{
					if ((UnityEngine.Object)(object)allPlant != null && (int)allPlant.thePlantType == MultiplyObsidianNut.PlantID && allPlant.thePlantHealth > 0)
					{
						return true;
					}
				}
			}
			return false;
		}
		catch (Exception ex)
		{
			Debug.LogError("MultiplyObsidianNut: 检查场上植物时发生错误: " + ex.Message);
			return false;
		}
	}
}
