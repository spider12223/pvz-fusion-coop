using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace MowerPumpkin.BepInEx;

[HarmonyPatch(typeof(GameAPP), "Start")]
internal static class GameAPPStartPatch
{
	[HarmonyPostfix]
	public static void Postfix()
	{
		try
		{
			if (!((UnityEngine.Object)(object)GameAPP.Instance == null) && !(((Component)(object)GameAPP.Instance).gameObject == null) && ((Component)(object)GameAPP.Instance).gameObject.GetComponent<MowerPumpkinManager>() == null)
			{
				((Component)(object)GameAPP.Instance).gameObject.AddComponent<MowerPumpkinManager>();
			}
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLog = Core.PluginLog;
			if (pluginLog != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(19, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[小推车保护壳] 配方驱动器挂载失败：");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLog.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}
}
