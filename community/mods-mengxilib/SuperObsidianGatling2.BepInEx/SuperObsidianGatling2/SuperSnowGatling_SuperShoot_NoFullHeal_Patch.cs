using Il2Cpp;
using MelonLoader;
using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace SuperObsidianGatling2;

[HarmonyPatch(typeof(SuperSnowGatling))]
internal static class SuperSnowGatling_SuperShoot_NoFullHeal_Patch
{
	internal static bool IsInSuperShoot;

	internal static SuperSnowGatling SuperShootContext;

	[HarmonyTargetMethod]
	private static MethodBase TargetMethod()
	{
		try
		{
			return typeof(SuperSnowGatling).GetMethod("SuperShoot", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[1] { typeof(float) }, null);
		}
		catch
		{
			return null;
		}
	}

	[HarmonyPrefix]
	private static void Prefix(SuperSnowGatling __instance, out int __state)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		__state = 0;
		try
		{
			if (!((UnityEngine.Object)(object)__instance == null) && (int)((Plant)__instance).thePlantType == SuperObsidianGatling.PlantID)
			{
				IsInSuperShoot = true;
				SuperShootContext = __instance;
				__state = ((Plant)__instance).thePlantHealth;
			}
		}
		catch
		{
			__state = 0;
		}
	}

	[HarmonyPostfix]
	private static void Postfix(SuperSnowGatling __instance, int __state)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		try
		{
			if (!((UnityEngine.Object)(object)__instance == null) && (int)((Plant)__instance).thePlantType == SuperObsidianGatling.PlantID && __state > 0 && !((Plant)__instance).starUp && ((Plant)__instance).thePlantHealth > __state)
			{
				((Plant)__instance).thePlantHealth = __state;
				((Plant)__instance).UpdateText();
			}
		}
		catch
		{
		}
		finally
		{
			IsInSuperShoot = false;
			SuperShootContext = null;
		}
	}
}
