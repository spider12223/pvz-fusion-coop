using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace ButterGloom.BepInEx;

internal static class ButterGloomPatches
{
	[HarmonyPatch(typeof(GloomShroom), "SearchZombie")]
	internal static class GloomShroom_SearchZombie_Patch
	{
		[HarmonyPostfix]
		private static void Postfix(GloomShroom __instance, ref GameObject __result)
		{
			try
			{
				if (IsOurPlant((Plant)(object)__instance))
				{
					ButterGloomBehaviour behaviour = GetBehaviour(__instance);
					if (behaviour != null)
					{
						behaviour.EnsureGloomFields(__instance);
					}
					Zombie val = ButterGloomTargeting.FindNearbyZombie(__instance);
					__result = (((UnityEngine.Object)(object)val != null) ? ((Component)(object)val).gameObject : null);
				}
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
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[ButterGloom] SearchZombie：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
		}
	}

	[HarmonyPatch(typeof(Plant), "Shootable")]
	internal static class Plant_Shootable_Patch
	{
		[HarmonyPostfix]
		private static void Postfix(Plant __instance, ref bool __result)
		{
			try
			{
				GloomShroom val = (GloomShroom)(object)((__instance is GloomShroom) ? __instance : null);
				if ((UnityEngine.Object)(object)val != null && IsOurPlant((Plant)(object)val))
				{
					ButterGloomBehaviour behaviour = GetBehaviour(val);
					if (behaviour != null)
					{
						behaviour.EnsureGloomFields(val);
					}
					__result = ButterGloomTargeting.HasNearbyZombie(val);
				}
			}
			catch
			{
			}
		}
	}

	[HarmonyPatch(typeof(GloomShroom), "Awake")]
	internal static class GloomShroom_Awake_Patch
	{
		[HarmonyPrefix]
		private static void Prefix(GloomShroom __instance)
		{
			try
			{
				if (IsOurPlant((Plant)(object)__instance))
				{
					ButterGloomBehaviour behaviour = GetBehaviour(__instance);
					if (behaviour != null)
					{
						behaviour.EnsureGloomFields(__instance);
					}
					if (behaviour != null)
					{
						behaviour.InitCombatState(__instance);
					}
				}
			}
			catch (Exception ex)
			{
				ManualLogSource pluginLogger = Core.PluginLogger;
				if (pluginLogger != null)
				{
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(20, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[ButterGloom] Awake：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
		}
	}

	[HarmonyPatch(typeof(Plant), "Start")]
	internal static class Plant_Start_Patch
	{
		[HarmonyPostfix]
		private static void Postfix(Plant __instance)
		{
			try
			{
				GloomShroom val = (GloomShroom)(object)((__instance is GloomShroom) ? __instance : null);
				if ((UnityEngine.Object)(object)val != null && IsOurPlant((Plant)(object)val))
				{
					ButterGloomStarVisual.TryRollStarGlimmerOnPlant(__instance);
					ButterGloomBehaviour behaviour = GetBehaviour(val);
					if (behaviour != null)
					{
						behaviour.InitCombatState(val);
					}
					if (behaviour != null)
					{
						behaviour.RefreshStarGlimmerFields(val);
					}
				}
			}
			catch
			{
			}
		}
	}

	[HarmonyPatch(typeof(Bullet_butter), "HitZombie")]
	internal static class Bullet_butter_HitZombie_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(Bullet_butter __instance, Zombie zombie)
		{
			if (!ButterGloomCombat.IsStarPierceBullet((Bullet)(object)__instance))
			{
				return true;
			}
			ButterGloomCombat.ApplyStarPierceHit((Bullet)(object)__instance, zombie);
			return false;
		}
	}

	[HarmonyPatch(typeof(Bullet_kernal), "HitZombie")]
	internal static class Bullet_kernal_HitZombie_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(Bullet_kernal __instance, Zombie zombie)
		{
			if (!ButterGloomCombat.IsStarPierceBullet((Bullet)(object)__instance))
			{
				return true;
			}
			ButterGloomCombat.ApplyStarPierceHit((Bullet)(object)__instance, zombie);
			return false;
		}
	}

	[HarmonyPatch(typeof(Bullet), "HitZombie")]
	internal static class Bullet_HitZombie_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(Bullet __instance, Zombie zombie)
		{
			if (!ButterGloomCombat.IsStarPierceBullet(__instance))
			{
				return true;
			}
			ButterGloomCombat.ApplyStarPierceHit(__instance, zombie);
			return false;
		}
	}

	[HarmonyPatch(typeof(Bullet), "Die")]
	internal static class Bullet_Die_Patch
	{
		[HarmonyPrefix]
		private static void Prefix(Bullet __instance)
		{
			ButterGloomCombat.ForgetStarPierceBullet(__instance);
		}
	}

	[HarmonyPatch(typeof(Plant), "PlantShootUpdate")]
	internal static class Plant_PlantShootUpdate_Patch
	{
		[HarmonyPostfix]
		private static void Postfix(Plant __instance)
		{
			try
			{
				GloomShroom val = (GloomShroom)(object)((__instance is GloomShroom) ? __instance : null);
				if (!((UnityEngine.Object)(object)val != null) || !IsOurPlant((Plant)(object)val))
				{
					return;
				}
				ButterGloomBehaviour behaviour = GetBehaviour(val);
				if (!(behaviour == null) && ((Entity)val).anim == null)
				{
					ButterGloomAnim.BindAnimator(val, behaviour);
					if (((Entity)val).anim != null && ((Plant)val).thePlantAttackCountDown >= 0f)
					{
						ButterGloomAnim.PlayMeleeTrigger(val);
					}
				}
			}
			catch
			{
			}
		}
	}

	[HarmonyPatch(typeof(Shooter), "AnimShoot")]
	internal static class Shooter_AnimShoot_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(Shooter __instance, ref Bullet __result)
		{
			try
			{
				GloomShroom val = (GloomShroom)(object)((__instance is GloomShroom) ? __instance : null);
				if ((UnityEngine.Object)(object)val == null || !IsOurPlant((Plant)(object)val))
				{
					return true;
				}
				ButterGloomBehaviour behaviour = GetBehaviour(val);
				if (behaviour == null)
				{
					return true;
				}
				behaviour.EnsureGloomFields(val);
				if (!ButterGloomTargeting.HasNearbyZombie(val) && !ButterGloomAnim.IsMeleeAttackState(val))
				{
					return true;
				}
				ButterGloomCombat.ApplyMeleeBurst(val);
				__result = null;
				return false;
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
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[ButterGloom] AnimShoot：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
				return true;
			}
		}
	}

	[HarmonyPatch(typeof(GloomShroom), "Shoot1")]
	internal static class GloomShroom_Shoot1_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(GloomShroom __instance, ref Bullet __result)
		{
			try
			{
				if (!IsOurPlant((Plant)(object)__instance))
				{
					return true;
				}
				__result = null;
				return false;
			}
			catch
			{
				return true;
			}
		}
	}

	private static bool IsOurPlant(Plant plant)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)plant == null)
		{
			return false;
		}
		try
		{
			return (int)plant.thePlantType == 5158;
		}
		catch
		{
			return false;
		}
	}

	private static ButterGloomBehaviour GetBehaviour(GloomShroom plant)
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return null;
		}
		try
		{
			return ((Component)(object)plant).gameObject.GetComponent<ButterGloomBehaviour>();
		}
		catch
		{
			return null;
		}
	}
}
