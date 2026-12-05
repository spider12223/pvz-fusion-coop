using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace Holo;

[HarmonyPatch(typeof(SnowPeaShooter))]
public static class SnowPeaShooterPatch
{
	[HarmonyPatch("Shoot1")]
	[HarmonyPrefix]
	public static bool PreShoot1(SnowPeaShooter __instance, ref Bullet __result)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		try
		{
			if ((int)((Plant)__instance).thePlantType != -2008)
			{
				return true;
			}
			HoloPeashooter holoPeashooter = default;
			if (!((Component)__instance).TryGetComponent<HoloPeashooter>(out holoPeashooter))
			{
				return true;
			}
			__result = holoPeashooter.Shoot();
			return false;
		}
		catch (Exception)
		{
			return true;
		}
	}
}
