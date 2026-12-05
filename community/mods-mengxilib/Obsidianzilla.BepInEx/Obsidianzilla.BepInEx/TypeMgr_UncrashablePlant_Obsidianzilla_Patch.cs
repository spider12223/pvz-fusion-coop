using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace Obsidianzilla.BepInEx;

[HarmonyPatch(typeof(TypeMgr), "UncrashablePlant")]
public static class TypeMgr_UncrashablePlant_Obsidianzilla_Patch
{
	[HarmonyPrefix]
	public static bool Prefix(ref Plant plant, ref bool __result)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)plant != null && (int)plant.thePlantType == 5134)
			{
				__result = true;
				return false;
			}
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(38, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[Obsidianzilla] UncrashablePlant 补丁异常：");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
		return true;
	}
}
