using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace UltimateDevourChomper.BepInEx;

internal static class DevourImmunityPatches
{
	[HarmonyPatch(typeof(Plant), "TakeDamage")]
	internal static class PlantTakeDamagePatch
	{
		[HarmonyPrefix]
		private static bool Prefix(Plant __instance, ref int damage, DamageType damageType)
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				if (!IsOurs(__instance))
				{
					return true;
				}
				if (IsCherryOrJackbox(damageType))
				{
					return false;
				}
				if (damage > 1600)
				{
					damage = 1600;
				}
				DevourChomperComponent component = ((Component)(object)__instance).GetComponent<DevourChomperComponent>();
				if (component != null && component.RageActive && component.ShouldBlockDamageByRageWindow())
				{
					return false;
				}
			}
			catch (Exception ex)
			{
				ManualLogSource log = Core.Log;
				if (log != null)
				{
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(25, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[究极幽噬战神] TakeDamage 前缀异常：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(BoardAction), "CreateFreeze")]
	internal static class BoardActionCreateFreezePatch
	{
		[HarmonyPrefix]
		private static bool Prefix(Vector2 pos)
		{
			try
			{
				return !DevourImmunity.IsProtectedCell(pos);
			}
			catch (Exception ex)
			{
				ManualLogSource log = Core.Log;
				if (log != null)
				{
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(27, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[究极幽噬战神] CreateFreeze 前缀异常：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(FreezedPlant), "FreezePlant", new Type[]
	{
		typeof(Plant),
		typeof(bool)
	})]
	internal static class FreezePlantPatch
	{
		[HarmonyPrefix]
		private static bool Prefix(Plant plant, ref FreezedPlant __result)
		{
			try
			{
				if (IsOurs(plant))
				{
					__result = null;
					return false;
				}
			}
			catch (Exception ex)
			{
				ManualLogSource log = Core.Log;
				if (log != null)
				{
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(26, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[究极幽噬战神] FreezePlant 前缀异常：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(FreezedPlant), "CanFreeze", new Type[] { typeof(Plant) })]
	internal static class CanFreezePatch
	{
		[HarmonyPrefix]
		private static bool Prefix(Plant plant, ref bool __result)
		{
			try
			{
				if (IsOurs(plant))
				{
					__result = false;
					return false;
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
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[究极幽噬战神] CanFreeze 前缀异常：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(FreezedPlant), "CanFreezeFire", new Type[] { typeof(Plant) })]
	internal static class CanFreezeFirePatch
	{
		[HarmonyPrefix]
		private static bool Prefix(Plant plant, ref bool __result)
		{
			try
			{
				if (IsOurs(plant))
				{
					__result = false;
					return false;
				}
			}
			catch (Exception ex)
			{
				ManualLogSource log = Core.Log;
				if (log != null)
				{
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(28, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[究极幽噬战神] CanFreezeFire 前缀异常：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(EffectManager), "SetEffect", new Type[]
	{
		typeof(Plant),
		typeof(EffectType),
		typeof(float),
		typeof(float)
	})]
	internal static class PlantCurseSetEffectPatch
	{
		[HarmonyPrefix]
		private static bool Prefix(Plant plant, EffectType effectType, ref bool __result)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				if (effectType != Core.CurseEffect)
				{
					return true;
				}
				if (IsOurs(plant))
				{
					__result = false;
					return false;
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
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[究极幽噬战神] SetEffect 前缀异常：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(EffectManager), "SetFixedCurse", new Type[]
	{
		typeof(Plant),
		typeof(float)
	})]
	internal static class PlantCurseSetFixedPatch
	{
		[HarmonyPrefix]
		private static bool Prefix(Plant plant, ref bool __result)
		{
			try
			{
				if (IsOurs(plant))
				{
					__result = false;
					return false;
				}
			}
			catch (Exception ex)
			{
				ManualLogSource log = Core.Log;
				if (log != null)
				{
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(28, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[究极幽噬战神] SetFixedCurse 前缀异常：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(Plant), "TryBeDisable", new Type[]
	{
		typeof(float),
		typeof(bool)
	})]
	internal static class PlantTryBeDisablePatch
	{
		[HarmonyPrefix]
		private static bool Prefix(Plant __instance)
		{
			try
			{
				if (IsOurs(__instance))
				{
					return false;
				}
			}
			catch (Exception ex)
			{
				ManualLogSource log = Core.Log;
				if (log != null)
				{
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(27, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[究极幽噬战神] TryBeDisable 前缀异常：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
			return true;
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

	private static bool IsCherryOrJackbox(DamageType type)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Expected I4, but got Unknown
		int num = (int)type;
		if (num != 15)
		{
			return num == 16;
		}
		return true;
	}
}
