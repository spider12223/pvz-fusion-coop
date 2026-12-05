using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace GoldApple.BepInEx;

[HarmonyPatch(typeof(TypeMgr), "UncrashablePlant")]
public static class TypeMgr_UncrashablePlant_Patch
{
	[HarmonyPrefix]
	public static bool Prefix(ref Plant plant, ref bool __result)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)plant != null && (int)plant.thePlantType == 4035 && StarUpHelper.HasStarUp(plant))
			{
				__result = true;
				return false;
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[GoldApple] TypeMgr_UncrashablePlant_Patch 异常：" + ex.Message);
		}
		return true;
	}
}
