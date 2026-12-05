using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace MowerPumpkin.BepInEx;

[HarmonyPatch(typeof(Helmet), "Use")]
internal static class HelmetUsePatch
{
	[HarmonyPrefix]
	public static bool Prefix(Helmet __instance)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)__instance == null)
			{
				return true;
			}
			Mouse instance = Mouse.Instance;
			if ((UnityEngine.Object)(object)instance == null)
			{
				return true;
			}
			List<Plant> list = Lawnf.Get1x1Plants(instance.theMouseColumn, instance.theMouseRow);
			if (list == null)
			{
				return true;
			}
			foreach (Plant item in list)
			{
				if (!((UnityEngine.Object)(object)item == null) && (int)item.thePlantType == 8001)
				{
					MowerPumpkinUtil.HealFromIron(item);
					UnityEngine.Object.Destroy(((Component)(object)__instance).gameObject);
					return false;
				}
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
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[小推车保护壳] 头盔喂食异常：");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLog.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
		return true;
	}
}
