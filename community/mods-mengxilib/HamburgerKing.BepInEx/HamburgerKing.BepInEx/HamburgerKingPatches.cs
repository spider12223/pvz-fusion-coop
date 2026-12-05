using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace HamburgerKing.BepInEx;

internal static class HamburgerKingPatches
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
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				PlantType item = (PlantType)5172;
				if (!CustomCore.TypeMgrExtra.IsNut.Contains(item))
				{
					CustomCore.TypeMgrExtra.IsNut.Add(item);
				}
				if (!CustomCore.TypeMgrExtra.IsTallNut.Contains(item))
				{
					CustomCore.TypeMgrExtra.IsTallNut.Add(item);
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
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[HamburgerKing] 类型标记：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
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
				if (IsOurPlant(plant))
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
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(33, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[HamburgerKing] UncrashablePlant：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(Plant), "TakeDamage")]
	internal static class Plant_TakeDamage_Cap
	{
		[HarmonyPrefix]
		private static void Prefix(Plant __instance, ref int damage)
		{
			try
			{
				if (IsOurPlant(__instance) && !__instance.isCrashed && damage > 1000)
				{
					damage = 1000;
				}
			}
			catch
			{
			}
		}
	}

	[HarmonyPatch(typeof(Hamburger), "ProducerUpdate")]
	internal static class Hamburger_ProducerUpdate_Block
	{
		[HarmonyPrefix]
		private static bool Prefix(Hamburger __instance)
		{
			return !IsOurPlant((Plant)(object)__instance);
		}
	}

	[HarmonyPatch(typeof(Shooter), "AnimShoot")]
	internal static class Shooter_AnimShoot_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(Shooter __instance, ref Bullet __result)
		{
			Hamburger val = (Hamburger)(object)((__instance is Hamburger) ? __instance : null);
			if ((UnityEngine.Object)(object)val == null || !IsOurPlant((Plant)(object)val))
			{
				return true;
			}
			__result = HamburgerKingCombat.FireAttackVolley(val);
			return false;
		}
	}

	[HarmonyPatch(typeof(Hamburger), "Shoot1")]
	internal static class Hamburger_Shoot1_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(Hamburger __instance, ref Bullet __result)
		{
			if (!IsOurPlant((Plant)(object)__instance))
			{
				return true;
			}
			__result = HamburgerKingCombat.FireAttackVolley(__instance);
			return false;
		}
	}

	[HarmonyPatch(typeof(Hamburger), "Shoot2")]
	internal static class Hamburger_Shoot2_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(Hamburger __instance, ref Bullet __result)
		{
			if (!IsOurPlant((Plant)(object)__instance))
			{
				return true;
			}
			__result = null;
			return false;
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
				Hamburger val = (Hamburger)(object)((__instance is Hamburger) ? __instance : null);
				if ((UnityEngine.Object)(object)val != null && IsOurPlant((Plant)(object)val))
				{
					HamburgerKingStarVisual.TryRollStarGlimmerOnPlant(__instance);
					HamburgerKingBehaviour component = ((Component)(object)__instance).GetComponent<HamburgerKingBehaviour>();
					if (component != null)
					{
						component.InitPlantState(val);
					}
				}
			}
			catch
			{
			}
		}
	}

	[HarmonyPatch(typeof(Bullet), "CheckZombie")]
	internal static class Bullet_CheckZombie_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(Bullet __instance, Zombie zombie)
		{
			if (!HamburgerKingCombat.IsPierceBullet(__instance))
			{
				return true;
			}
			HamburgerKingCombat.ApplyPierceHit(__instance, zombie);
			return false;
		}
	}

	[HarmonyPatch(typeof(Bullet_butter), "HitZombie")]
	internal static class Bullet_butter_HitZombie_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(Bullet_butter __instance, Zombie zombie)
		{
			if (!HamburgerKingCombat.IsPierceBullet((Bullet)(object)__instance))
			{
				return true;
			}
			HamburgerKingCombat.ApplyPierceHit((Bullet)(object)__instance, zombie);
			return false;
		}
	}

	[HarmonyPatch(typeof(Bullet_pea), "HitZombie")]
	internal static class Bullet_pea_HitZombie_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(Bullet_pea __instance, Zombie zombie)
		{
			if (!HamburgerKingCombat.IsPierceBullet((Bullet)(object)__instance))
			{
				return true;
			}
			HamburgerKingCombat.ApplyPierceHit((Bullet)(object)__instance, zombie);
			return false;
		}
	}

	[HarmonyPatch(typeof(Bullet_winterMelon), "HitZombie")]
	internal static class Bullet_winterMelon_HitZombie_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(Bullet_winterMelon __instance, Zombie zombie)
		{
			if (!HamburgerKingCombat.IsPierceBullet((Bullet)(object)__instance))
			{
				return true;
			}
			HamburgerKingCombat.ApplyPierceHit((Bullet)(object)__instance, zombie);
			return false;
		}
	}

	[HarmonyPatch(typeof(Bullet_melon), "HitZombie")]
	internal static class Bullet_melon_HitZombie_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(Bullet_melon __instance, Zombie zombie)
		{
			if (!HamburgerKingCombat.IsPierceBullet((Bullet)(object)__instance))
			{
				return true;
			}
			HamburgerKingCombat.ApplyPierceHit((Bullet)(object)__instance, zombie);
			return false;
		}
	}

	[HarmonyPatch(typeof(Bullet_ultimateSun), "HitZombie")]
	internal static class Bullet_ultimateSun_HitZombie_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(Bullet_ultimateSun __instance, Zombie zombie)
		{
			if (!HamburgerKingCombat.IsPierceBullet((Bullet)(object)__instance))
			{
				return true;
			}
			HamburgerKingCombat.ApplyPierceHit((Bullet)(object)__instance, zombie);
			return false;
		}
	}

	[HarmonyPatch(typeof(Bullet_cactus), "HitZombie")]
	internal static class Bullet_cactus_HitZombie_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(Bullet_cactus __instance, Zombie zombie)
		{
			if (!HamburgerKingCombat.IsPierceBullet((Bullet)(object)__instance))
			{
				return true;
			}
			HamburgerKingCombat.ApplyPierceHit((Bullet)(object)__instance, zombie);
			return false;
		}
	}

	[HarmonyPatch(typeof(Bullet), "HitZombie")]
	internal static class Bullet_HitZombie_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(Bullet __instance, Zombie zombie)
		{
			if (!HamburgerKingCombat.IsPierceBullet(__instance))
			{
				return true;
			}
			HamburgerKingCombat.ApplyPierceHit(__instance, zombie);
			return false;
		}
	}

	[HarmonyPatch(typeof(Bullet), "Die")]
	internal static class Bullet_Die_Patch
	{
		[HarmonyPrefix]
		private static void Prefix(Bullet __instance)
		{
			HamburgerKingCombat.ForgetPierceBullet(__instance);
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
			return (int)plant.thePlantType == 5172;
		}
		catch
		{
			return false;
		}
	}
}
