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
public static class WaterGrassValuePatches
{
	private static Dictionary<Zombie, float> zombieWaterGrassTimers = new Dictionary<Zombie, float>();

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
				if (!zombieWaterGrassTimers.ContainsKey(__instance))
				{
					zombieWaterGrassTimers[__instance] = 0f;
				}
				zombieWaterGrassTimers[__instance] += Time.deltaTime;
				if (zombieWaterGrassTimers[__instance] >= 2f)
				{
					zombieWaterGrassTimers[__instance] = 0f;
					ApplyWaterGrassValueToZombie(__instance);
				}
			}
			else if (zombieWaterGrassTimers.ContainsKey(__instance))
			{
				zombieWaterGrassTimers.Remove(__instance);
			}
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Core.Instance.Logger;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(67, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Shrine植物BepInEx版本: WaterGrassValuePatches ZombieUpdatePrefix 执行失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			logger.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}

	private static void ApplyWaterGrassValueToZombie(Zombie zombie)
	{
		try
		{
			FieldInfo field = ((object)zombie).GetType().GetField("waterLevel", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (field != null)
			{
				int num = (int)field.GetValue(zombie) + 1;
				field.SetValue(zombie, num);
			}
			FieldInfo field2 = ((object)zombie).GetType().GetField("statusLevel", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (field2 != null)
			{
				int num2 = (int)field2.GetValue(zombie) + 1;
				field2.SetValue(zombie, num2);
			}
			MethodInfo method = ((object)zombie).GetType().GetMethod("AddWaterGrassValue", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (method != null)
			{
				method.Invoke(zombie, new object[1] { 1 });
			}
			MethodInfo method2 = ((object)zombie).GetType().GetMethod("SetWaterGrassValue", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (method2 != null)
			{
				method2.Invoke(zombie, new object[1] { 1 });
			}
			MethodInfo method3 = ((object)zombie).GetType().GetMethod("AddGrassValue", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (method3 != null)
			{
				method3.Invoke(zombie, new object[1] { 1 });
			}
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Core.Instance.Logger;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(54, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Shrine植物BepInEx版本: ApplyWaterGrassValueToZombie 执行失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			logger.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}
}
