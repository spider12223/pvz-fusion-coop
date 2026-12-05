using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace MoneyStar;

[HarmonyPatch(typeof(StarFruit))]
public static class GoldStarPatch
{
	[HarmonyPatch("Shoot1")]
	[HarmonyPrefix]
	public static bool PreShoot1(StarFruit __instance, ref Bullet __result)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		try
		{
			if ((int)((Plant)__instance).thePlantType != -2016)
			{
				return true;
			}
			GoldStar goldStar = default;
			if (!((Component)__instance).TryGetComponent<GoldStar>(out goldStar))
			{
				return true;
			}
			__result = goldStar.Shoot1();
			__result = goldStar.Shoot2();
			__result = goldStar.Shoot3();
			__result = goldStar.Shoot4();
			__result = goldStar.Shoot5();
			return false;
		}
		catch (Exception)
		{
			return true;
		}
	}
}
