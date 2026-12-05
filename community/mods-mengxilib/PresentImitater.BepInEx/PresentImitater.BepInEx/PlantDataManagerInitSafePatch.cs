using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;

namespace PresentImitater.BepInEx;

[HarmonyPatch(typeof(PlantDataManager), "Init")]
internal static class PlantDataManagerInitSafePatch
{
	[HarmonyFinalizer]
	private static Exception Finalizer(Exception __exception)
	{
		if (__exception != null)
		{
			try
			{
				Core instance = Core.Instance;
				if (instance != null)
				{
					ManualLogSource log = instance.Log;
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(50, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[PresentImitater] PlantDataManager.Init 捕获异常并继续运行：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(__exception.Message);
					}
					log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
			catch
			{
			}
			return null;
		}
		return null;
	}
}
