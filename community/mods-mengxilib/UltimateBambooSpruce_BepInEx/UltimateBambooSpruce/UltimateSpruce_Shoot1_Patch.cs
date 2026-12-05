using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace UltimateBambooSpruce;

[HarmonyPatch(typeof(UltimateSpruce), "Shoot1")]
public static class UltimateSpruce_Shoot1_Patch
{
	[HarmonyPrefix]
	public static bool Prefix(UltimateSpruce __instance, ref Bullet? __result)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)__instance == null || (int)((Plant)__instance).thePlantType != UltimateBambooSpruceComponent.PlantID)
		{
			return true;
		}
		if (((Plant)__instance).isCrashed || ((Plant)__instance).thePlantHealth <= 0)
		{
			__result = null;
			return false;
		}
		UltimateBambooSpruceComponent ultimateBambooSpruceComponent = ((Component)(object)__instance).gameObject.GetComponent<UltimateBambooSpruceComponent>();
		if (ultimateBambooSpruceComponent == null)
		{
			try
			{
				ultimateBambooSpruceComponent = ((Component)(object)__instance).gameObject.AddComponent<UltimateBambooSpruceComponent>();
			}
			catch (Exception ex)
			{
				ManualLogSource logger = Core.Logger;
				if (logger != null)
				{
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(26, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[究极冬笋云杉] Shoot1补丁：无法添加组件: ");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					logger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
				__result = null;
				return false;
			}
		}
		try
		{
			__result = ultimateBambooSpruceComponent.AnimShoot_UltimateBambooSpruce();
		}
		catch (Exception ex2)
		{
			ManualLogSource logger = Core.Logger;
			if (logger != null)
			{
				bool isEnabled2 = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(21, 1, ref isEnabled2);
				if (isEnabled2)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[究极冬笋云杉] Shoot1调用异常: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex2.Message);
				}
				logger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
			__result = null;
			return false;
		}
		if ((UnityEngine.Object)(object)__result == null)
		{
			Core.Logger?.LogWarning("[究极冬笋云杉] Shoot1返回null，可能是植物状态异常或子弹创建失败");
			return false;
		}
		if (((Component)(object)__result).gameObject == null)
		{
			Core.Logger?.LogWarning("[究极冬笋云杉] Shoot1返回的子弹gameObject为null");
			__result = null;
			return false;
		}
		return false;
	}
}
