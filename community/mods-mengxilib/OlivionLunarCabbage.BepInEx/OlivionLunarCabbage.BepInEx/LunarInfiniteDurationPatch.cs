using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace OlivionLunarCabbage.BepInEx;

[HarmonyPatch(typeof(Lunar), "Update")]
public static class LunarInfiniteDurationPatch
{
	private static float lastEffectTime;

	private const float EffectInterval = 1f;

	private static int cachedPlantCountForEffect;

	private static float lastPlantCountCheckTimeForEffect;

	private const float PlantCountCheckIntervalForEffect = 0.5f;

	[HarmonyPostfix]
	public static void Postfix(Lunar __instance)
	{
		if ((UnityEngine.Object)(object)__instance == null || (UnityEngine.Object)(object)Board.Instance == null)
		{
			return;
		}
		int num;
		if (Time.time - lastPlantCountCheckTimeForEffect >= 0.5f)
		{
			num = (cachedPlantCountForEffect = Lawnf.GetPlantCount((PlantType)OblivionLunarCabbageComponent.PlantID, Board.Instance));
			lastPlantCountCheckTimeForEffect = Time.time;
		}
		else
		{
			num = cachedPlantCountForEffect;
		}
		MoonLight.Sync(num * 10);
		if (num > 0)
		{
			int additionalLightLevel = num * 10;
			if (Time.time - lastEffectTime >= 1f)
			{
				ApplyFrostMoonlightEffect(Board.Instance, num, additionalLightLevel);
				lastEffectTime = Time.time;
			}
		}
	}

	private static void ApplyFrostMoonlightEffect(Board board, int plantCount, int additionalLightLevel)
	{
		try
		{
			int num = 0;
			if ((UnityEngine.Object)(object)Solar.Instance != null)
			{
				num = 0;
			}
			int num2 = num + additionalLightLevel;
			int num3 = 200 * num2 * plantCount;
			if ((UnityEngine.Object)(object)Board.Instance != null)
			{
				List<Zombie> list = new List<Zombie>();
				foreach (Zombie componentsInChild in ((Component)(object)Board.Instance).GetComponentsInChildren<Zombie>())
				{
					if ((UnityEngine.Object)(object)componentsInChild != null && ((Component)(object)componentsInChild).gameObject != null)
					{
						list.Add(componentsInChild);
					}
				}
				foreach (Zombie item in list)
				{
					if (!((UnityEngine.Object)(object)item == null) && !(((Component)(object)item).gameObject == null) && !item.isMindControlled)
					{
						item.AddfreezeLevel(40, 0);
						item.SetCold(2f, 0, false);
						item.BodyTakeDamage(num3);
					}
				}
			}
			int num4 = 100 * plantCount * (num2 + 1);
			if (!((UnityEngine.Object)(object)Board.Instance != null))
			{
				return;
			}
			List<Plant> list2 = new List<Plant>();
			foreach (Plant componentsInChild2 in ((Component)(object)Board.Instance).GetComponentsInChildren<Plant>())
			{
				if ((UnityEngine.Object)(object)componentsInChild2 != null && ((Component)(object)componentsInChild2).gameObject != null)
				{
					list2.Add(componentsInChild2);
				}
			}
			foreach (Plant item2 in list2)
			{
				if (!((UnityEngine.Object)(object)item2 == null) && !(((Component)(object)item2).gameObject == null) && !item2.dying)
				{
					int thePlantHealth = item2.thePlantHealth;
					int thePlantMaxHealth = item2.thePlantMaxHealth;
					if (thePlantHealth < thePlantMaxHealth)
					{
						item2.Recover((float)num4, (DamageType)0, true, false);
					}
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
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("OblivionLunarCabbage: 寒光月华效果应用失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}
}
