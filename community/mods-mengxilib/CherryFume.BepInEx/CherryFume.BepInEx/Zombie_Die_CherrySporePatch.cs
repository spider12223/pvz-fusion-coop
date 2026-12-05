using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace CherryFume.BepInEx;

[HarmonyPatch(typeof(Zombie), "Die")]
internal static class Zombie_Die_CherrySporePatch
{
	[HarmonyPrefix]
	private static void Prefix(Zombie __instance)
	{
		try
		{
			if (!((UnityEngine.Object)(object)__instance == null) && CherrySporeDeathTracker.TryConsumeAndExplode(__instance))
			{
				CherrySporeDebuff component = ((Component)(object)__instance).gameObject.GetComponent<CherrySporeDebuff>();
				if (component != null)
				{
					component.ForceCleanup();
				}
			}
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(18, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[CherryFume] 僵尸亡语：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}
}
