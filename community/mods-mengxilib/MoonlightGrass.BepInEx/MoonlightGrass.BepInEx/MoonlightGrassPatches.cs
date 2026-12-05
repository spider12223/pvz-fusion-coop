using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace MoonlightGrass.BepInEx;

[HarmonyPatch]
internal static class MoonlightGrassPatches
{
	private static bool IsMoonlightGrass(Producer producer)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)producer != null)
		{
			return (int)((Plant)producer).thePlantType == 5177;
		}
		return false;
	}

	[HarmonyPatch(typeof(Producer), "ProduceSun")]
	[HarmonyPrefix]
	private static bool Producer_ProduceSun_Block(Producer __instance)
	{
		return !IsMoonlightGrass(__instance);
	}

	[HarmonyPatch(typeof(Producer), "ProduceSunWithNoSound")]
	[HarmonyPrefix]
	private static bool Producer_ProduceSunWithNoSound_Block(Producer __instance)
	{
		return !IsMoonlightGrass(__instance);
	}

	[HarmonyPatch(typeof(CreatePlant), "CheckBox")]
	[HarmonyPostfix]
	private static void CheckBox_Postfix(int theBoxColumn, int theBoxRow, PlantType theSeedType, ref bool __result)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		try
		{
			if ((int)theSeedType == 5178)
			{
				List<Plant> list = Lawnf.Get1x1Plants(theBoxColumn, theBoxRow);
				if (list != null && list.Count > 0)
				{
					__result = true;
				}
			}
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(27, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[MoonlightGrass] CheckBox: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	[HarmonyPatch(typeof(Plant), "Start")]
	[HarmonyPostfix]
	private static void PlantStart_EnsureMoonlightComponent(Plant __instance)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		try
		{
			if (!((UnityEngine.Object)(object)__instance == null) && (int)__instance.thePlantType == 5178 && ((Component)(object)__instance).gameObject.GetComponent<MoonlightComponent>() == null)
			{
				((Component)(object)__instance).gameObject.AddComponent<MoonlightComponent>();
			}
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(30, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[MoonlightGrass] Plant.Start: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	[HarmonyPatch(typeof(Chomper), "ToChew")]
	[HarmonyPostfix]
	private static void ChomperToChew_AccelerateDigestIfBuffed(Chomper __instance)
	{
		try
		{
			if (!((UnityEngine.Object)(object)__instance == null) && MoonlightSkillCooldownBuff.IsActive((Plant)(object)__instance))
			{
				MoonlightSkillCooldownHelper.AccelerateChomperDigestAtStart((Plant)(object)__instance);
			}
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(33, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[MoonlightGrass] Chomper.ToChew: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	internal static void PlantUpdate_MoonlightAttackSpeedBuff(Plant __instance)
	{
		try
		{
			MoonlightAttackSpeedBuff.Tick(__instance);
			MoonlightSkillCooldownBuff.Tick(__instance);
		}
		catch
		{
		}
	}
}
