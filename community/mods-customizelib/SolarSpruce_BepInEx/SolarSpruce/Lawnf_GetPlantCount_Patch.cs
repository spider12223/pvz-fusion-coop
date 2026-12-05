using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;

namespace SolarSpruce;

[HarmonyPatch(typeof(Lawnf), "GetPlantCount", new Type[]
{
	typeof(PlantType),
	typeof(Board)
})]
public static class Lawnf_GetPlantCount_Patch
{
	[HarmonyPostfix]
	public static void Postfix(ref PlantType theSeedType, ref int __result)
	{
		if ((int)theSeedType == 934)
		{
			__result += Lawnf.GetPlantCount((PlantType)SolarSpruce.PlantID, Board.Instance);
		}
	}
}
