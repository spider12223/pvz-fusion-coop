using Il2Cpp;
using MelonLoader;
using System;
using System.Reflection;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace UltimateWaterBallista;

[HarmonyPatch]
public static class Patches
{
	[HarmonyPatch(typeof(UltimateSpruce), "Shoot1")]
	public static class UltimateSpruce_Shoot1_WaterBallista_Patch
	{
		[HarmonyPostfix]
		public static void Postfix(UltimateSpruce __instance)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Invalid comparison between Unknown and I4
			if ((UnityEngine.Object)(object)__instance == null || (int)((Plant)__instance).thePlantType != 5201 || ((Plant)__instance).isCrashed || ((Plant)__instance).thePlantHealth <= 0)
			{
				return;
			}
			try
			{
				UltimateWaterBallistaComponent ultimateWaterBallistaComponent = ((Component)(object)__instance).gameObject.GetComponent<UltimateWaterBallistaComponent>();
				if (ultimateWaterBallistaComponent == null)
				{
					ultimateWaterBallistaComponent = ((Component)(object)__instance).gameObject.AddComponent<UltimateWaterBallistaComponent>();
				}
				ultimateWaterBallistaComponent.AnimShoot_UltimateWaterBallista();
			}
			catch (Exception ex)
			{
				ManualLogSource logger = Core.Logger;
				if (logger != null)
				{
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(24, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[终极云杉弩炮] Shoot1 后置补丁异常: ");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					logger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
		}
	}

	[HarmonyPatch(typeof(BoardAction), "CreateFreeze")]
	public static class Board_CreateFreeze_WaterBallista_Patch
	{
		[HarmonyPostfix]
		public static void Postfix()
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Invalid comparison between Unknown and I4
			try
			{
				List<Plant> allPlants = Lawnf.GetAllPlants();
				if (allPlants == null)
				{
					return;
				}
				foreach (Plant item in allPlants)
				{
					if (!((UnityEngine.Object)(object)item == null) && !item.isCrashed && (int)item.thePlantType == 5201)
					{
						UltimateWaterBallistaComponent component = ((Component)(object)item).gameObject.GetComponent<UltimateWaterBallistaComponent>();
						if (component != null)
						{
							component.AddEnergy(15);
						}
					}
				}
			}
			catch (Exception ex)
			{
				ManualLogSource logger = Core.Logger;
				if (logger != null)
				{
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(30, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[终极云杉弩炮] CreateFreeze 能量补丁异常: ");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					logger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
		}
	}

	[HarmonyPatch]
	public static class Bullet_snowBall_HitPlant_WaterBallista_Patch
	{
		private static MethodBase TargetMethod()
		{
			try
			{
				Type type = System.Reflection.Assembly.Load("Assembly-CSharp").GetType("Bullet_snowBall");
				if (type == null)
				{
					return null;
				}
				return type.GetMethod("HitPlant", BindingFlags.Instance | BindingFlags.Public);
			}
			catch (Exception ex)
			{
				ManualLogSource logger = Core.Logger;
				if (logger != null)
				{
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(41, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[终极云杉弩炮] 查找 Bullet_snowBall.HitPlant 失败: ");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					logger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
				return null;
			}
		}

		[HarmonyPostfix]
		public static void Postfix(object __instance, Plant p)
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Invalid comparison between Unknown and I4
			try
			{
				if (!((UnityEngine.Object)(object)p == null) && !p.isCrashed && (int)p.thePlantType == 5201)
				{
					UltimateWaterBallistaComponent component = ((Component)(object)p).gameObject.GetComponent<UltimateWaterBallistaComponent>();
					if (component != null)
					{
						component.AddEnergy(1);
					}
				}
			}
			catch (Exception ex)
			{
				ManualLogSource logger = Core.Logger;
				if (logger != null)
				{
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(19, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[终极云杉弩炮] 雪球能量补丁异常: ");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					logger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
		}
	}

	[HarmonyPatch(typeof(Bullet_shulkLeaf_ultimate), "HitZombie")]
	public static class Bullet_shulkLeaf_ultimate_WaterBallista_Patch
	{
		[HarmonyPostfix]
		public static void Postfix(Bullet_shulkLeaf_ultimate __instance, Zombie zombie)
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Invalid comparison between Unknown and I4
			try
			{
				if ((UnityEngine.Object)(object)__instance == null || (UnityEngine.Object)(object)zombie == null || zombie.isMindControlled || (UnityEngine.Object)(object)((Bullet)__instance).from == null || (int)((Bullet)__instance).from.thePlantType != 5201)
				{
					return;
				}
				Plant val = ((Bullet)__instance).from;
				UltimateSpruce val2 = (UltimateSpruce)(object)((val is UltimateSpruce) ? val : null);
				if ((UnityEngine.Object)(object)val2 != null)
				{
					UltimateWaterBallistaComponent component = ((Component)(object)val2).gameObject.GetComponent<UltimateWaterBallistaComponent>();
					if (component != null)
					{
						component.AddEnergy(2);
					}
				}
			}
			catch (Exception ex)
			{
				ManualLogSource logger = Core.Logger;
				if (logger != null)
				{
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(28, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[终极云杉弩炮] 追踪子弹能量 Postfix 异常: ");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					logger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
		}
	}

	[HarmonyPatch(typeof(UltimateSpruce), "AttributeEvent")]
	[HarmonyPrefix]
	public static bool UltimateSpruce_AttributeEvent_Prefix(UltimateSpruce __instance)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)__instance == null || (int)((Plant)__instance).thePlantType != 5201)
		{
			return true;
		}
		try
		{
			UltimateWaterBallistaComponent ultimateWaterBallistaComponent = ((Component)(object)__instance).gameObject.GetComponent<UltimateWaterBallistaComponent>();
			if (ultimateWaterBallistaComponent == null)
			{
				ultimateWaterBallistaComponent = ((Component)(object)__instance).gameObject.AddComponent<UltimateWaterBallistaComponent>();
			}
			ultimateWaterBallistaComponent.HandleAttributeEvent();
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Core.Logger;
			if (logger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(30, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[终极云杉弩炮] AttributeEvent 处理异常: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				logger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
		return false;
	}
}
