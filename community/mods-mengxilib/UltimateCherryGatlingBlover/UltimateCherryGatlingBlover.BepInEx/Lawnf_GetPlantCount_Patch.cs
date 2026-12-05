using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace UltimateCherryGatlingBlover.BepInEx;

[HarmonyPatch(typeof(Lawnf), "GetPlantCount", new Type[]
{
	typeof(PlantType),
	typeof(Board)
})]
public static class Lawnf_GetPlantCount_Patch
{
	[HarmonyPostfix]
	public static void Postfix(PlantType theSeedType, Board board, ref int __result)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		if (!((UnityEngine.Object)(object)board == null) && (int)theSeedType == 1722)
		{
			int plantCount = Lawnf.GetPlantCount((PlantType)939, board);
			int num = __result;
			__result = plantCount + num;
		}
	}
}
