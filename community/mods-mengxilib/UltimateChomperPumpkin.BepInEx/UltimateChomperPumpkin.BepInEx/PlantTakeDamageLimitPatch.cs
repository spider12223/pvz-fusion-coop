using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace UltimateChomperPumpkin.BepInEx;

[HarmonyPatch(typeof(Plant), "TakeDamage")]
internal static class PlantTakeDamageLimitPatch
{
	[HarmonyPrefix]
	public static void Prefix(Plant __instance, ref int damage, DamageType damageType)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		try
		{
			if (!((UnityEngine.Object)(object)__instance == null) && (int)__instance.thePlantType == 1790 && damage > 4000)
			{
				damage = 4000;
			}
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLog = Core.PluginLog;
			if (pluginLog != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(38, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[究极樱桃堡垒] PlantTakeDamageLimitPatch错误: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLog.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}
}
