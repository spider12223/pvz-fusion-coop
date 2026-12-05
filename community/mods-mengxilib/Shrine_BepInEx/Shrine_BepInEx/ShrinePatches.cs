using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;

namespace Shrine_BepInEx;

[HarmonyPatch]
public static class ShrinePatches
{
	[HarmonyPrefix]
	[HarmonyPatch(typeof(Plant), "Start")]
	public static void PlantStartPrefix(Plant __instance)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			_ = __instance.thePlantType;
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Core.Instance.Logger;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(42, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Shrine植物BepInEx版本: PlantStartPrefix 执行失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			logger.LogError(bepInExErrorLogInterpolatedStringHandler);
			ManualLogSource logger2 = Core.Instance.Logger;
			bool isEnabled2 = true;
			bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(25, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Shrine植物BepInEx版本: 异常详情: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex);
			}
			logger2.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}
}
