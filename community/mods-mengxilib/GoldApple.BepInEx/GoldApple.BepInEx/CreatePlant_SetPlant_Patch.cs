using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace GoldApple.BepInEx;

[HarmonyPatch(typeof(CreatePlant), "SetPlant")]
public static class CreatePlant_SetPlant_Patch
{
	[HarmonyPrefix]
	public static bool Prefix(CreatePlant __instance, int newColumn, int newRow, PlantType theSeedType, Plant targetPlant, Vector2 puffV, bool isFreeSet, bool withEffect, Plant hidplant, ref Plant __result)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)targetPlant != null && (int)targetPlant.thePlantType == 4035 && StarUpHelper.HasStarUp(targetPlant) && targetPlant.thePlantColumn > newColumn && !isFreeSet && !withEffect)
			{
				__result = null;
				return false;
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[GoldApple] CreatePlant_SetPlant_Patch 异常：" + ex.Message);
		}
		return true;
	}
}
