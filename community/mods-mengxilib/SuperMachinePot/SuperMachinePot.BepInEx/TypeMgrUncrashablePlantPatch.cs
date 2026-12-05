using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace SuperMachinePot.BepInEx;

[HarmonyPatch(typeof(TypeMgr), "UncrashablePlant")]
public static class TypeMgrUncrashablePlantPatch
{
	[HarmonyPrefix]
	public static bool Prefix(ref Plant plant, ref bool __result)
	{
		try
		{
			if ((UnityEngine.Object)(object)plant == null)
			{
				return true;
			}
			if ((UnityEngine.Object)(object)PlantHelper.FindSuperMachinePotProtector(plant) != null)
			{
				__result = true;
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			Debug.LogError("SuperMachinePot TypeMgrUncrashablePlantPatch: 错误: " + ex.Message);
			return true;
		}
	}
}
