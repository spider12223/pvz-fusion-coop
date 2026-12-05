using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace WaterPot.BepInEx;

[HarmonyPatch(typeof(Garden))]
internal static class Garden_IsWaterBox_Patch
{
	[HarmonyPrefix]
	[HarmonyPatch("IsWaterBox", new Type[]
	{
		typeof(int),
		typeof(int)
	})]
	public static bool PrefixInt(Garden __instance, int theColumn, int theRow, ref bool __result)
	{
		if (WaterPotGridUtility.HasWaterPotNearby(theColumn, theRow))
		{
			__result = true;
			return false;
		}
		return true;
	}

	[HarmonyPrefix]
	[HarmonyPatch("IsWaterBox", new Type[] { typeof(Vector3Int) })]
	public static bool PrefixVector(Garden __instance, Vector3Int box, ref bool __result)
	{
		if (WaterPotGridUtility.HasWaterPotNearby(box.x, box.y))
		{
			__result = true;
			return false;
		}
		return true;
	}
}
