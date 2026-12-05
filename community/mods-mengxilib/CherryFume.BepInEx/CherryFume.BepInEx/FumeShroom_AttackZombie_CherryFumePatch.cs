using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace CherryFume.BepInEx;

[HarmonyPatch(typeof(FumeShroom), "AttackZombie")]
internal static class FumeShroom_AttackZombie_CherryFumePatch
{
	[HarmonyPrefix]
	private static bool Prefix(FumeShroom __instance)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)__instance == null || (int)((Plant)__instance).thePlantType != 5179)
			{
				return true;
			}
			CherryFumeComponent component = ((Component)(object)__instance).gameObject.GetComponent<CherryFumeComponent>();
			if (component != null)
			{
				component.OnAttackZombie();
			}
			return false;
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(26, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[CherryFume] AttackZombie：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
			return true;
		}
	}
}
