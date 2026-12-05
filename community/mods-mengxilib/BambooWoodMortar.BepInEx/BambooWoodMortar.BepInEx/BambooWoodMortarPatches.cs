using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace BambooWoodMortar.BepInEx;

internal static class BambooWoodMortarPatches
{
	[HarmonyPatch(typeof(Shooter), "AnimShoot")]
	internal static class Shooter_AnimShoot_BambooWoodMortarOnly
	{
		private static bool Prefix(Shooter __instance, ref Bullet __result)
		{
			CabbageCannon val = (CabbageCannon)(object)((__instance is CabbageCannon) ? __instance : null);
			if ((UnityEngine.Object)(object)val == null || !IsBambooWoodMortar(val))
			{
				return true;
			}
			try
			{
				if (!TryConsumeAnimShootWindow(val))
				{
					__result = null;
					return false;
				}
				if ((UnityEngine.Object)(object)FindNearestZombieIn3Rows(val) == null)
				{
					__result = null;
					return false;
				}
				BambooWoodMortarBehaviour component = ((Component)(object)val).gameObject.GetComponent<BambooWoodMortarBehaviour>();
				bool flag = component != null && component.PreviewPeriodicHeavyThisShot();
				Bullet val2 = FireMortarBullet(val, flag);
				if (component != null && (UnityEngine.Object)(object)val2 != null)
				{
					component.CommitAnimShotCycle(flag);
				}
				__result = (((UnityEngine.Object)(object)val2 != null) ? val2 : null);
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
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[BambooWoodMortar] AnimShoot：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
				__result = null;
			}
			return false;
		}
	}

	[HarmonyPatch(typeof(Shooter), "AnimShoot2")]
	internal static class Shooter_AnimShoot2_BambooWoodMortarBlock
	{
		private static bool Prefix(Shooter __instance)
		{
			CabbageCannon val = (CabbageCannon)(object)((__instance is CabbageCannon) ? __instance : null);
			if (!((UnityEngine.Object)(object)val == null))
			{
				return !IsBambooWoodMortar(val);
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(CabbageCannon), "Shoot1")]
	internal static class CabbageCannon_Shoot1_BambooWoodMortarBlock
	{
		private static bool Prefix(CabbageCannon __instance, ref Bullet __result)
		{
			if (!IsBambooWoodMortar(__instance))
			{
				return true;
			}
			__result = null;
			return false;
		}
	}

	[HarmonyPatch(typeof(Shooter), "Shoot2")]
	internal static class Shooter_Shoot2_BambooWoodMortarBlock
	{
		private static bool Prefix(Shooter __instance, ref Bullet __result)
		{
			CabbageCannon val = (CabbageCannon)(object)((__instance is CabbageCannon) ? __instance : null);
			if ((UnityEngine.Object)(object)val != null && IsBambooWoodMortar(val))
			{
				__result = null;
				return false;
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(Thrower), "ShootZombie")]
	internal static class Thrower_ShootZombie_BambooWoodMortarBlock
	{
		private static bool Prefix(Thrower __instance)
		{
			CabbageCannon val = (CabbageCannon)(object)((__instance is CabbageCannon) ? __instance : null);
			if (!((UnityEngine.Object)(object)val == null))
			{
				return !IsBambooWoodMortar(val);
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(Thrower), "MelonShoot")]
	internal static class Thrower_MelonShoot_BambooWoodMortarBlock
	{
		private static bool Prefix(Thrower __instance)
		{
			CabbageCannon val = (CabbageCannon)(object)((__instance is CabbageCannon) ? __instance : null);
			if (!((UnityEngine.Object)(object)val == null))
			{
				return !IsBambooWoodMortar(val);
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(CabbageCannon), "ThrowerSearchZombie")]
	internal static class CabbageCannon_ThrowerSearchZombie_BambooWoodMortar
	{
		private static bool Prefix(CabbageCannon __instance, ref Zombie __result)
		{
			if (!IsBambooWoodMortar(__instance))
			{
				return true;
			}
			__result = FindNearestZombieIn3Rows(__instance);
			return false;
		}
	}

	[HarmonyPatch(typeof(Bullet_cabbage), "HitZombie")]
	internal static class BambooWoodMortarBulletHitZombiePostfix
	{
		[HarmonyPostfix]
		private static void Postfix(Bullet_cabbage __instance, Zombie zombie)
		{
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				if ((UnityEngine.Object)(object)zombie != null)
				{
					BambooWoodMortarStiffStun.TryReleaseIfDying(zombie);
				}
				if ((UnityEngine.Object)(object)zombie == null || BambooWoodMortarStiffStun.IsDyingOrDead(zombie))
				{
					return;
				}
				float durationSeconds;
				if (((Bullet)__instance).theBulletType == Core.NormalBulletType)
				{
					durationSeconds = 0.75f;
				}
				else
				{
					if (((Bullet)__instance).theBulletType != Core.HeavyBulletType)
					{
						return;
					}
					durationSeconds = 30f;
				}
				BambooWoodMortarStiffStun.Apply(zombie, durationSeconds);
			}
			catch
			{
			}
		}
	}

	[HarmonyPatch(typeof(Zombie), "Die")]
	internal static class BambooWoodMortarZombieDieReleaseStunPatch
	{
		[HarmonyPrefix]
		private static void Prefix(Zombie __instance)
		{
			BambooWoodMortarStiffStun.ReleaseOnDeath(__instance);
		}
	}

	[HarmonyPatch(typeof(Zombie), "TakeDamage")]
	internal static class BambooWoodMortarZombieTakeDamageReleaseStunPatch
	{
		[HarmonyPostfix]
		private static void Postfix(Zombie __instance)
		{
			BambooWoodMortarStiffStun.TryReleaseIfDying(__instance);
		}
	}

