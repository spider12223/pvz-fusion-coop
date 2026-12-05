using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace IceShroomKing.BepInEx;

[HarmonyPatch(typeof(CardUI), "Start")]
internal static class IceShroomKingCardUiStartPatch
{
	[HarmonyPostfix]
	[HarmonyPriority(0)]
	private static void Postfix(CardUI __instance)
	{
		try
		{
			if (!((UnityEngine.Object)(object)__instance == null) && IceShroomKingCardMatch.IsKingCard(__instance))
			{
				float num = (__instance.fullCD = IceShroomKingBoardState.CurrentFullCd());
				if (__instance.CD > num)
				{
					__instance.CD = num;
				}
			}
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(32, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[IceShroomKing] CardUI.Start 补丁：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}
}
