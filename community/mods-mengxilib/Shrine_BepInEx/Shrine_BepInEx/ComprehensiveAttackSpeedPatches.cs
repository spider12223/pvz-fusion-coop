using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace Shrine_BepInEx;

[HarmonyPatch]
public static class ComprehensiveAttackSpeedPatches
{
	private static Dictionary<Plant, bool> processedPlants = new Dictionary<Plant, bool>();

	[HarmonyPostfix]
	[HarmonyPatch(typeof(Plant), "Start")]
	public static void PlantStartPostfix(Plant __instance)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		try
		{
			if (CheckShrineOnField() && (UnityEngine.Object)(object)__instance != null && (int)__instance.thePlantType != 820)
			{
				ApplyComprehensiveAttackSpeed(__instance);
			}
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Core.Instance.Logger;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(43, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Shrine植物BepInEx版本: PlantStartPostfix 执行失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			logger.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}

	public static void PlantUpdatePostfix(Plant __instance)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		try
		{
			if (CheckShrineOnField() && (UnityEngine.Object)(object)__instance != null && (int)__instance.thePlantType != 820)
			{
				EnsureAttackSpeedBoost(__instance);
			}
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Core.Instance.Logger;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(44, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Shrine植物BepInEx版本: PlantUpdatePostfix 执行失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			logger.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}

	private static void ApplyComprehensiveAttackSpeed(Plant plant)
	{
		try
		{
			FieldInfo field = ((object)plant).GetType().GetField("thePlantAttackCountDown", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (field != null)
			{
				float num = (float)field.GetValue(plant);
				field.SetValue(plant, Math.Max(0f, num - 0.5f));
			}
			Animator component = ((Component)(object)plant).GetComponent<Animator>();
			if (component != null)
			{
				component.speed = 3f;
			}
			FieldInfo field2 = ((object)plant).GetType().GetField("cd", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (field2 != null)
			{
				_ = (float)field2.GetValue(plant);
				field2.SetValue(plant, 0f);
			}
			FieldInfo field3 = ((object)plant).GetType().GetField("thePlantAttackInterval", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (field3 != null)
			{
				field3.SetValue(plant, 0f);
			}
			Shooter val = (Shooter)(object)((plant is Shooter) ? plant : null);
			if ((UnityEngine.Object)(object)val != null)
			{
				FieldInfo field4 = ((object)val).GetType().GetField("theAttackInterval", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (field4 != null)
				{
					field4.SetValue(val, 0f);
				}
			}
			if (!processedPlants.ContainsKey(plant))
			{
				processedPlants[plant] = true;
			}
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Core.Instance.Logger;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(55, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Shrine植物BepInEx版本: ApplyComprehensiveAttackSpeed 执行失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			logger.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}

	private static void EnsureAttackSpeedBoost(Plant plant)
	{
		try
		{
			FieldInfo field = ((object)plant).GetType().GetField("thePlantAttackCountDown", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (field != null && (float)field.GetValue(plant) > 0f)
			{
				field.SetValue(plant, 0f);
			}
			Animator component = ((Component)(object)plant).GetComponent<Animator>();
			if (component != null && component.speed < 3f)
			{
				component.speed = 3f;
			}
			FieldInfo field2 = ((object)plant).GetType().GetField("cd", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (field2 != null && (float)field2.GetValue(plant) > 0f)
			{
				field2.SetValue(plant, 0f);
			}
			ModifyAllAttackIntervalFields(plant);
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Core.Instance.Logger;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(48, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Shrine植物BepInEx版本: EnsureAttackSpeedBoost 执行失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			logger.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}

	private static void ModifyAllAttackIntervalFields(Plant plant)
	{
		try
		{
			string[] array = new string[8] { "thePlantAttackInterval", "attackInterval", "theAttackInterval", "shootInterval", "fireInterval", "cd", "field_Public_Single_1", "field_Public_Single_2" };
			foreach (string name in array)
			{
				FieldInfo field = ((object)plant).GetType().GetField(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (field != null && field.FieldType == typeof(float) && (float)field.GetValue(plant) > 0f)
				{
					field.SetValue(plant, 0f);
				}
			}
			Shooter val = (Shooter)(object)((plant is Shooter) ? plant : null);
			if (!((UnityEngine.Object)(object)val != null))
			{
				return;
			}
			array = new string[4] { "theAttackInterval", "attackInterval", "shootInterval", "fireInterval" };
			foreach (string name2 in array)
			{
				FieldInfo field2 = ((object)val).GetType().GetField(name2, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (field2 != null && field2.FieldType == typeof(float) && (float)field2.GetValue(val) > 0f)
				{
					field2.SetValue(val, 0f);
				}
			}
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Core.Instance.Logger;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(55, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Shrine植物BepInEx版本: ModifyAllAttackIntervalFields 执行失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			logger.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}

	private static bool CheckShrineOnField()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)Board.Instance == null || Lawnf.GetAllPlants() == null)
			{
				return false;
			}
			if (Time.frameCount % 10 == 0)
			{
				foreach (Plant allPlant in Lawnf.GetAllPlants())
				{
					if ((UnityEngine.Object)(object)allPlant != null && (int)allPlant.thePlantType == 820)
					{
						return true;
					}
				}
			}
			return false;
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Core.Instance.Logger;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(44, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Shrine植物BepInEx版本: CheckShrineOnField 执行失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			logger.LogError(bepInExErrorLogInterpolatedStringHandler);
			return false;
		}
	}

	[HarmonyPostfix]
	[HarmonyPatch(typeof(Plant), "Die")]
	public static void PlantDiePostfix(Plant __instance)
	{
		try
		{
			if (processedPlants.ContainsKey(__instance))
			{
				processedPlants.Remove(__instance);
			}
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Core.Instance.Logger;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(41, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Shrine植物BepInEx版本: PlantDiePostfix 执行失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			logger.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}
}
