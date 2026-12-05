using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace SunnyCommando_BepInEx;

[HarmonyPatch(typeof(Shooter))]
internal static class ShooterPatch
{
	private static bool _loggedShooterException;

	[HarmonyPrefix]
	[HarmonyPatch("Update")]
	private static void EnsureShootBone(Shooter __instance)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)((Plant)__instance).thePlantType == 806 && !(((Plant)__instance).shoot != null))
		{
			Transform transform = SunnyCommandoBehaviour.TryResolveShoot(((Component)(object)__instance).transform);
			if (transform == null)
			{
				transform = SunnyCommandoBehaviour.CreateFallbackShoot(((Component)(object)__instance).transform);
			}
			((Plant)__instance).shoot = transform;
		}
	}

	[HarmonyFinalizer]
	[HarmonyPatch("Update")]
	private static Exception SuppressShooterException(Shooter __instance, Exception __exception)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		if (__exception == null || (int)((Plant)__instance).thePlantType != 806)
		{
			return __exception;
		}
		if (!_loggedShooterException)
		{
			Debug.LogWarning($"SunnyCommando_BepInEx: Shooter.Update 抛出了异常，已拦截：{__exception}");
			_loggedShooterException = true;
		}
		return null;
	}
}
