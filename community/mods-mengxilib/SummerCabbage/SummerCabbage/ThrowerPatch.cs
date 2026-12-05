using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace SummerCabbage;

[HarmonyPatch(typeof(Thrower))]
public static class ThrowerPatch
{
	[HarmonyPatch("Shoot1")]
	[HarmonyPrefix]
	public static bool PreShoot1(Thrower __instance, ref Bullet __result)
	{
		try
		{
			SummerCabbage summerCabbage;
			if ((UnityEngine.Object)(object)__instance == null)
			{
				summerCabbage = null;
			}
			else
			{
				GameObject gameObject = ((Component)(object)__instance).gameObject;
				summerCabbage = ((gameObject != null) ? gameObject.GetComponent<SummerCabbage>() : null);
			}
			SummerCabbage summerCabbage2 = summerCabbage;
			if (summerCabbage2 == null)
			{
				return true;
			}
			__result = summerCabbage2.Shoot();
			return false;
		}
		catch (Exception)
		{
			return true;
		}
	}
}
