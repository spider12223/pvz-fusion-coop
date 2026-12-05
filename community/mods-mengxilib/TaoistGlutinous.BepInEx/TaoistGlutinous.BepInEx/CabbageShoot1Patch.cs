using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace TaoistGlutinous.BepInEx;

[HarmonyPatch(typeof(Thrower), "Shoot1")]
public static class CabbageShoot1Patch
{
	[HarmonyPrefix]
	public static bool Prefix(Thrower __instance)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)__instance == null)
		{
			return true;
		}
		if ((int)((Plant)__instance).thePlantType != 5241)
		{
			return true;
		}
		try
		{
			TaoistGlutinous component = ((Component)(object)__instance).gameObject.GetComponent<TaoistGlutinous>();
			if (component != null)
			{
				component.Attack();
			}
			else
			{
				Core.Log?.LogWarning("[TaoistGlutinous] 植物实例缺少 TaoistGlutinous 组件，跳过攻击");
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Core.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(31, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[TaoistGlutinous] Shoot1 补丁异常: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
		return false;
	}
}
