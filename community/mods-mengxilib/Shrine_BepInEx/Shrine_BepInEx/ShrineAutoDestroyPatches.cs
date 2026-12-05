using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace Shrine_BepInEx;

[HarmonyPatch]
public static class ShrineAutoDestroyPatches
{
	private static Dictionary<Plant, float> shrineLifeTimers = new Dictionary<Plant, float>();

	private static HashSet<Plant> playedSoundPlants = new HashSet<Plant>();

	private const float SHRINE_LIFETIME = 10f;

	public static void PlantUpdatePostfix(Plant __instance)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		try
		{
			if (!((UnityEngine.Object)(object)__instance != null) || (int)__instance.thePlantType != 820)
			{
				return;
			}
			if (!shrineLifeTimers.ContainsKey(__instance))
			{
				shrineLifeTimers[__instance] = 0f;
				if (!playedSoundPlants.Contains(__instance))
				{
					try
					{
						GameAPP.PlaySound(120, 1f, 1f);
						playedSoundPlants.Add(__instance);
					}
					catch (Exception ex)
					{
						ManualLogSource logger = Core.Instance.Logger;
						bool isEnabled = true;
						BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(29, 1, ref isEnabled);
						if (isEnabled)
						{
							bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Shrine植物BepInEx版本: 播放出场音效失败: ");
							bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
						}
						logger.LogError(bepInExErrorLogInterpolatedStringHandler);
					}
				}
			}
			shrineLifeTimers[__instance] += Time.deltaTime;
			if (shrineLifeTimers[__instance] >= 10f)
			{
				__instance.Die((Plant.DieReason)0);
				shrineLifeTimers.Remove(__instance);
			}
		}
		catch (Exception ex2)
		{
			ManualLogSource logger2 = Core.Instance.Logger;
			bool isEnabled2 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler2 = new BepInExErrorLogInterpolatedStringHandler(44, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler2.AppendLiteral("Shrine植物BepInEx版本: PlantUpdatePostfix 执行失败: ");
				bepInExErrorLogInterpolatedStringHandler2.AppendFormatted(ex2.Message);
			}
			logger2.LogError(bepInExErrorLogInterpolatedStringHandler2);
		}
	}

	[HarmonyPostfix]
	[HarmonyPatch(typeof(Plant), "Die")]
	public static void PlantDiePostfix(Plant __instance)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)__instance != null && (int)__instance.thePlantType == 820)
			{
				if (shrineLifeTimers.ContainsKey(__instance))
				{
					shrineLifeTimers.Remove(__instance);
				}
				if (playedSoundPlants.Contains(__instance))
				{
					playedSoundPlants.Remove(__instance);
				}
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
