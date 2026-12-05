using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace OlivionLunarCabbage.BepInEx;

[HarmonyPatch(typeof(Plant), "Start")]
public static class PlantStartPatch
{
	[HarmonyPrefix]
	public static bool PrePlantStart(Plant __instance)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)__instance == null)
			{
				return true;
			}
			if ((int)__instance.thePlantType == OblivionLunarCabbageComponent.PlantID)
			{
				if (Core.Instance != null)
				{
					ManualLogSource log = Core.Instance.Log;
					bool isEnabled = true;
					BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(56, 0, ref isEnabled);
					if (isEnabled)
					{
						bepInExInfoLogInterpolatedStringHandler.AppendLiteral("OblivionLunarCabbage: 拦截 Plant.Start() 执行，使用自定义组件Start()");
					}
					log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
				}
				return false;
			}
		}
		catch (Exception ex)
		{
			if (Core.Instance != null)
			{
				ManualLogSource log2 = Core.Instance.Log;
				bool isEnabled2 = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(42, 1, ref isEnabled2);
				if (isEnabled2)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("OblivionLunarCabbage: PrePlantStart 检查失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log2.LogError(bepInExErrorLogInterpolatedStringHandler);
				ManualLogSource log3 = Core.Instance.Log;
				bool isEnabled3 = true;
				bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(28, 1, ref isEnabled3);
				if (isEnabled3)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("OblivionLunarCabbage: 错误堆栈: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex);
				}
				log3.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
		return true;
	}
}
