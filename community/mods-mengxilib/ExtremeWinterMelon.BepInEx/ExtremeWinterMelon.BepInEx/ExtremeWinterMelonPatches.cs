using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace ExtremeWinterMelon.BepInEx;

internal static class ExtremeWinterMelonPatches
{
	[HarmonyPatch(typeof(WinterMelon), "GetBulletType")]
	internal static class WinterMelon_GetBulletType_Patch
	{
		[HarmonyPostfix]
		private static void Postfix(WinterMelon __instance, ref BulletType __result)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Expected I4, but got Unknown
			if (IsOurPlant((Plant)(object)__instance))
			{
				__result = (BulletType)(int)Core.BulletTypeId;
			}
		}
	}

	[HarmonyPatch(typeof(Thrower), "Shoot1")]
	internal static class Thrower_Shoot1_Patch
	{
		[HarmonyPostfix]
		private static void Postfix(Thrower __instance, ref Bullet __result)
		{
			try
			{
				WinterMelon val = (WinterMelon)(object)((__instance is WinterMelon) ? __instance : null);
				if ((UnityEngine.Object)(object)val != null && !((UnityEngine.Object)(object)__result == null) && IsOurBullet(__result))
				{
					ApplyBulletFromPlant(__result, val);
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
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[ExtremeWinterMelon] Shoot1：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
		}
	}

	[HarmonyPatch(typeof(Bullet), "InitData")]
	[HarmonyPriority(0)]
	internal static class Bullet_InitData_Patch
	{
		[HarmonyPostfix]
		private static void Postfix(Bullet __instance)
		{
			try
			{
				if (IsOurBullet(__instance))
				{
					Plant val = __instance.from;
					WinterMelon val2 = (WinterMelon)(object)((val is WinterMelon) ? val : null);
					if ((UnityEngine.Object)(object)val2 != null && IsOurPlant((Plant)(object)val2))
					{
						ApplyBulletFromPlant(__instance, val2);
					}
					else if (__instance.Damage <= 0)
					{
						__instance.Damage = 100;
					}
				}
			}
			catch (Exception ex)
			{
				ManualLogSource pluginLogger = Core.PluginLogger;
				if (pluginLogger != null)
				{
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(30, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[ExtremeWinterMelon] InitData：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
		}
	}

	[HarmonyPatch(typeof(Bullet_winterMelon_ultimate), "HitZombie", new Type[] { typeof(Zombie) })]
	internal static class Bullet_winterMelon_ultimate_HitZombie_Patch
	{
		[HarmonyPostfix]
		private static void Postfix(Bullet_winterMelon_ultimate __instance, Zombie z)
		{
			try
			{
				if (!IsOurBullet((Bullet)(object)__instance) || (UnityEngine.Object)(object)z == null)
				{
					return;
				}
				bool flag = IsZombieFrozen(z);
				try
				{
					z.AddfreezeLevel(100, 0);
				}
				catch
				{
				}
				if (!flag)
				{
					return;
				}
				int num = Mathf.Max(1, (int)((float)GetZombieCurrentHealth(z) * 0.3f));
				try
				{
					z.BodyTakeDamage(num);
				}
				catch
				{
					try
					{
						z.BodyTakeDamage(num);
					}
					catch
					{
					}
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
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[ExtremeWinterMelon] HitZombie：");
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
			return (int)plant.thePlantType == 5154;
		}
		catch
		{
			return false;
		}
	}

	private static bool IsOurBullet(Bullet bullet)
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

	private static bool IsZombieFrozen(Zombie zombie)
	{
		try
		{
			if (zombie.GetAttrTimers().freezeTimer > 0f)
			{
				return true;
			}
		}
		catch
		{
		}
		try
		{
			return zombie.freezeLevel > 0;
		}
		catch
		{
			return false;
		}
	}

	private static int GetZombieCurrentHealth(Zombie zombie)
	{
		int num = (int)zombie.theHealth;
		try
		{
			num += Math.Max(0, zombie.theFirstArmorHealth);
		}
		catch
		{
		}
		return Math.Max(0, num);
	}

	private static void ApplyBulletFromPlant(Bullet bullet, WinterMelon plant)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)bullet == null || !IsOurPlant((Plant)(object)plant))
		{
			return;
		}
		try
		{
			bullet.from = (Plant)(object)plant;
			bullet.fromType = ((Plant)plant).thePlantType;
			int num = ((((Plant)plant).attackDamage > 0) ? ((Plant)plant).attackDamage : 100);
			if (num > 0)
			{
				bullet.Damage = num;
			}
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
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[ExtremeWinterMelon] ApplyBulletFromPlant：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}
}
