using Il2Cpp;
using MelonLoader;
using System;
using System.Reflection;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace Shrine_BepInEx;

[HarmonyPatch]
public static class ExtremeAttackSpeedPatches
{
	private static bool shrineOnField = false;

	private static int lastCheckFrame = -1;

	private static bool previousShrineState = false;

	[HarmonyPostfix]
	[HarmonyPatch(typeof(Plant), "UpdateAttackCountDown")]
	public static void PlantUpdateAttackCountDownPostfix(Plant __instance)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Invalid comparison between Unknown and I4
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Invalid comparison between Unknown and I4
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Invalid comparison between Unknown and I4
		try
		{
			if (Time.frameCount != lastCheckFrame)
			{
				lastCheckFrame = Time.frameCount;
				previousShrineState = shrineOnField;
				shrineOnField = false;
				foreach (Plant allPlant in Lawnf.GetAllPlants())
				{
					if ((UnityEngine.Object)(object)allPlant != null && (int)allPlant.thePlantType == 820)
					{
						shrineOnField = true;
						break;
					}
				}
				if (previousShrineState && !shrineOnField)
				{
					RestoreNormalAttackSpeed();
				}
			}
			if (shrineOnField && (UnityEngine.Object)(object)__instance != null && (int)__instance.thePlantType != 820 && (int)__instance.thePlantType != 909)
			{
				__instance.thePlantAttackCountDown = -1f;
			}
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Core.Instance.Logger;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(59, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Shrine植物BepInEx版本: PlantUpdateAttackCountDownPostfix 执行失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			logger.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}

	private static void RestoreNormalAttackSpeed()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		try
		{
			foreach (Plant allPlant in Lawnf.GetAllPlants())
			{
				if ((UnityEngine.Object)(object)allPlant != null && (int)allPlant.thePlantType != 820)
				{
					allPlant.thePlantAttackCountDown = 0f;
					Animator component = ((Component)(object)allPlant).GetComponent<Animator>();
					if (component != null)
					{
						component.speed = 1f;
					}
					FieldInfo field = ((object)allPlant).GetType().GetField("cd", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
					if (field != null)
					{
						field.SetValue(allPlant, 1f);
					}
				}
			}
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Core.Instance.Logger;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(50, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Shrine植物BepInEx版本: RestoreNormalAttackSpeed 执行失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			logger.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}
}
