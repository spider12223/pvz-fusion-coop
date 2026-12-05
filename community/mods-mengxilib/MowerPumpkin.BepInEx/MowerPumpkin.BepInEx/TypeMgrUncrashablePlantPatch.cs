using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace MowerPumpkin.BepInEx;

[HarmonyPatch(typeof(TypeMgr), "UncrashablePlant")]
internal static class TypeMgrUncrashablePlantPatch
{
	[HarmonyPostfix]
	public static void Postfix(Plant plant, ref bool __result)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)plant != null && (int)plant.thePlantType == 8001)
			{
				__result = true;
			}
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLog = Core.PluginLog;
			if (pluginLog != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(17, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[小推车保护壳] 防碾压判定异常：");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLog.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}
}
