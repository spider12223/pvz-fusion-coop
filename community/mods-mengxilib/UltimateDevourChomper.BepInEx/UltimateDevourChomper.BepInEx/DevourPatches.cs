using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace UltimateDevourChomper.BepInEx;

internal static class DevourPatches
{
	[HarmonyPatch(typeof(UltimateChomper), "BiteEvent")]
	internal static class BiteEventPatch
	{
		[HarmonyPostfix]
		private static void Postfix(UltimateChomper __instance)
		{
			try
			{
				if (IsOurs((Plant)(object)__instance))
				{
					DevourChomperComponent component = ((Component)(object)__instance).GetComponent<DevourChomperComponent>();
					if (!(component == null))
					{
						DevourCombat.ResolveBite(component);
					}
				}
			}
			catch (Exception ex)
			{
				ManualLogSource log = Core.Log;
				if (log != null)
				{
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(24, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[究极幽噬战神] BiteEvent 结算异常：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
		}
	}

	[HarmonyPatch(typeof(UltimateChomper), "LimHealth")]
	internal static class LimHealthPatch
	{
		[HarmonyPrefix]
		private static bool Prefix(UltimateChomper __instance)
		{
			try
			{
				if (IsOurs((Plant)(object)__instance))
				{
					return false;
				}
			}
			catch
			{
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(UltimateChomper), "AnimShoot")]
	internal static class AnimShootPatch
	{
		[HarmonyPrefix]
		private static bool Prefix(UltimateChomper __instance)
		{
			try
			{
				if (!IsOurs((Plant)(object)__instance))
				{
					return true;
				}
				DevourChomperComponent component = ((Component)(object)__instance).GetComponent<DevourChomperComponent>();
				if (component != null)
				{
					DevourCombat.FireLaser(component);
				}
			}
			catch (Exception ex)
			{
				ManualLogSource log = Core.Log;
				if (log != null)
				{
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(24, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[究极幽噬战神] AnimShoot 前缀异常：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
			return false;
		}
	}

	[HarmonyPatch(typeof(UltimateChomper), "SuperShoot")]
	internal static class SuperShootPatch
	{
		[HarmonyPrefix]
		private static bool Prefix(UltimateChomper __instance)
		{
			try
			{
				if (IsOurs((Plant)(object)__instance))
				{
					return false;
				}
			}
			catch
			{
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(UltimateChomper), "Bite")]
	internal static class UltimateChomperBitePatch
	{
		[HarmonyPrefix]
		private static bool Prefix(UltimateChomper __instance)
		{
			try
			{
				return !IsOurs((Plant)(object)__instance);
			}
			catch
			{
				return true;
			}
		}
	}

	[HarmonyPatch(typeof(Plant), "Die")]
	internal static class PlantDieCraterPatch
	{
		[HarmonyPostfix]
		private static void Postfix(Plant __instance)
		{
			try
			{
				if (IsOurs(__instance) && !((UnityEngine.Object)(object)((Entity)__instance).board == null))
				{
					((Component)(object)__instance).GetComponent<DevourChomperComponent>()?.SpawnCraterOnDeath();
				}
			}
			catch (Exception ex)
			{
				ManualLogSource log = Core.Log;
				if (log != null)
				{
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(18, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[究极幽噬战神] 死亡生成弹坑异常：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
		}
	}

	[HarmonyPatch(typeof(Zombie), "Die")]
	internal static class ZombieDiePatch
	{
		[HarmonyPostfix]
		private static void Postfix(Zombie __instance)
		{
			try
			{
				if (!((UnityEngine.Object)(object)__instance == null) && !((UnityEngine.Object)(object)((Entity)__instance).board == null))
				{
					DevourCrater.NotifyZombieDied(__instance);
				}
			}
			catch
			{
			}
		}
	}

	private static bool IsOurs(Plant plant)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)plant == null)
		{
			return false;
		}
		try
		{
			return (int)plant.thePlantType == 5252;
		}
		catch
		{
			return false;
		}
	}
}
