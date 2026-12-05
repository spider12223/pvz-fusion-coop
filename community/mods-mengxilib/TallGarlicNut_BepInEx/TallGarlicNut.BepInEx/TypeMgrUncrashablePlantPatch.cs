using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace TallGarlicNut.BepInEx;

[HarmonyPatch(typeof(TypeMgr), "UncrashablePlant")]
public class TypeMgrUncrashablePlantPatch
{
	[HarmonyPrefix]
	public static bool Prefix(ref Plant plant, ref bool __result)
	{
		try
		{
			if (IsTallGarlicNut(plant))
			{
				__result = true;
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			Debug.LogError("TallGarlicNut: 检查植物碾压免疫时发生错误: " + ex.Message + "\n" + ex.StackTrace);
			return true;
		}
	}

	private static bool IsTallGarlicNut(Plant plant)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)plant != null)
		{
			return (int)plant.thePlantType == TallGarlicNut.PlantID;
		}
		return false;
	}
}
