using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace GalaxyUltimateSunflower.BepInEx;

[HarmonyPatch(typeof(Plant), "LimHealth")]
public static class Plant_LimHealth_Patch
{
	[HarmonyPrefix]
	public static bool Prefix(Plant __instance)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Invalid comparison between Unknown and I4
		List<Plant> allPlants = Lawnf.GetAllPlants();
		if (allPlants != null)
		{
			foreach (Plant item in allPlants)
			{
				if ((Object)(object)item != null && ((Component)(object)item).gameObject != null && (int)item.thePlantType == Core.PlantID)
				{
					return false;
				}
			}
		}
		return true;
	}
}
