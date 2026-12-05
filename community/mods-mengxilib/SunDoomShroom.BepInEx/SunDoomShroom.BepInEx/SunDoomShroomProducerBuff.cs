using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace SunDoomShroom.BepInEx;

internal static class SunDoomShroomProducerBuff
{
	private const float MinProduceInterval = 0.5f;

	internal static void HalveBoardProducerIntervals()
	{
		try
		{
			List<Plant> allPlants = Lawnf.GetAllPlants();
			if (allPlants == null)
			{
				return;
			}
			for (int i = 0; i < allPlants.Count; i++)
			{
				Plant plant = allPlants[i];
				if (IsSunProducerPlant(plant))
				{
					HalveProduceInterval(plant);
				}
			}
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(21, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[SunDoomShroom] 生产加速：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	private static bool IsSunProducerPlant(Plant plant)
	{
		if ((UnityEngine.Object)(object)plant == null || plant.dying || plant.thePlantHealth <= 0)
		{
			return false;
		}
		try
		{
			if ((UnityEngine.Object)(object)((Il2CppObjectBase)(object)plant).TryCast<Producer>() != null)
			{
				return plant.thePlantProduceInterval > 0.01f;
			}
		}
		catch
		{
		}
		return plant.thePlantProduceInterval > 0.01f;
	}

	private static void HalveProduceInterval(Plant plant)
	{
		try
		{
			float thePlantProduceInterval = plant.thePlantProduceInterval;
			if (thePlantProduceInterval <= 0.5f)
			{
				return;
			}
			plant.thePlantProduceInterval = Math.Max(0.5f, thePlantProduceInterval * 0.5f);
		}
		catch
		{
		}
		try
		{
			float thePlantProduceCountDown = plant.thePlantProduceCountDown;
			if (thePlantProduceCountDown > 0.01f)
			{
				plant.thePlantProduceCountDown = thePlantProduceCountDown * 0.5f;
			}
		}
		catch
		{
		}
	}
}
