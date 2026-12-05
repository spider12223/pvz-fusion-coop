using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace MowerPumpkin.BepInEx;

[HarmonyPatch(typeof(Plant), "Die")]
internal static class PlantDieResetMowerPatch
{
	private static int _pendingRow = -1;

	private static bool _resetting;

	[HarmonyPrefix]
	public static void Prefix(Plant __instance)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		_pendingRow = -1;
		try
		{
			if ((UnityEngine.Object)(object)__instance != null && (int)__instance.thePlantType == 8001)
			{
				_pendingRow = __instance.thePlantRow;
			}
		}
		catch
		{
			_pendingRow = -1;
		}
	}

	[HarmonyPostfix]
	public static void Postfix()
	{
		int pendingRow = _pendingRow;
		_pendingRow = -1;
		if (pendingRow < 0 || _resetting)
		{
			return;
		}
		try
		{
			_resetting = true;
			MowerPumpkinUtil.ResetRowMower(pendingRow);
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
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[小推车保护壳] 重置小推车异常：");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLog.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
		finally
		{
			_resetting = false;
		}
	}
}
