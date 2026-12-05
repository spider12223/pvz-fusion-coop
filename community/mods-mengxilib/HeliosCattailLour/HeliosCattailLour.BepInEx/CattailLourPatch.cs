using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace HeliosCattailLour.BepInEx;

[HarmonyPatch(typeof(CattailLour))]
public static class CattailLourPatch
{
	[HarmonyPatch("Shoot1")]
	[HarmonyPrefix]
	public static bool PreShoot1(CattailLour __instance, ref Bullet __result)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		try
		{
			if ((int)((Plant)__instance).thePlantType != 1707)
			{
				return true;
			}
			if (!((Component)(object)__instance).TryGetComponent(out HeliosCattailLour component))
			{
				return true;
			}
			__result = component.Shoot();
			return false;
		}
		catch (Exception ex)
		{
			Debug.LogError("HeliosCattailLour: Error in CattailLourPatch.PreShoot1: " + ex.Message);
			Debug.LogError("HeliosCattailLour: Stack trace: " + ex.StackTrace);
			return true;
		}
	}
}
