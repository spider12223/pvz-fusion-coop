using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;

namespace MowerPumpkin.BepInEx;

[HarmonyPatch(typeof(TypeMgr), "IsMagnetPlants")]
internal static class TypeMgrIsMagnetPlantsPatch
{
	[HarmonyPostfix]
	public static void Postfix(PlantType thePlantType, ref bool __result)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		try
		{
			if (__result && (int)thePlantType == 8001)
			{
				__result = false;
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
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[小推车保护壳] 磁力链屏蔽异常：");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLog.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}
}
