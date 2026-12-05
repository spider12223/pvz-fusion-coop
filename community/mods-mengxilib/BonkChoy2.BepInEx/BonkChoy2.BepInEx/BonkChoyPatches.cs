using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace BonkChoy2.BepInEx;

[HarmonyPatch]
internal static class BonkChoyPatches
{
	[HarmonyPatch(typeof(Plant), "Start")]
	internal static class PlantStartPatch
	{
		[HarmonyPostfix]
		private static void Postfix(Plant __instance)
		{
			try
			{
				if (IsBonkChoy(__instance))
				{
					BonkChoyPlantSetup.EnsureTargetable(__instance);
					if (((Component)(object)__instance).gameObject.GetComponent<BonkChoyComponent>() == null)
					{
						((Component)(object)__instance).gameObject.AddComponent<BonkChoyComponent>();
					}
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
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[BonkChoy2] Plant.Start：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
		}
	}

	[HarmonyPatch(typeof(CreatePlant), "SetLayer")]
	internal static class CreatePlantSetLayerPatch
	{
		[HarmonyPostfix]
		private static void Postfix(Plant plant)
		{
			try
			{
				if (IsBonkChoy(plant))
				{
					BonkChoyPlantSetup.EnsureTargetable(plant);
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
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[BonkChoy2] SetLayer：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
		}
	}

	[HarmonyPatch(typeof(Plant), "PlantShootUpdate")]
	internal static class PlantShootUpdatePatch
	{
		[HarmonyPrefix]
		private static bool Prefix(Plant __instance)
		{
			return !IsBonkChoy(__instance);
		}
	}

	[HarmonyPatch(typeof(Money), "ReinforcePlant", new Type[] { typeof(Plant) })]
	internal static class MoneyReinforcePlantPatch
	{
		[HarmonyPrefix]
		private static bool Prefix(Plant plant)
		{
			if (!IsBonkChoy(plant))
			{
				return true;
			}
			try
			{
				Board instance = Board.Instance;
				if ((UnityEngine.Object)(object)instance == null)
				{
					return false;
				}
				if (instance.theMoney < 1000)
				{
					return false;
				}
				BonkChoyComponent bonkChoyComponent = ((Component)(object)plant).gameObject.GetComponent<BonkChoyComponent>();
				if (bonkChoyComponent == null)
				{
					bonkChoyComponent = ((Component)(object)plant).gameObject.AddComponent<BonkChoyComponent>();
					if (bonkChoyComponent == null)
					{
						return true;
					}
				}
				if (!bonkChoyComponent.CanStartSuperSkill())
				{
					return false;
				}
				instance.theMoney -= 1000;
				HealBonkChoyToFull(plant);
				bonkChoyComponent.StartSuperSkill();
				return false;
			}
			catch (Exception ex)
			{
				ManualLogSource pluginLogger = Core.PluginLogger;
				if (pluginLogger != null)
				{
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(27, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[BonkChoy2] ReinforcePlant：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
				return true;
			}
		}

		private static void HealBonkChoyToFull(Plant plant)
		{
			if ((UnityEngine.Object)(object)plant == null)
			{
				return;
			}
			try
			{
				int num = plant.thePlantMaxHealth;
				if (num <= 0)
				{
					num = 300;
				}
				if (num > 0)
				{
					plant.thePlantHealth = num;
				}
				try
				{
					plant.UpdateText();
				}
				catch
				{
				}
			}
			catch (Exception ex)
			{
				ManualLogSource pluginLogger = Core.PluginLogger;
				if (pluginLogger != null)
				{
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(16, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[BonkChoy2] 回满血：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
		}
	}

	private static bool IsBonkChoy(Plant plant)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)plant != null)
		{
			return (int)plant.thePlantType == 5182;
		}
		return false;
	}
}
