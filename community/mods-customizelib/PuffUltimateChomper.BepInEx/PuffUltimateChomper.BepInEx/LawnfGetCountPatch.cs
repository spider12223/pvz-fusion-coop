using Il2Cpp;
using MelonLoader;
using System;
using CustomizeLib.MelonLoader;
using HarmonyLib;

namespace PuffUltimateChomper.BepInEx;

[HarmonyPatch(typeof(Lawnf), "GetPlantCount", new Type[]
{
	typeof(PlantType),
	typeof(Board)
})]
public static class LawnfGetCountPatch
{
	[HarmonyPostfix]
	public static void Postfix(PlantType theSeedType, Board board, ref int __result)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if ((int)theSeedType == 903)
		{
			__result += Lawnf.GetPlantCount(((ID)(PuffUltimateChomper.PlantID)), board);
		}
	}
}
