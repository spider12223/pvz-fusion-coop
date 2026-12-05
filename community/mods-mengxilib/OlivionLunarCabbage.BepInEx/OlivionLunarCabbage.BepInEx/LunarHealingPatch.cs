using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Linq;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace OlivionLunarCabbage.BepInEx;

[HarmonyPatch(typeof(Lunar), "Update")]
public static class LunarHealingPatch
{
	private static float lastHealTime;

	private const float HealInterval = 1f;

	private static int cachedPlantCount;

	private static float lastPlantCountCheckTime;

	private const float PlantCountCheckInterval = 0.5f;

	[HarmonyPostfix]
	public static void Postfix(Lunar __instance)
	{
		if (!((UnityEngine.Object)(object)__instance == null) && !((UnityEngine.Object)(object)Board.Instance == null) && Time.time - lastHealTime >= 1f)
		{
			HealPlants(__instance);
			lastHealTime = Time.time;
		}
	}

	private static void HealPlants(Lunar moon)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Invalid comparison between Unknown and I4
		try
		{
			int num = 0;
			if (Time.time - lastPlantCountCheckTime >= 0.5f)
			{
				num = 0;
				if ((UnityEngine.Object)(object)Board.Instance != null)
				{
					foreach (Plant componentsInChild in ((Component)(object)Board.Instance).GetComponentsInChildren<Plant>())
					{
						if ((UnityEngine.Object)(object)componentsInChild != null && (int)componentsInChild.thePlantType == OblivionLunarCabbageComponent.PlantID)
						{
							num++;
						}
					}
				}
				cachedPlantCount = num;
				lastPlantCountCheckTime = Time.time;
			}
			else
			{
				num = cachedPlantCount;
			}
			if (num == 0)
			{
				return;
			}
			int num2 = 50 * num;
			int num3 = 1;
			List<(Plant, float)> list = new List<(Plant, float)>();
			if ((UnityEngine.Object)(object)Board.Instance != null)
			{
				foreach (Plant componentsInChild2 in ((Component)(object)Board.Instance).GetComponentsInChildren<Plant>())
				{
					if ((UnityEngine.Object)(object)componentsInChild2 != null && ((Component)(object)componentsInChild2).gameObject != null && ((Component)(object)componentsInChild2).gameObject.activeInHierarchy)
					{
						float num4 = componentsInChild2.thePlantHealth;
						float num5 = componentsInChild2.thePlantMaxHealth;
						if (num5 <= 0f)
						{
							num5 = num4;
						}
						float num6 = num4 / num5;
						if (num6 < 1f)
						{
							list.Add((componentsInChild2, num6));
						}
					}
				}
			}
			if (list.Count == 0)
			{
				return;
			}
			(Plant, float) tuple = list.OrderBy(((Plant, float) x) => x.Item2).First();
			foreach (var item2 in list)
			{
				Plant item = item2.Item1;
				int num7 = num2 * num3;
				if ((UnityEngine.Object)(object)item == (UnityEngine.Object)(object)tuple.Item1)
				{
					num7 *= 3;
				}
				item.Recover((float)num7, (DamageType)0, true, false);
			}
			Core instance = Core.Instance;
			if (instance != null)
			{
				ManualLogSource log = instance.Log;
				bool isEnabled = true;
				BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(38, 2, ref isEnabled);
				if (isEnabled)
				{
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral("OblivionLunarCabbage: 为 ");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(list.Count);
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral(" 个植物回血，月亮神数量: ");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(num);
				}
				log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			}
		}
		catch (Exception ex)
		{
			Core instance2 = Core.Instance;
			if (instance2 != null)
			{
				ManualLogSource log2 = instance2.Log;
				bool isEnabled2 = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(28, 1, ref isEnabled2);
				if (isEnabled2)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("OblivionLunarCabbage: 回血失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log2.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}
}