	[HarmonyPatch(typeof(Zombie), "BodyTakeDamage")]
	internal static class BambooWoodMortarZombieBodyTakeDamageReleaseStunPatch
	{
		[HarmonyPostfix]
		private static void Postfix(Zombie __instance)
		{
			BambooWoodMortarStiffStun.TryReleaseIfDying(__instance);
		}
	}

	[HarmonyPatch(typeof(Zombie), "Update")]
	internal static class BambooWoodMortarZombieUpdateReleaseStunPatch
	{
		[HarmonyPostfix]
		private static void Postfix(Zombie __instance)
		{
			BambooWoodMortarStiffStun.TryReleaseIfDying(__instance);
		}
	}

	private static readonly System.Collections.Generic.Dictionary<IntPtr, float> LastAnimShootTime = new System.Collections.Generic.Dictionary<IntPtr, float>();

	internal static Zombie FindNearestZombieIn3Rows(CabbageCannon plant)
	{
		if ((UnityEngine.Object)(object)(((UnityEngine.Object)(object)plant != null) ? ((Entity)plant).board : null) == null || ((Entity)plant).axis == null)
		{
			return null;
		}
		Vector3 position = ((Entity)plant).axis.position;
		Il2CppSystem.Collections.Generic.List<Zombie> zombieArray = ((Entity)plant).board.zombieArray;
		if (zombieArray == null)
		{
			return null;
		}
		Zombie result = null;
		float num = float.MaxValue;
		foreach (Zombie item in zombieArray)
		{
			if (!((UnityEngine.Object)(object)item == null) && Mathf.Abs(item.theZombieRow - ((Plant)plant).thePlantRow) <= 1 && Thrower.ThrowSearchZombie(item) && !(((Entity)item).axis == null) && ((Entity)item).axis.position.x > ((Entity)plant).axis.position.x)
			{
				float sqrMagnitude = (((Entity)item).axis.position - position).sqrMagnitude;
				if (sqrMagnitude < num)
				{
					num = sqrMagnitude;
					result = item;
				}
			}
		}
		return result;
	}

	internal static Bullet FireMortarBullet(CabbageCannon plant, bool useHeavyShell)
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		if (((Plant)plant).shoot == null)
		{
			Core.PluginLogger?.LogWarning("[BambooWoodMortar] shoot 为空，无法发射；请检查预制体发射点命名。");
			return null;
		}
		Zombie val = FindNearestZombieIn3Rows(plant);
		if ((UnityEngine.Object)(object)val == null || ((Entity)val).axis == null)
		{
			return null;
		}
		Vector3 position = ((Plant)plant).shoot.position;
		float x = position.x;
		float y = position.y;
		float num = x + UnityEngine.Random.Range(-0.3f, 0.3f);
		float num2 = y + UnityEngine.Random.Range(-0.3f, 0.3f);
		Vector2 startPos = new Vector2(num, num2);
		float flightTime = GetFlightTime(plant);
		Vector2 targetVelocity = Vector2.zero;
		try
		{
			targetVelocity = val.Velocity;
		}
		catch
		{
		}
		BulletType val2 = (useHeavyShell ? Core.HeavyBulletType : Core.NormalBulletType);
		Vector2 colliderPosition = val.ColliderPosition;
		Bullet val3 = CreateBullet.Instance.SetBullet(num, num2, val.theZombieRow, val2, (BulletMoveWay)8, false);
		if ((UnityEngine.Object)(object)val3 != null)
		{
			ApplyProjectileVelocity(val3, startPos, targetVelocity, colliderPosition, flightTime);
			val3.targetPlant = null;
			val3.targetZombie = val;
		}
		if ((UnityEngine.Object)(object)val3 == null)
		{
			return null;
		}
		val3.Damage = (useHeavyShell ? 1000 : ((Plant)plant).attackDamage);
		val3.fromType = ((Plant)plant).thePlantType;
		float num3 = UnityEngine.Random.Range(0.9f, 1.1f);
		GameAPP.PlaySound(145, 0.35f, num3);
		return val3;
	}

	private static float GetFlightTime(CabbageCannon plant)
	{
		if ((UnityEngine.Object)(object)plant != null && ((Thrower)plant).flightTime > 0f)
		{
			return ((Thrower)plant).flightTime;
		}
		return 1.275f;
	}

	private static void ApplyProjectileVelocity(Bullet bullet, Vector2 startPos, Vector2 targetVelocity, Vector2 target, float flightTime)
	{
		if (!((UnityEngine.Object)(object)bullet == null))
		{
			if (flightTime <= 0f)
			{
				flightTime = 1.275f;
			}
			try
			{
				bullet.SetSpeed(startPos, targetVelocity, target, flightTime);
				return;
			}
			catch
			{
			}
			float num = target.x - startPos.x;
			float num2 = target.y - startPos.y;
			bullet.velocity = new Vector2(num / flightTime, bullet.velocity.y);
			bullet.velocity = new Vector2(bullet.velocity.x, (num2 + 2f * flightTime * flightTime) / flightTime);
			bullet.acceleration = new Vector2(bullet.acceleration.x, -4f);
		}
	}

	private static bool TryConsumeAnimShootWindow(CabbageCannon cc)
	{
		float time = Time.time;
		float num = Mathf.Max(0.5f, 1.2750001f);
		if (LastAnimShootTime.TryGetValue(((Il2CppObjectBase)(object)cc).Pointer, out var value) && time - value < num)
		{
			return false;
		}
		LastAnimShootTime[((Il2CppObjectBase)(object)cc).Pointer] = time;
		return true;
	}

	private static bool IsBambooWoodMortar(CabbageCannon cc)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)cc != null)
		{
			return (int)((Plant)cc).thePlantType == 5149;
		}
		return false;
	}
}
