using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace MengxiLib.MelonLoader.Extra.PlantExtra.IPlantEvent;

[HarmonyPatch(typeof(SavePlantData))]
[HarmonyPriority(800)]
public static class SavePlantDataPatch
{
	[HarmonyPatch("LoadData")]
	[HarmonyPrefix]
	public static void PreLoadData(SavePlantData __instance, ref Plant plant)
	{
		PlantEvent.AfterDeserialized((Component)(object)plant, __instance, TriggerType.Pre);
	}

	[HarmonyPatch("LoadData")]
	[HarmonyPostfix]
	public static void PostLoadData(SavePlantData __instance, ref Plant plant)
	{
		PlantEvent.AfterDeserialized((Component)(object)plant, __instance, TriggerType.Post);
	}

	[HarmonyPatch(MethodType.Constructor, new Type[] { typeof(Plant) })]
	[HarmonyPrefix]
	public static void PreCtor(SavePlantData __instance, Plant plant)
	{
		if (__instance == null || (UnityEngine.Object)(object)plant == null)
		{
			return;
		}
		try
		{
			PlantEvent.BeforeSerialized((Component)(object)plant, __instance, TriggerType.Pre);
		}
		catch (Exception t)
		{
			ManualLogSource cLogger = CustomCore.CLogger;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(32, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[存档] BeforeSerialized(Pre) 抛出异常：");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(t);
			}
			cLogger.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}

	[HarmonyPatch(MethodType.Constructor, new Type[] { typeof(Plant) })]
	[HarmonyPostfix]
	public static void PostCtor(SavePlantData __instance, Plant plant)
	{
		if (__instance == null || (UnityEngine.Object)(object)plant == null)
		{
			return;
		}
		try
		{
			PlantEvent.BeforeSerialized((Component)(object)plant, __instance, TriggerType.Post);
		}
		catch (Exception t)
		{
			ManualLogSource cLogger = CustomCore.CLogger;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(33, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[存档] BeforeSerialized(Post) 抛出异常：");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(t);
			}
			cLogger.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}
}
