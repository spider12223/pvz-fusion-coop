using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace MowerPumpkin.BepInEx;

[HarmonyPatch(typeof(Plant), "TakeDamage")]
internal static class PlantTakeDamageLimitPatch
{
	[HarmonyPrefix]
	public static void Prefix(Plant __instance, ref int damage)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		try
		{
			if (!((UnityEngine.Object)(object)__instance == null) && (int)__instance.thePlantType == 8001 && damage > 50)
			{
				damage = 50;
			}
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLog = Core.PluginLog;
			if (pluginLog != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(16, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[小推车保护壳] 限伤补丁异常：");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLog.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}
}
