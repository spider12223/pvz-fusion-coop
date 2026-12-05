using Il2Cpp;
using MelonLoader;
using System;
using System.Reflection;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace GloomShroomPult.BepInEx;

internal static class GloomShroomPultPatches
{
	[HarmonyPatch(typeof(GloomShroom), "SearchZombie")]
	internal static class GloomShroom_SearchZombie_Patch
	{
		[HarmonyPostfix]
		private static void Postfix(GloomShroom __instance, ref GameObject __result)
		{
			try
			{
				if (!IsOurPlant((Plant)(object)__instance))
				{
					return;
				}
				GloomShroomPultBehaviour behaviour = GetBehaviour(__instance);
				if (behaviour == null)
				{
					return;
				}
				behaviour.RefreshAttackMode();
				behaviour.EnsureGloomFields(__instance);
				if (behaviour.CurrentMode == 1)
				{
					if (__result == null)
					{
						Zombie val = GloomShroomPultTargeting.FindNearbyZombie(__instance);
						if ((UnityEngine.Object)(object)val != null)
						{
							__result = ((Component)(object)val).gameObject;
						}
					}
				}
				else if (behaviour.CurrentMode == 2)
				{
					Zombie val2 = GloomShroomPultTargeting.FindAheadZombie(__instance);
					__result = (((UnityEngine.Object)(object)val2 != null) ? ((Component)(object)val2).gameObject : null);
				}
				else
				{
					__result = null;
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
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[GloomShroomPult] SearchZombie：");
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
				if (__result)
				{
					return;
				}
				GloomShroom val = (GloomShroom)(object)((__instance is GloomShroom) ? __instance : null);
				if (val == null || !IsOurPlant((Plant)(object)val))
				{
					return;
				}
				GloomShroomPultBehaviour behaviour = GetBehaviour(val);
				if (!(behaviour == null))
				{
					behaviour.EnsureGloomFields(val);
					behaviour.RefreshAttackMode();
					if (behaviour.CurrentMode == 1 && GloomShroomPultTargeting.HasNearbyZombie(val))
					{
						__result = true;
					}
					else if (behaviour.CurrentMode == 2 && GloomShroomPultTargeting.HasAheadZombie(val))
					{
						__result = true;
					}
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
					GloomShroomPultBehaviour? behaviour = GetBehaviour(__instance);
					behaviour?.EnsureGloomFields(__instance);
					behaviour?.InitCombatState(__instance);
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
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[GloomShroomPult] Awake：");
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
				if (val != null && IsOurPlant((Plant)(object)val))
				{
					GetBehaviour(val)?.InitCombatState(val);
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
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[GloomShroomPult] Start：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
		}
	}

	[HarmonyPatch(typeof(Plant), "PlantShootUpdate")]
	internal static class Plant_PlantShootUpdate_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(Plant __instance)
		{
			try
			{
				GloomShroom val = (GloomShroom)(object)((__instance is GloomShroom) ? __instance : null);
				if (val == null || !IsOurPlant((Plant)(object)val))
				{
					return true;
				}
				GloomShroomPultBehaviour behaviour = GetBehaviour(val);
				if (behaviour == null)
				{
					return true;
				}
				behaviour.EnsureGloomFields(val);
				behaviour.RefreshAttackMode();
				if (behaviour.CurrentMode == 2)
				{
					TickAttackCountDown((Plant)(object)val);
					if (((Plant)val).thePlantAttackCountDown < 0f && GloomShroomPultTargeting.HasAheadZombie(val))
					{
						behaviour.TriggerRangedAnimation();
						((Plant)val).thePlantAttackCountDown = ((((Plant)val).thePlantAttackInterval > 0.05f) ? ((Plant)val).thePlantAttackInterval : 1.5f);
					}
					return false;
				}
				if (behaviour.CurrentMode != 1)
				{
					TickAttackCountDown((Plant)(object)val);
					return false;
				}
				return true;
			}
			catch
			{
				return true;
			}
		}

		[HarmonyPostfix]
		private static void Postfix(Plant __instance)
		{
			try
			{
				GloomShroom val = (GloomShroom)(object)((__instance is GloomShroom) ? __instance : null);
				if (val == null || !IsOurPlant((Plant)(object)val))
				{
					return;
				}
				GloomShroomPultBehaviour behaviour = GetBehaviour(val);
				if (!(behaviour == null) && behaviour.CurrentMode == 1 && ((Entity)val).anim == null)
				{
					GloomShroomPultAnim.BindAnimator(val, behaviour);
					if (((Entity)val).anim != null && ((Plant)val).thePlantAttackCountDown >= 0f)
					{
						GloomShroomPultAnim.PlayMeleeTrigger(val);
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
				if (val == null || !IsOurPlant((Plant)(object)val))
				{
					return true;
				}
				GloomShroomPultBehaviour behaviour = GetBehaviour(val);
				if (behaviour == null)
				{
					return true;
				}
				switch (GloomShroomPultAnim.ResolveAnimShootMode(val, behaviour))
				{
				case 1:
					GloomShroomPultCombat.ApplyMeleeSingleBurst(val);
					__result = null;
					return false;
				case 2:
					behaviour.ClearPendingAnimShootMode();
					__result = behaviour.ShootRangedBullet();
					return false;
				default:
					return true;
				}
			}
			catch (Exception ex)
			{
				ManualLogSource pluginLogger = Core.PluginLogger;
				if (pluginLogger != null)
				{
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(28, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[GloomShroomPult] AnimShoot：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
				return true;
			}
		}
	}

	[HarmonyPatch(typeof(Shooter), "AnimShoot2")]
	internal static class Shooter_AnimShoot2_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(Shooter __instance)
		{
			try
			{
				GloomShroom val = (GloomShroom)(object)((__instance is GloomShroom) ? __instance : null);
				if (val == null || !IsOurPlant((Plant)(object)val))
				{
					return true;
				}
				GloomShroomPultBehaviour behaviour = GetBehaviour(val);
				if (behaviour == null)
				{
					return true;
				}
				if (GloomShroomPultAnim.ResolveAnimShootMode(val, behaviour) != 2)
				{
					return true;
				}
				behaviour.ShootRangedBullet();
				return false;
			}
			catch (Exception ex)
			{
				ManualLogSource pluginLogger = Core.PluginLogger;
				if (pluginLogger != null)
				{
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(29, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[GloomShroomPult] AnimShoot2：");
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
				GloomShroomPultBehaviour behaviour = GetBehaviour(__instance);
				if (behaviour == null)
				{
					return true;
				}
				switch (GloomShroomPultAnim.ResolveAnimShootMode(__instance, behaviour))
				{
				case 1:
					__result = null;
					return false;
				case 2:
					__result = behaviour.ShootRangedBullet();
					return false;
				default:
					return true;
				}
			}
			catch
			{
				return true;
			}
		}
	}

	[HarmonyPatch(typeof(Bullet_cabbage), "HitZombie", new Type[] { typeof(Zombie) })]
	internal static class Bullet_cabbage_HitZombie_Patch
	{
		[HarmonyPostfix]
		private static void Postfix(Bullet_cabbage __instance, Zombie zombie)
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				if (!((UnityEngine.Object)(object)__instance == null) && !((UnityEngine.Object)(object)zombie == null) && ((Bullet)__instance).theBulletType == Core.BulletTypeId)
				{
					int damage = ((((Bullet)__instance).Damage > 0) ? ((Bullet)__instance).Damage : 200);
					PlantType fromType;
					try
					{
						fromType = (PlantType)((!((UnityEngine.Object)(object)((Bullet)__instance).from != null)) ? 5155 : ((int)((Bullet)__instance).from.thePlantType));
					}
					catch
					{
						fromType = (PlantType)5155;
					}
					GloomShroomPultCombat.ApplyGloomBulletHit(zombie, damage, fromType);
				}
			}
			catch (Exception ex)
			{
				ManualLogSource pluginLogger = Core.PluginLogger;
				if (pluginLogger != null)
				{
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(28, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[GloomShroomPult] HitZombie：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
		}
	}

	private static readonly MethodInfo? UpdateAttackCountDownMethod = AccessTools.Method(typeof(Plant), "UpdateAttackCountDown");

	private static void TickAttackCountDown(Plant plant)
	{
		try
		{
			if (UpdateAttackCountDownMethod != null)
			{
				UpdateAttackCountDownMethod.Invoke(plant, null);
			}
		}
		catch
		{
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
			return (int)plant.thePlantType == 5155;
		}
		catch
		{
			return false;
		}
	}

	private static GloomShroomPultBehaviour? GetBehaviour(GloomShroom plant)
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return null;
		}
		try
		{
			return ((Component)(object)plant).gameObject.GetComponent<GloomShroomPultBehaviour>();
		}
		catch
		{
			return null;
		}
	}
}
