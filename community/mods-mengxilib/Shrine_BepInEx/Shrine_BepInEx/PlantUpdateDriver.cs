using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Shrine_BepInEx;

[HarmonyPatch(typeof(Board), "Update")]
internal static class PlantUpdateDriver
{
	[HarmonyPostfix]
	internal static void Postfix()
	{
		if ((Object)(object)Board.Instance == null)
		{
			return;
		}
		List<Plant> allPlants = Lawnf.GetAllPlants();
		if (allPlants == null)
		{
			return;
		}
		int count = allPlants.Count;
		for (int i = 0; i < count; i++)
		{
			Plant val = allPlants[i];
			if ((Object)(object)val == null)
			{
				continue;
			}
			try
			{
				if (((Component)(object)val).gameObject.activeInHierarchy)
				{
					ForceContinuousAttackPatches.PlantUpdatePostfix(val);
					ForcePlantAttackPatches.PlantUpdatePostfix(val);
					ComprehensiveAttackSpeedPatches.PlantUpdatePostfix(val);
					ShrineAutoDestroyPatches.PlantUpdatePostfix(val);
				}
			}
			catch
			{
			}
		}
	}
}
