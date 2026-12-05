using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace Apocastar;

[HarmonyPatch(typeof(Plant), "Start")]
public class Apocastar_PlantStart
{
	[HarmonyPostfix]
	public static void Postfix(Plant __instance)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		try
		{
			if ((int)__instance.thePlantType == 821)
			{
				Core.Instance.Logger.LogInfo("Apocastar植物BepInEx版本: 检测到UltimateStar植物，添加Apocastar组件");
				if (((Component)(object)__instance).gameObject.GetComponent<ApocastarComponent>() == null)
				{
					((Component)(object)__instance).gameObject.AddComponent<ApocastarComponent>();
					Core.Instance.Logger.LogInfo("Apocastar植物BepInEx版本: Apocastar组件添加成功");
				}
			}
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Core.Instance.Logger;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(40, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Apocastar植物BepInEx版本: PlantStart补丁执行失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			logger.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}
}
