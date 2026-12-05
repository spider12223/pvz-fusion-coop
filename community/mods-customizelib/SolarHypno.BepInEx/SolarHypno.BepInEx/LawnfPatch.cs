using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;

namespace SolarHypno.BepInEx;

[HarmonyPatch(typeof(Lawnf))]
public static class LawnfPatch
{
	[HarmonyPatch("GetPlantCount", new Type[]
	{
		typeof(PlantType),
		typeof(Board)
	})]
	public static void Postfix(ref PlantType theSeedType, ref Board board, ref int __result)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if ((int)theSeedType == 934)
		{
			__result += Lawnf.GetPlantCount(SolarHypno.PlantID, board);
		}
	}
}
