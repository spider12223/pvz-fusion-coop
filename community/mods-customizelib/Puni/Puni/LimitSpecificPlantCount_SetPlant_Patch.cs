using Lawnf = Il2Cpp.Lawnf;
using Object = UnityEngine.Object;
using Il2Cpp;
using MelonLoader;
using System;
using Il2CppCore;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Puni;

[HarmonyPatch(typeof(CreatePlant), "SetPlant")]
public static class LimitSpecificPlantCount_SetPlant_Patch
{
	private const PlantType LimitedPlantType0 = (PlantType)(-2018);

	private const int MaxCount = 1;

	[HarmonyPrefix]
	public static bool Prefix(CreatePlant __instance, int newColumn, int newRow, PlantType theSeedType, Plant targetPlant, Vector2 puffV, bool isFreeSet, bool withEffect, Plant hidplant, ref Plant __result)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Invalid comparison between Unknown and I4
		try
		{
			if ((int)theSeedType != -2018)
			{
				return true;
			}
			if ((Object)(object)targetPlant != (Object)null)
			{
				return true;
			}
			List<Plant> allPlants = Lawnf.GetAllPlants();
			if (allPlants == null)
			{
				return true;
			}
			int num = 0;
			for (int i = 0; i < allPlants.Count; i++)
			{
				Plant val = allPlants[i];
				if (!((Object)(object)val == (Object)null) && !val.isCrashed && val.thePlantHealth > 0 && !val.hid && (int)val.thePlantType == -2018)
				{
					num++;
				}
			}
			if (num >= 1)
			{
				if ((Object)(object)InGameText.Instance != (Object)null)
				{
					InGameText.Instance.ShowText("Only one of this plant can be planted", 2.5f, false, -400f);
				}
				__result = null;
				return false;
			}
		}
		catch (Exception)
		{
			return true;
		}
		return true;
	}
}
