using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace GloomPumpkin.BepInEx;

internal static class GloomPumpkinPatches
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
				GloomPumpkinBehaviour behaviour = GetBehaviour(__instance);
				if (behaviour != null)
				{
					behaviour.EnsureGloomFields(__instance);
				}
				if (!(__result != null))
				{
					Zombie val = GloomPumpkinTargeting.FindNearbyZombie(__instance);
					if ((UnityEngine.Object)(object)val != null)
					{
						__result = ((Component)(object)val).gameObject;
					}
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
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[GloomPumpkin] SearchZombie：");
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
				if ((UnityEngine.Object)(object)val != null && IsOurPlant((Plant)(object)val))
				{
					GloomPumpkinBehaviour behaviour = GetBehaviour(val);
					if (behaviour != null)
					{
						behaviour.EnsureGloomFields(val);
					}
					if (GloomPumpkinTargeting.HasNearbyZombie(val))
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
					GloomPumpkinBehaviour behaviour = GetBehaviour(__instance);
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
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(21, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[GloomPumpkin] Awake：");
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
					GloomPumpkinBehaviour behaviour = GetBehaviour(val);
					if (behaviour != null)
					{
						behaviour.InitCombatState(val);
					}
				}
			}
			catch
			{
			}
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
				GloomPumpkinBehaviour behaviour = GetBehaviour(val);
				if (!(behaviour == null) && ((Entity)val).anim == null)
				{
					GloomPumpkinAnim.BindAnimator(val, behaviour);
					if (((Entity)val).anim != null && ((Plant)val).thePlantAttackCountDown >= 0f)
					{
						GloomPumpkinAnim.PlayMeleeTrigger(val);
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
				GloomPumpkinBehaviour behaviour = GetBehaviour(val);
				if (behaviour == null)
				{
					return true;
				}
				behaviour.EnsureGloomFields(val);
				if (!GloomPumpkinTargeting.HasNearbyZombie(val) && !GloomPumpkinAnim.IsMeleeAttackState(val))
				{
					return true;
				}
				GloomPumpkinCombat.ApplyMeleeSingleBurst(val);
				__result = null;
				return false;
			}
			catch (Exception ex)
			{
				ManualLogSource pluginLogger = Core.PluginLogger;
				if (pluginLogger != null)
				{
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(25, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[GloomPumpkin] AnimShoot：");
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

	[HarmonyPatch(typeof(CreatePlant), "SetLayer")]
	internal static class CreatePlant_SetLayer_Patch
	{
		[HarmonyPrefix]
		private static void Prefix(Plant plant)
		{
			try
			{
				if (IsOurPlant(plant))
				{
					GloomPumpkinPrefabSetup.EnsurePlantFields(plant);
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
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[GloomPumpkin] SetLayer：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
		}

		[HarmonyPostfix]
		private static void Postfix(Plant plant)
		{
			try
			{
				if (IsOurPlant(plant))
				{
					GloomPumpkinSorting.ConfigureShell(plant);
				}
			}
			catch
			{
			}
		}
	}

	[HarmonyPatch(typeof(CreatePlant), "SetPlant")]
	internal static class CreatePlant_SetPlant_Patch
	{
		[HarmonyPostfix]
		private static void Postfix(ref Plant __result)
		{
			try
			{
				if (IsOurPlant(__result))
				{
					GloomPumpkinStats.ApplySpawnHealth(__result);
					GloomPumpkinSorting.ConfigureShell(__result);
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
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[GloomPumpkin] SetPlant：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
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
			return (int)plant.thePlantType == 5165;
		}
		catch
		{
			return false;
		}
	}

	private static GloomPumpkinBehaviour GetBehaviour(GloomShroom plant)
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return null;
		}
		try
		{
			return ((Component)(object)plant).gameObject.GetComponent<GloomPumpkinBehaviour>();
		}
		catch
		{
			return null;
		}
	}
}
