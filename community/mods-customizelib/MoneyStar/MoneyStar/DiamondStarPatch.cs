using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace MoneyStar;

[HarmonyPatch(typeof(StarFruit))]
public static class DiamondStarPatch
{
	[HarmonyPatch("Shoot1")]
	[HarmonyPrefix]
	public static bool PreShoot1(StarFruit __instance, ref Bullet __result)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		try
		{
			if ((int)((Plant)__instance).thePlantType != -2017)
			{
				return true;
			}
			DiamondStar diamondStar = default;
			if (!((Component)__instance).TryGetComponent<DiamondStar>(out diamondStar))
			{
				return true;
			}
			__result = diamondStar.Shoot1();
			__result = diamondStar.Shoot2();
			__result = diamondStar.Shoot3();
			__result = diamondStar.Shoot4();
			__result = diamondStar.Shoot5();
			return false;
		}
		catch (Exception)
		{
			return true;
		}
	}
}
