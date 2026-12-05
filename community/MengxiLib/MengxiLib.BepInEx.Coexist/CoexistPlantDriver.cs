using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using MengxiLib.MelonLoader.Extra.PlantExtra.IPlantEvent;
using UnityEngine;

namespace MengxiLib.MelonLoader.Coexist;

[HarmonyPatch(typeof(Board), "Update")]
internal static class CoexistPlantDriver
{
	private static float _fixedAccumulator = float.NaN;

	[HarmonyPostfix]
	private static void Postfix()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		if ((int)GameAPP.theGameStatus != 0)
		{
			return;
		}
		List<Plant> allPlants;
		try
		{
			allPlants = Lawnf.GetAllPlants();
		}
		catch (Exception)
		{
			return;
		}
		if (allPlants == null || allPlants.Count == 0)
		{
			return;
		}
		bool flag = ShouldTickFixed();
		for (int i = 0; i < allPlants.Count; i++)
		{
			Plant val = allPlants[i];
			if ((UnityEngine.Object)(object)val == null)
			{
				continue;
			}
			try
			{
				if (PlantEvent.HasEventComp((Component)(object)val))
				{
					PlantEvent.OnUpdate((Component)(object)val, TriggerType.Pre);
					PlantEvent.OnUpdate((Component)(object)val, TriggerType.Post);
					if (flag)
					{
						PlantEvent.OnFixedUpdate((Component)(object)val, val, TriggerType.Pre);
						PlantEvent.OnFixedUpdate((Component)(object)val, val, TriggerType.Post);
					}
				}
			}
			catch (Exception t)
			{
				ManualLogSource cLogger = CustomCore.CLogger;
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(24, 2, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[共存模式] 驱动植物 ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted<PlantType>(val.thePlantType);
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral(" 的每帧回调时抛出异常：");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(t);
				}
				cLogger.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private static bool ShouldTickFixed()
	{
		float fixedDeltaTime = Time.fixedDeltaTime;
		if (fixedDeltaTime <= 0f)
		{
			return false;
		}
		if (float.IsNaN(_fixedAccumulator))
		{
			_fixedAccumulator = 0f;
			return false;
		}
		_fixedAccumulator += Time.deltaTime;
		if (_fixedAccumulator < fixedDeltaTime)
		{
			return false;
		}
		_fixedAccumulator = 0f;
		return true;
	}
}
