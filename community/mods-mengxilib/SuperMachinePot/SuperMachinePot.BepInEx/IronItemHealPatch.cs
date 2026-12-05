using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace SuperMachinePot.BepInEx;

[HarmonyPatch]
public static class IronItemHealPatch
{
	public static int GetSuperMachineNutCount()
	{
		if ((Object)(object)Board.Instance == null)
		{
			return 0;
		}
		return PlantHelper.GetPlantCountOfType(1151) + PlantHelper.GetPlantCountOfType(1669);
	}
}
