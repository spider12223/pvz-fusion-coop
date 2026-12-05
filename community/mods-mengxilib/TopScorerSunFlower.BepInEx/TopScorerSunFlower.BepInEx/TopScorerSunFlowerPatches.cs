using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace TopScorerSunFlower.BepInEx;

[HarmonyPatch]
internal static class TopScorerSunFlowerPatches
{
	[HarmonyPatch(typeof(Board), "Start")]
	internal static class BoardStartPatch
	{
		[HarmonyPostfix]
		private static void Postfix()
		{
			TopScorerBuffManager.Clear();
		}
	}

	[HarmonyPatch(typeof(Producer), "ProduceSun")]
	internal static class ProducerProduceSunBlockPatch
	{
		[HarmonyPrefix]
		private static bool Prefix(Producer __instance)
		{
			return !IsTopScorer(__instance);
		}
	}

	[HarmonyPatch(typeof(Producer), "ProduceSunWithNoSound")]
	internal static class ProducerProduceSunNoSoundBlockPatch
	{
		[HarmonyPrefix]
		private static bool Prefix(Producer __instance)
		{
			return !IsTopScorer(__instance);
		}
	}

	[HarmonyPatch(typeof(Plant), "Start")]
	internal static class PlantStartPatch
	{
		[HarmonyPostfix]
		private static void Postfix(Plant __instance)
		{
			try
			{
				if ((UnityEngine.Object)(object)__instance == null)
				{
					return;
				}
				if (IsTopScorer(__instance))
				{
					if (((Component)(object)__instance).gameObject.GetComponent<TopScorerSunFlowerComponent>() == null)
					{
						((Component)(object)__instance).gameObject.AddComponent<TopScorerSunFlowerComponent>();
					}
					TopScorerBuffManager.OnTopScorerAdded();
				}
				else
				{
					TopScorerBuffManager.TryTrackProducer(__instance);
				}
			}
			catch (Exception ex)
			{
				ManualLogSource pluginLogger = Core.PluginLogger;
				if (pluginLogger != null)
				{
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(33, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[TopScorerSunFlower] Plant.Start：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
		}
	}

	[HarmonyPatch(typeof(Plant), "Die")]
	internal static class PlantDiePatch
	{
		[HarmonyPrefix]
		private static void Prefix(Plant __instance, Plant.DieReason reason)
		{
			try
			{
				if (!((UnityEngine.Object)(object)__instance == null))
				{
					TopScorerBuffManager.UntrackProducer(__instance);
				}
			}
			catch (Exception ex)
			{
				ManualLogSource pluginLogger = Core.PluginLogger;
				if (pluginLogger != null)
				{
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(31, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[TopScorerSunFlower] Plant.Die：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
		}

		[HarmonyPostfix]
		private static void Postfix(Plant __instance, Plant.DieReason reason)
		{
			try
			{
				if (!((UnityEngine.Object)(object)__instance == null) && IsTopScorer(__instance))
				{
					TopScorerBuffManager.OnTopScorerRemoved();
				}
			}
			catch
			{
			}
		}
	}

	[HarmonyPatch(typeof(Zombie), "TakeDamage")]
	internal static class ZombieTakeDamageCritPatch
	{
		[HarmonyPrefix]
		private static void Prefix(Zombie __instance, ref int theDamage, IDamageMaker damageFrom, DamageType theDamageType, PlantType reportType, bool fix)
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Invalid comparison between Unknown and I4
			try
			{
				if (!((UnityEngine.Object)(object)__instance == null) && theDamage > 0 && (int)reportType != -1 && !__instance.isMindControlled)
				{
					TopScorerBuffManager.TryApplyCrit(ref theDamage);
				}
			}
			catch (Exception ex)
			{
				ManualLogSource pluginLogger = Core.PluginLogger;
				if (pluginLogger != null)
				{
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(24, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[TopScorerSunFlower] 暴击：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
		}
	}

	private static bool IsTopScorer(Plant plant)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)plant != null)
		{
			return (int)plant.thePlantType == 5180;
		}
		return false;
	}

	private static bool IsTopScorer(Producer producer)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)producer != null)
		{
			return (int)((Plant)producer).thePlantType == 5180;
		}
		return false;
	}
}
