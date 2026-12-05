using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace UltimateIceTallNut.BepInEx;

internal static class UltimateIceTallNutPatches
{
	[HarmonyPatch(typeof(GameAPP), "Awake")]
	internal static class GameApp_Awake_TypeMarks
	{
		[HarmonyPostfix]
		private static void Postfix()
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				PlantType item = (PlantType)5150;
				if (!CustomCore.TypeMgrExtra.IsNut.Contains(item))
				{
					CustomCore.TypeMgrExtra.IsNut.Add(item);
				}
				if (!CustomCore.TypeMgrExtra.IsTallNut.Contains(item))
				{
					CustomCore.TypeMgrExtra.IsTallNut.Add(item);
				}
				if (!CustomCore.TypeMgrExtra.IsIcePlant.Contains(item))
				{
					CustomCore.TypeMgrExtra.IsIcePlant.Add(item);
				}
			}
			catch (Exception ex)
			{
				ManualLogSource pluginLogger = Core.PluginLogger;
				if (pluginLogger != null)
				{
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(26, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[UltimateIceTallNut] 类型标记：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
		}
	}

	[HarmonyPatch(typeof(SuperSnowGatling), "SuperShoot", new Type[]
	{
		typeof(float),
		typeof(float),
		typeof(float),
		typeof(float),
		typeof(BulletMoveWay),
		typeof(int)
	})]
	internal static class SuperSnowGatling_SuperShoot_BlockVanillaForOur
	{
		[HarmonyPrefix]
		private static bool Prefix(SuperSnowGatling __instance)
		{
			return !IsUltimateIceTallNut(__instance);
		}
	}

	[HarmonyPatch(typeof(Shooter), "AnimShoot")]
	internal static class Shooter_AnimShoot_UltimateIceTallNut
	{
		[HarmonyPrefix]
		private static bool Prefix(Shooter __instance, ref Bullet __result)
		{
			SuperSnowGatling val = (SuperSnowGatling)(object)((__instance is SuperSnowGatling) ? __instance : null);
			if ((UnityEngine.Object)(object)val == null || !IsUltimateIceTallNut(val))
			{
				return true;
			}
			try
			{
				UltimateIceTallNutBehaviour component = ((Component)(object)val).gameObject.GetComponent<UltimateIceTallNutBehaviour>();
				if (component != null)
				{
					component.OnAnimShootFromAnimation();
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
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[UltimateIceTallNut] AnimShoot：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
			__result = null;
			return false;
		}
	}

	[HarmonyPatch(typeof(Shooter), "AnimShoot2")]
	internal static class Shooter_AnimShoot2_UltimateIceTallNutBlock
	{
		[HarmonyPrefix]
		private static bool Prefix(Shooter __instance)
		{
			SuperSnowGatling val = (SuperSnowGatling)(object)((__instance is SuperSnowGatling) ? __instance : null);
			if (!((UnityEngine.Object)(object)val == null))
			{
				return !IsUltimateIceTallNut(val);
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(TypeMgr), "UncrashablePlant")]
	internal static class TypeMgr_UncrashablePlant_Prefix
	{
		[HarmonyPrefix]
		private static bool Prefix(Plant plant, ref bool __result)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Invalid comparison between Unknown and I4
			try
			{
				if ((UnityEngine.Object)(object)plant != null && (int)plant.thePlantType == 5150)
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
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(38, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[UltimateIceTallNut] UncrashablePlant：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(SuperSnowGatling), "PlantShootUpdate")]
	internal static class SuperSnowGatling_PlantShootUpdate_Block
	{
		[HarmonyPrefix]
		private static bool Prefix(SuperSnowGatling __instance)
		{
			return !IsUltimateIceTallNut(__instance);
		}
	}

	[HarmonyPatch(typeof(SuperSnowGatling), "Shoot1")]
	internal static class SuperSnowGatling_Shoot1_Block
	{
		[HarmonyPrefix]
		private static bool Prefix(SuperSnowGatling __instance, ref Bullet __result)
		{
			if (!IsUltimateIceTallNut(__instance))
			{
				return true;
			}
			__result = null;
			return false;
		}
	}

	[HarmonyPatch(typeof(SuperSnowGatling), "GetBulletType")]
	internal static class SuperSnowGatling_GetBulletType_ForceSnowPea
	{
		[HarmonyPrefix]
		private static bool Prefix(SuperSnowGatling __instance, ref BulletType __result)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected I4, but got Unknown
			if (!IsUltimateIceTallNut(__instance))
			{
				return true;
			}
			__result = (BulletType)(int)GetVolleyBulletType(__instance);
			return false;
		}
	}

	[HarmonyPatch(typeof(SuperSnowGatling), "TakeDamage")]
	internal static class SuperSnowGatling_TakeDamage_Clamp
	{
		[HarmonyPrefix]
		private static void Prefix(SuperSnowGatling __instance, ref int damage, DamageType damageType)
		{
			if (IsUltimateIceTallNut(__instance) && damage > 200)
			{
				damage = 200;
			}
		}
	}

	[HarmonyPatch(typeof(BoardAction), "CreateFreeze")]
	internal static class BoardAction_CreateFreeze_HealUltimateIce
	{
		[HarmonyPostfix]
		private static void Postfix()
		{
			try
			{
				Core.HealAllUltimateIceOnGlobalFreeze();
			}
			catch (Exception ex)
			{
				ManualLogSource pluginLogger = Core.PluginLogger;
				if (pluginLogger != null)
				{
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(42, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[UltimateIceTallNut] CreateFreeze Postfix：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
		}
	}

	internal static bool IsUltimateIceTallNut(SuperSnowGatling p)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)p != null)
		{
			return (int)((Plant)p).thePlantType == 5150;
		}
		return false;
	}

	internal static bool HasIceBeanIn3x3(SuperSnowGatling p)
	{
		if ((UnityEngine.Object)(object)p == null || (UnityEngine.Object)(object)((Entity)p).board == null || ((Plant)p).isCrashed || ((Plant)p).thePlantHealth <= 0)
		{
			return false;
		}
		try
		{
			if (ScanRangeForIceBean(p, ((Plant)p).thePlantColumn, ((Plant)p).thePlantRow))
			{
				return true;
			}
			if (IsTallNutAnchor(p) && ((Plant)p).thePlantRow > 0 && ScanRangeForIceBean(p, ((Plant)p).thePlantColumn, ((Plant)p).thePlantRow - 1))
			{
				return true;
			}
			return ScanAllPlantsForNearbyIceBean(p);
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(32, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[UltimateIceTallNut] 3×3 极冰寒豆检测：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
			return false;
		}
	}

	internal static BulletType GetVolleyBulletType(SuperSnowGatling p)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (!HasIceBeanIn3x3(p))
		{
			return (BulletType)15;
		}
		return Core.ExtremeIceBulletType;
	}

	private static bool IsTallNutAnchor(SuperSnowGatling p)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (TypeMgr.IsTallNut(((Plant)p).thePlantType))
			{
				return true;
			}
		}
		catch
		{
		}
		return CustomCore.TypeMgrExtra.IsTallNut.Contains(((Plant)p).thePlantType);
	}

	private static bool ScanRangeForIceBean(SuperSnowGatling self, int centerCol, int centerRow)
	{
		List<Plant> rangePlants = Lawnf.GetRangePlants(centerCol, centerRow, 1);
		if (rangePlants == null)
		{
			return false;
		}
		for (int i = 0; i < rangePlants.Count; i++)
		{
			Plant val = rangePlants[i];
			if (!((UnityEngine.Object)(object)val == null) && (UnityEngine.Object)(object)val != (UnityEngine.Object)(object)self && IsAliveIceBean(val))
			{
				return true;
			}
		}
		return false;
	}

	private static bool ScanAllPlantsForNearbyIceBean(SuperSnowGatling self)
	{
		List<Plant> allPlants = Lawnf.GetAllPlants();
		if (allPlants == null)
		{
			return false;
		}
		int thePlantColumn = ((Plant)self).thePlantColumn;
		int thePlantRow = ((Plant)self).thePlantRow;
		bool flag = IsTallNutAnchor(self) && thePlantRow > 0;
		for (int i = 0; i < allPlants.Count; i++)
		{
			Plant val = allPlants[i];
			if (IsAliveIceBean(val) && Mathf.Abs(val.thePlantColumn - thePlantColumn) <= 1)
			{
				if (Mathf.Abs(val.thePlantRow - thePlantRow) <= 1)
				{
					return true;
				}
				if (flag && Mathf.Abs(val.thePlantRow - (thePlantRow - 1)) <= 1)
				{
					return true;
				}
			}
		}
		return false;
	}

	private static bool IsAliveIceBean(Plant plant)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between Unknown and I4
		if (!((UnityEngine.Object)(object)plant == null) && !plant.isCrashed && !plant.dying && plant.thePlantHealth > 0)
		{
			if ((int)plant.thePlantType != 241)
			{
				return (int)plant.thePlantType == 241;
			}
			return true;
		}
		return false;
	}
}
