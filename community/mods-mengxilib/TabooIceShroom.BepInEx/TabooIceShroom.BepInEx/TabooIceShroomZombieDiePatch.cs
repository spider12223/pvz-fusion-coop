using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace TabooIceShroom.BepInEx;

[HarmonyPatch(typeof(Zombie), "Die")]
internal static class TabooIceShroomZombieDiePatch
{
	[HarmonyPostfix]
	private static void Postfix(Zombie __instance)
	{
		try
		{
			if (!((UnityEngine.Object)(object)__instance == null) && TabooIceDeathrattleTracker.Consume(__instance))
			{
				Board instance = Board.Instance;
				if (!((UnityEngine.Object)(object)instance == null) && TabooIceGraveUtil.TryGetGridFromZombie(__instance, out var col, out var row))
				{
					TabooIceGraveUtil.TrySpawnIceGrave(instance, col, row);
				}
			}
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(22, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[TabooIceShroom] 僵尸亡语：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}
}
