using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace SichuanCabbagePult.BepInEx;

internal static class SichuanCabbagePultPatches
{
	[HarmonyPatch(typeof(Bullet), "InitData")]
	[HarmonyPriority(0)]
	internal static class Bullet_InitData_SichuanSpriteScale_Patch
	{
		[HarmonyPostfix]
		private static void Postfix(Bullet __instance)
		{
			if (IsSichuanBullet(__instance))
			{
				SichuanCabbagePultVisual.ApplyBulletSpriteScale(__instance);
			}
		}
	}

	[HarmonyPatch(typeof(Thrower), "Shoot1")]
	internal static class Thrower_Shoot1_SichuanCabbagePult_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(Thrower __instance, ref Bullet __result)
		{
			try
			{
				SichuanCabbagePultBehaviour sichuanCabbagePultBehaviour = (((UnityEngine.Object)(object)__instance != null) ? ((Component)(object)__instance).gameObject.GetComponent<SichuanCabbagePultBehaviour>() : null);
				if (sichuanCabbagePultBehaviour == null)
				{
					return true;
				}
				__result = sichuanCabbagePultBehaviour.Shoot();
				return false;
			}
			catch (System.Exception ex)
			{
				ManualLogSource pluginLogger = Core.PluginLogger;
				if (pluginLogger != null)
				{
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(31, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[SichuanCabbagePult] Shoot1：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
				return true;
			}
		}
	}

	[HarmonyPatch(typeof(Board), "Update")]
	internal static class Board_Update_SichuanFireZone_Patch
	{
		[HarmonyPostfix]
		private static void Postfix()
		{
			SichuanFireZoneManager.Tick();
		}
	}

	[HarmonyPatch(typeof(Bullet_cabbage_fire), "HitZombie", new System.Type[] { typeof(Zombie) })]
	internal static class Bullet_cabbage_fire_HitZombie_Patch
	{
		[HarmonyPostfix]
		private static void Postfix(Bullet_cabbage_fire __instance, Zombie zombie)
		{
			try
			{
				if (IsSichuanBullet((Bullet)(object)__instance) && !((UnityEngine.Object)(object)zombie == null))
				{
					SpawnFireAtZombie(zombie);
					TryJalapenoRow(zombie.theZombieRow);
				}
			}
			catch (System.Exception ex)
			{
				ManualLogSource pluginLogger = Core.PluginLogger;
				if (pluginLogger != null)
				{
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(31, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[SichuanCabbagePult] HitZombie：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
		}
	}

	private static bool IsSichuanBullet(Bullet bullet)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)bullet == null)
		{
			return false;
		}
		try
		{
			return bullet.theBulletType == Core.BulletTypeId;
		}
		catch
		{
			return false;
		}
	}

	private static void SpawnFireAtZombie(Zombie zombie)
	{
		if (Core.FirePrefabTemplate == null || ((Entity)zombie).axis == null)
		{
			return;
		}
		int theZombieRow = zombie.theZombieRow;
		int column;
		try
		{
			column = Lawnf.GetColumnFromX(((Entity)zombie).axis.position.x);
		}
		catch
		{
			column = 0;
		}
		Vector3 position = ((Entity)zombie).axis.position;
		position.y += 0.45f;
		position.z = 0f;
		try
		{
			SichuanFireZoneManager.AddZone(column, theZombieRow, position);
		}
		catch (System.Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(26, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[SichuanCabbagePult] 生成火焰：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	private static void TryJalapenoRow(int row)
	{
		if (UnityEngine.Random.Range(1, 101) > 20 || (UnityEngine.Object)(object)Board.Instance == null || Board.Instance.boardAction == null)
		{
			return;
		}
		try
		{
			Board.Instance.boardAction.CreateFireLine(row, 1800, false, false, true, (Il2CppSystem.Action<Zombie>)null, (PlantType)(-1));
		}
		catch (System.Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(36, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[SichuanCabbagePult] CreateFireLine：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
			ApplyJalapenoRowFallback(row);
			return;
		}
		try
		{
			GameAPP.PlaySound(95, 0.8f, 1f);
		}
		catch
		{
		}
	}

	private static void ApplyJalapenoRowFallback(int row)
	{
		try
		{
			List<Zombie> allZombies = Lawnf.GetAllZombies(false);
			if (allZombies == null)
			{
				return;
			}
			foreach (Zombie item in allZombies)
			{
				if (!((UnityEngine.Object)(object)item == null) && item.theZombieRow == row)
				{
					item.SetJalaed();
					item.BodyTakeDamage(1800);
				}
			}
		}
		catch
		{
		}
	}
}
