using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace Holo;

[HarmonyPatch(typeof(Shooter))]
public static class DoubleSnowPeaShooterPatch
{
	[HarmonyPatch("Shoot1")]
	[HarmonyPrefix]
	public static bool PreShoot1(DoubleSnowPeaShooter __instance, ref Bullet __result)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		try
		{
			if ((int)((Plant)__instance).thePlantType != -2009)
			{
				return true;
			}
			HoloDouble holoDouble = default;
			if (!((Component)__instance).TryGetComponent<HoloDouble>(out holoDouble))
			{
				return true;
			}
			__result = holoDouble.Shoot();
			return false;
		}
		catch (Exception)
		{
			return true;
		}
	}
}
