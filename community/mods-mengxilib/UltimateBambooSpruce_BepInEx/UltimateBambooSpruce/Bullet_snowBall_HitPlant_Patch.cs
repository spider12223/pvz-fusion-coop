using Il2Cpp;
using MelonLoader;
using System;
using System.Reflection;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace UltimateBambooSpruce;

[HarmonyPatch]
public static class Bullet_snowBall_HitPlant_Patch
{
	private static MethodBase? TargetMethod()
	{
		try
		{
			Type type = System.Reflection.Assembly.Load("Assembly-CSharp").GetType("Bullet_snowBall");
			if (type != null)
			{
				return type.GetMethod("HitPlant", BindingFlags.Instance | BindingFlags.Public);
			}
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Core.Logger;
			if (logger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(43, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[究极冬笋云杉] 查找 Bullet_snowBall.HitPlant 方法失败: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				logger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
		return null;
	}

	[HarmonyPostfix]
	public static void Postfix(object __instance, Plant p)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		try
		{
			if (!((UnityEngine.Object)(object)p == null) && !p.isCrashed && (int)p.thePlantType == UltimateBambooSpruceComponent.PlantID)
			{
				UltimateBambooSpruceComponent component = ((Component)(object)p).gameObject.GetComponent<UltimateBambooSpruceComponent>();
				if (component != null)
				{
					component.AddEnergy(1);
				}
			}
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Core.Logger;
			if (logger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(21, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[究极冬笋云杉] 雪球子弹命中补丁异常: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				logger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}
}
