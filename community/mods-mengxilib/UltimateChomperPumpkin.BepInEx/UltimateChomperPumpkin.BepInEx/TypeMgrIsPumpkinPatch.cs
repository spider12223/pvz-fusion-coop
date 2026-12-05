using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;

namespace UltimateChomperPumpkin.BepInEx;

[HarmonyPatch(typeof(TypeMgr), "IsPumpkin")]
internal static class TypeMgrIsPumpkinPatch
{
	[HarmonyPostfix]
	public static void Postfix(ref PlantType theSeedType, ref bool __result)
	{
		try
		{
			if ((int)theSeedType == 1790)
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
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(34, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[究极樱桃堡垒] TypeMgrIsPumpkinPatch错误: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLog.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}
}
