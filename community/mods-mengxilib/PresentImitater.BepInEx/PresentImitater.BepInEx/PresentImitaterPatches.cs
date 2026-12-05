using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace PresentImitater.BepInEx;

[HarmonyPatch]
public static class PresentImitaterPatches
{
	private static int nextPlantRefundSun;

	public static void SetNextPlantRefundSun(int sunAmount)
	{
		nextPlantRefundSun = sunAmount;
	}

	[HarmonyPatch(typeof(CreatePlant), "SetPlant")]
	[HarmonyPostfix]
	public static void SetPlant_Postfix(int newColumn, int newRow, PlantType theSeedType, Plant targetPlant, Vector2 puffV, bool isFreeSet, bool withEffect, Plant hidplant)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		try
		{
			if ((int)theSeedType == PresentImitater.PlantID && nextPlantRefundSun > 0)
			{
				if ((UnityEngine.Object)(object)Board.Instance != null)
				{
					Board.Instance.GetSun((float)nextPlantRefundSun, true);
				}
				nextPlantRefundSun = 0;
			}
		}
		catch (Exception ex)
		{
			Core instance = Core.Instance;
			if (instance != null)
			{
				ManualLogSource log = instance.Log;
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(34, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[PresentImitater] SetPlant补丁执行失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	[HarmonyPatch(typeof(DiamondImitater), "AnimExplode")]
	[HarmonyPrefix]
	public static bool AnimExplode_Prefix(DiamondImitater __instance)
	{
		try
		{
			PresentImitater component = ((Component)(object)__instance).GetComponent<PresentImitater>();
			if (component != null)
			{
				component.AnimExplode();
				return false;
			}
		}
		catch (Exception ex)
		{
			Core instance = Core.Instance;
			if (instance != null)
			{
				ManualLogSource log = instance.Log;
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(37, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[PresentImitater] AnimExplode补丁执行失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
		return true;
	}

	[HarmonyPatch(typeof(CreatePlant), "CheckBox")]
	[HarmonyPostfix]
	public static void CheckBox_Postfix(int theBoxColumn, int theBoxRow, PlantType theSeedType, ref bool __result)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		try
		{
			if ((int)theSeedType == PresentImitater.PlantID)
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
			Core instance = Core.Instance;
			if (instance != null)
			{
				ManualLogSource log = instance.Log;
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(34, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[PresentImitater] CheckBox补丁执行失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}
}
