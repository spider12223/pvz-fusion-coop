using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace HypnoCat;

[HarmonyPatch(typeof(CattailPlant))]
public static class CattailPlantPatch
{
	[HarmonyPatch("Shoot1")]
	[HarmonyPrefix]
	public static bool PreShoot1(CattailPlant __instance, ref Bullet __result)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		try
		{
			if ((int)((Plant)__instance).thePlantType != -2012)
			{
				return true;
			}
			HypnoCat hypnoCat = default;
			if (!((Component)__instance).TryGetComponent<HypnoCat>(out hypnoCat))
			{
				return true;
			}
			__result = hypnoCat.Shoot();
			return false;
		}
		catch (Exception)
		{
			return true;
		}
	}
}
