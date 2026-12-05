using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace UltimatePortalSunNut.BepInEx;

[HarmonyPatch(typeof(Plant), "DecreaseHealth", new Type[] { typeof(int) })]
public static class UltimatePortalNutDecreaseHealthPatch
{
	[HarmonyPostfix]
	public static void Postfix(Plant __instance, int value)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		try
		{
			UltimatePortalNut val = (UltimatePortalNut)(object)((__instance is UltimatePortalNut) ? __instance : null);
			if ((UnityEngine.Object)(object)val == null || (int)((Plant)val).thePlantType != 5087)
			{
				return;
			}
			UltimatePortalSunNutComponent state = UltimatePortalSunNutComponent.GetState(val);
			if (state == null)
			{
				return;
			}
			((Plant)val).attributeCount = ((Plant)val).attributeCount + value;
			if (((Plant)val).attributeCount < 2000)
			{
				return;
			}
			state.Revive(val);
			state.restoreCount++;
			((Plant)val).attributeCount = 0;
			if (state.restoreTimer > 0f)
			{
				if (state.restoreCount > 3)
				{
					((Plant)val).thePlantHealth = ((Plant)val).thePlantHealth - 500;
					((Plant)val).UpdateText();
					((Plant)val).ReplaceSprite();
				}
			}
			else
			{
				state.restoreTimer = 10f;
			}
		}
		catch (Exception ex)
		{
			Core instance = Core.Instance;
			if (instance != null)
			{
				ManualLogSource log = instance.Log;
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(63, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[UltimatePortalSunNut] UltimatePortalNutDecreaseHealthPatch错误: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}
}
