using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace MoneyStar;

[HarmonyPatch(typeof(StarFruit))]
public static class SilverStarPatch
{
	[HarmonyPatch("Shoot1")]
	[HarmonyPrefix]
	public static bool PreShoot1(StarFruit __instance, ref Bullet __result)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		try
		{
			if ((int)((Plant)__instance).thePlantType != -2015)
			{
				return true;
			}
			SilverStar silverStar = default;
			if (!((Component)__instance).TryGetComponent<SilverStar>(out silverStar))
			{
				return true;
			}
			__result = silverStar.Shoot1();
			__result = silverStar.Shoot2();
			__result = silverStar.Shoot3();
			__result = silverStar.Shoot4();
			__result = silverStar.Shoot5();
			return false;
		}
		catch (Exception)
		{
			return true;
		}
	}
}
