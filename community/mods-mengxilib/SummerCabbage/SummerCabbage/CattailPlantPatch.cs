using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace SummerCabbage;

[HarmonyPatch(typeof(Thrower))]
public static class CattailPlantPatch
{
	[HarmonyPatch("Shoot1")]
	[HarmonyPrefix]
	public static bool PreShoot1(Thrower __instance, ref Bullet __result)
	{
		try
		{
			SummerCabbage summerCabbage = ((Component)(object)__instance)?.gameObject?.GetComponent<SummerCabbage>();
			if (summerCabbage == null)
			{
				return true;
			}
			__result = summerCabbage.Shoot();
			return false;
		}
		catch (Exception)
		{
			return true;
		}
	}
}
