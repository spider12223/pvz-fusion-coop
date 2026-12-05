using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace UltimatePortalSunNut.BepInEx;

[HarmonyPatch(typeof(UltimatePortalNut), "OnClicked")]
public static class UltimatePortalNutOnClickedPatch
{
	[HarmonyPrefix]
	public static bool Prefix(UltimatePortalNut __instance, Mouse mouse, ref bool __result)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)__instance == null || (int)((Plant)__instance).thePlantType != 5087)
			{
				return true;
			}
			__result = UltimatePortalSunNutComponent.TryClickSummon(__instance, mouse);
			return false;
		}
		catch (Exception ex)
		{
			Core instance = Core.Instance;
			if (instance != null)
			{
				ManualLogSource log = instance.Log;
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(48, 2, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[UltimatePortalSunNut] OnClicked 处理失败：");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("\n");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.StackTrace);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
			__result = true;
			return false;
		}
	}
}
