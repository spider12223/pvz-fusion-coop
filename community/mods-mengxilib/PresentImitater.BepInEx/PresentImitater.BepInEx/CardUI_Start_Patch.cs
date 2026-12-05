using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace PresentImitater.BepInEx;

[HarmonyPatch(typeof(CardUI), "Start")]
public static class CardUI_Start_Patch
{
	public static int loopCount;

	[HarmonyPrefix]
	public static void Postfix(CardUI __instance)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		try
		{
			if ((int)__instance.thePlantType == PresentImitater.PlantID && loopCount < 14)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(((Component)(object)__instance).gameObject, ((Component)(object)__instance).transform.parent);
				gameObject.transform.position = ((Component)(object)__instance).transform.position;
				__instance.CD = __instance.fullCD;
				gameObject.GetComponent<CardUI>().CD = gameObject.GetComponent<CardUI>().fullCD;
				loopCount++;
			}
		}
		catch (Exception ex)
		{
			Core instance = Core.Instance;
			if (instance != null)
			{
				ManualLogSource log = instance.Log;
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(38, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[PresentImitater] CardUI.Start补丁执行失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}
}
