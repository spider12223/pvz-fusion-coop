using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace DiamondWallNut.BepInEx;

internal static class DiamondWallNutPatches
{
	[HarmonyPatch(typeof(GameAPP), "Awake")]
	internal static class GameApp_Awake_TypeMarks
	{
		[HarmonyPostfix]
		private static void Postfix()
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				PlantType item = (PlantType)5152;
				if (!CustomCore.TypeMgrExtra.IsNut.Contains(item))
				{
					CustomCore.TypeMgrExtra.IsNut.Add(item);
				}
			}
			catch (Exception ex)
			{
				ManualLogSource pluginLogger = Core.PluginLogger;
				if (pluginLogger != null)
				{
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(22, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[DiamondWallNut] 类型标记：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
		}
	}

	[HarmonyPatch(typeof(Producer), "ProduceSun")]
	internal static class Producer_ProduceSun_Block
	{
		[HarmonyPrefix]
		private static bool Prefix(Producer __instance)
		{
			return !IsDiamondWallNut((Plant)(object)__instance);
		}
	}

	[HarmonyPatch(typeof(Producer), "ProduceSunWithNoSound")]
	internal static class Producer_ProduceSunWithNoSound_Block
	{
		[HarmonyPrefix]
		private static bool Prefix(Producer __instance)
		{
			return !IsDiamondWallNut((Plant)(object)__instance);
		}
	}

	[HarmonyPatch(typeof(TypeMgr), "UncrashablePlant")]
	internal static class TypeMgr_UncrashablePlant_Prefix
	{
		[HarmonyPrefix]
		private static bool Prefix(Plant plant, ref bool __result)
		{
			try
			{
				if (IsDiamondWallNut(plant))
				{
					__result = true;
					return false;
				}
			}
			catch (Exception ex)
			{
				ManualLogSource pluginLogger = Core.PluginLogger;
				if (pluginLogger != null)
				{
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(34, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[DiamondWallNut] UncrashablePlant：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(Plant), "TakeDamage")]
	internal static class Plant_TakeDamage_AccumulateAndCap
	{
		[HarmonyPrefix]
		private static void Prefix(Plant __instance, ref int damage, DamageType damageType, ref int __state)
		{
			__state = -1;
			try
			{
				if (IsDiamondWallNut(__instance) && !__instance.isCrashed)
				{
					if (damage > 10)
					{
						damage = 10;
					}
					__state = __instance.thePlantHealth;
				}
			}
			catch
			{
				__state = -1;
			}
		}

		[HarmonyPostfix]
		private static void Postfix(Plant __instance, int __state)
		{
			try
			{
				if (__state < 0 || !IsDiamondWallNut(__instance) || __instance.isCrashed)
				{
					return;
				}
				int num = __state - __instance.thePlantHealth;
				if (num > 0)
				{
					IntPtr pointer = ((Il2CppObjectBase)(object)__instance).Pointer;
					AccDamageByPlant.TryGetValue(pointer, out var value);
					value += num;
					while (value >= 500)
					{
						value -= 500;
						TryDropDiamond(__instance);
					}
					AccDamageByPlant[pointer] = value;
				}
			}
			catch (Exception ex)
			{
				ManualLogSource pluginLogger = Core.PluginLogger;
				if (pluginLogger != null)
				{
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(22, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[DiamondWallNut] 累计受伤：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
		}
	}

	[HarmonyPatch(typeof(Plant), "Die")]
	internal static class Plant_Die_CleanupAccumulator
	{
		[HarmonyPrefix]
		private static void Prefix(Plant __instance)
		{
			if (!IsDiamondWallNut(__instance))
			{
				return;
			}
			try
			{
				AccDamageByPlant.Remove(((Il2CppObjectBase)(object)__instance).Pointer);
			}
			catch
			{
			}
		}
	}

	private static readonly Dictionary<IntPtr, int> AccDamageByPlant = new Dictionary<IntPtr, int>();

	internal static bool IsDiamondWallNut(Plant p)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)p != null)
		{
			return (int)p.thePlantType == 5152;
		}
		return false;
	}

	private static void TryDropDiamond(Plant plant)
	{
		if ((UnityEngine.Object)(object)((Entity)plant).board == null || (UnityEngine.Object)(object)CreateItem.Instance == null)
		{
			return;
		}
		int thePlantColumn = plant.thePlantColumn;
		int thePlantRow = plant.thePlantRow;
		Vector3 vector = ((((Entity)plant).axis != null) ? ((Entity)plant).axis.position : ((Component)(object)plant).transform.position);
		vector.z = 0f;
		try
		{
			CreateItem.Instance.SetCoin(thePlantColumn, thePlantRow, 36, 0, vector, false);
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(22, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[DiamondWallNut] 掉落钻石：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}
}
