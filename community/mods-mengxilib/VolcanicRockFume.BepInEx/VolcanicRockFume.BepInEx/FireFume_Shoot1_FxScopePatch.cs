using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace VolcanicRockFume.BepInEx;

[HarmonyPatch(typeof(FireFume), "Shoot1")]
internal static class FireFume_Shoot1_FxScopePatch
{
	private static void Prefix(FireFume __instance)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)__instance != null && (int)((Plant)__instance).thePlantType == VolcanicRockFume.PlantID)
		{
			VolcanicRockFumeFxScope.InVolcanicShoot = true;
			VolcanicRockFumeFxScope.CurrentFireFume = __instance;
		}
	}

	private static void Postfix(FireFume __instance)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)__instance != null && (int)((Plant)__instance).thePlantType == VolcanicRockFume.PlantID)
		{
			VolcanicRockFumeFxScope.InVolcanicShoot = false;
			VolcanicRockFumeFxScope.CurrentFireFume = null;
		}
	}

	private static Exception Finalizer(FireFume __instance, Exception __exception)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)__instance != null && (int)((Plant)__instance).thePlantType == VolcanicRockFume.PlantID)
		{
			VolcanicRockFumeFxScope.InVolcanicShoot = false;
			VolcanicRockFumeFxScope.CurrentFireFume = null;
		}
		return __exception;
	}
}
