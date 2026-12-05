using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace Obsidianzilla.BepInEx;

[HarmonyPatch(typeof(Plant), "Crashed")]
public static class Plant_Crashed_Obsidianzilla_Patch
{
	[HarmonyPrefix]
	public static bool Prefix(Plant __instance, int level, int soundID, Zombie zombie)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)__instance == null || __instance.isCrashed)
		{
			return true;
		}
		if ((int)__instance.thePlantType != 5134)
		{
			return true;
		}
		try
		{
			__instance.isCrashed = false;
			return false;
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(29, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[Obsidianzilla] Crashed 补丁异常：");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
			return true;
		}
	}
}
