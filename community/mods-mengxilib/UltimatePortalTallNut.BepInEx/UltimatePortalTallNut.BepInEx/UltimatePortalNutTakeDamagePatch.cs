using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace UltimatePortalTallNut.BepInEx;

[HarmonyPatch(typeof(Plant), "TakeDamage", new Type[]
{
	typeof(int),
	typeof(IDamageMaker),
	typeof(DamageType),
	typeof(PlantType),
	typeof(bool)
})]
internal static class UltimatePortalNutTakeDamagePatch
{
	[HarmonyPrefix]
	private static bool Prefix(Plant __instance, ref int damage, IDamageMaker damageFrom, DamageType damageType, PlantType reportType, bool fix, ref int __state)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		__state = 0;
		try
		{
			UltimatePortalNut val = (UltimatePortalNut)(object)((__instance is UltimatePortalNut) ? __instance : null);
			if ((UnityEngine.Object)(object)val == null || (int)((Plant)val).thePlantType != 5125)
			{
				return true;
			}
			UltimatePortalTallNutComponent component = ((Component)(object)val).GetComponent<UltimatePortalTallNutComponent>();
			if (component == null)
			{
				return true;
			}
			__state = ((Plant)val).thePlantHealth;
			if (component.ShouldIgnoreDamage())
			{
				return false;
			}
			if (damage > 1000)
			{
				damage = 1000;
			}
		}
		catch (Exception ex)
		{
			Core instance = Core.Instance;
			if (instance != null)
			{
				ManualLogSource log = instance.Log;
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(43, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[UltimatePortalTallNut] TakeDamage Prefix: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
		return true;
	}

	[HarmonyPostfix]
	private static void Postfix(Plant __instance, int __state)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		try
		{
			UltimatePortalNut val = (UltimatePortalNut)(object)((__instance is UltimatePortalNut) ? __instance : null);
			if (!((UnityEngine.Object)(object)val == null) && (int)((Plant)val).thePlantType == 5125 && __state > 0)
			{
				int thePlantHealth = ((Plant)val).thePlantHealth;
				int actualDamage = Math.Max(0, __state - thePlantHealth);
				UltimatePortalTallNutComponent component = ((Component)(object)val).GetComponent<UltimatePortalTallNutComponent>();
				if (component != null)
				{
					component.OnDamageApplied(actualDamage);
				}
			}
		}
		catch (Exception ex)
		{
			Core instance = Core.Instance;
			if (instance != null)
			{
				ManualLogSource log = instance.Log;
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(44, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[UltimatePortalTallNut] TakeDamage Postfix: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}
}
