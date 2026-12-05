using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPatch(typeof(PlantDataManager), "IsUnlocked", new Type[] { typeof(PlantType) })]
internal static class PlantUnlockCompat
{
	[HarmonyPrefix]
	private static bool Prefix(PlantType plantType, ref bool __result)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		if (!CustomCore.CustomPlants.ContainsKey(plantType))
		{
			return true;
		}
		__result = true;
		return false;
	}
}
