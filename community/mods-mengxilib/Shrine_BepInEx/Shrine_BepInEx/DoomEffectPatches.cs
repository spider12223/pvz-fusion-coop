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
public static class DoomEffectPatches
{
	private static Dictionary<Zombie, float> zombieDoomTimers = new Dictionary<Zombie, float>();

	[HarmonyPrefix]
	[HarmonyPatch(typeof(Zombie), "Update")]
	public static void ZombieUpdatePrefix(Zombie __instance)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Invalid comparison between Unknown and I4
		try
		{
			bool flag = false;
			foreach (Plant allPlant in Lawnf.GetAllPlants())
			{
				if ((UnityEngine.Object)(object)allPlant != null && (int)allPlant.thePlantType == 820)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				if (!zombieDoomTimers.ContainsKey(__instance))
				{
					zombieDoomTimers[__instance] = 0f;
				}
				zombieDoomTimers[__instance] += Time.deltaTime;
				if (zombieDoomTimers[__instance] >= 1f)
				{
					zombieDoomTimers[__instance] = 0f;
					ApplyDoomDamageToZombie(__instance);
				}
			}
			else if (zombieDoomTimers.ContainsKey(__instance))
			{
				zombieDoomTimers.Remove(__instance);
			}
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Core.Instance.Logger;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(62, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Shrine植物BepInEx版本: DoomEffectPatches ZombieUpdatePrefix 执行失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			logger.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}

	private static void ApplyDoomDamageToZombie(Zombie zombie)
	{
	}
}
