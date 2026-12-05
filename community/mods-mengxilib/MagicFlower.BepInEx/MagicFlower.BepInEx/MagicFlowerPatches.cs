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

namespace MagicFlower.BepInEx;

internal static class MagicFlowerPatches
{
	[HarmonyPatch(typeof(Shooter), "AnimShoot")]
	private static class Shooter_AnimShoot_MagicFlowerOnly
	{
		private static bool Prefix(Shooter __instance, ref Bullet __result)
		{
			CabbageCannon val = (CabbageCannon)(object)((__instance is CabbageCannon) ? __instance : null);
			if ((UnityEngine.Object)(object)val == null || !IsMagicFlower(val))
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
				__result = FireOneMortarBullet(val);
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
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[MagicFlower] AnimShoot：");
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
	private static class Shooter_AnimShoot2_MagicFlowerBlock
	{
		private static bool Prefix(Shooter __instance)
		{
			return !IsMagicFlower((CabbageCannon)(object)((__instance is CabbageCannon) ? __instance : null));
		}
	}

	[HarmonyPatch(typeof(CabbageCannon), "Shoot1")]
	private static class CabbageCannon_Shoot1_MagicFlowerBlock
	{
		private static bool Prefix(CabbageCannon __instance, ref Bullet __result)
		{
			if (!IsMagicFlower(__instance))
			{
				return true;
			}
			__result = null;
			return false;
		}
	}

	[HarmonyPatch(typeof(Shooter), "Shoot2")]
	private static class Shooter_Shoot2_MagicFlowerBlock
	{
		private static bool Prefix(Shooter __instance, ref Bullet __result)
		{
			if (IsMagicFlower((CabbageCannon)(object)((__instance is CabbageCannon) ? __instance : null)))
			{
				__result = null;
				return false;
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(Thrower), "ShootZombie")]
	private static class Thrower_ShootZombie_MagicFlowerBlock
	{
		private static bool Prefix(Thrower __instance)
		{
			return !IsMagicFlower((CabbageCannon)(object)((__instance is CabbageCannon) ? __instance : null));
		}
	}

	[HarmonyPatch(typeof(Thrower), "MelonShoot")]
	private static class Thrower_MelonShoot_MagicFlowerBlock
	{
		private static bool Prefix(Thrower __instance)
		{
			return !IsMagicFlower((CabbageCannon)(object)((__instance is CabbageCannon) ? __instance : null));
		}
	}

	[HarmonyPatch(typeof(CabbageCannon), "ThrowerSearchZombie")]
	private static class CabbageCannon_ThrowerSearchZombie_MagicFlower
	{
		private static bool Prefix(CabbageCannon __instance, ref Zombie __result)
		{
			if (!IsMagicFlower(__instance))
			{
				return true;
			}
			__result = FindNearestZombieInRow(__instance);
			return false;
		}
	}

	private static readonly System.Collections.Generic.Dictionary<IntPtr, float> LastAnimShootTime = new System.Collections.Generic.Dictionary<IntPtr, float>();

	internal static Zombie FindNearestZombieInRow(CabbageCannon plant)
	{
		if ((UnityEngine.Object)(object)((plant != null) ? ((Entity)plant).board : null) == null || ((Entity)plant).axis == null)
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
			if (!((UnityEngine.Object)(object)item == null) && !(((Entity)item).axis == null) && item.theZombieRow == ((Plant)plant).thePlantRow && Thrower.ThrowSearchZombie(item) && !(((Entity)item).axis.position.x <= ((Entity)plant).axis.position.x))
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

	internal static Bullet FireOneMortarBullet(CabbageCannon plant)
	{
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		if (((Plant)plant).shoot == null)
		{
			Core.PluginLogger?.LogWarning("[MagicFlower] shoot 为空，无法发射；请检查预制体发射点命名。");
			return null;
		}
		Zombie val = FindNearestZombieInRow(plant);
		if ((UnityEngine.Object)(object)val == null || ((Entity)val).axis == null)
		{
			return null;
		}
		Vector3 position = ((Plant)plant).shoot.position;
		float num = position.x + UnityEngine.Random.Range(-0.3f, 0.3f);
		float num2 = position.y + UnityEngine.Random.Range(-0.3f, 0.3f);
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
		Vector2 colliderPosition = val.ColliderPosition;
		Bullet val2 = CreateBullet.Instance.SetBullet(num, num2, val.theZombieRow, Core.BulletTypeId, (BulletMoveWay)8, false);
		if ((UnityEngine.Object)(object)val2 != null)
		{
			ApplyProjectileVelocity(val2, startPos, targetVelocity, colliderPosition, flightTime);
			val2.targetPlant = null;
			val2.targetZombie = val;
		}
		if ((UnityEngine.Object)(object)val2 == null)
		{
			return null;
		}
		val2.Damage = ((Plant)plant).attackDamage;
		val2.fromType = ((Plant)plant).thePlantType;
		return val2;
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

	private static bool IsMagicFlower(CabbageCannon plant)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)plant != null)
		{
			return (int)((Plant)plant).thePlantType == 5185;
		}
		return false;
	}

	private static bool TryConsumeAnimShootWindow(CabbageCannon plant)
	{
		float time = Time.time;
		float num = Mathf.Max(0.5f, 1.2750001f);
		if (LastAnimShootTime.TryGetValue(((Il2CppObjectBase)(object)plant).Pointer, out var value) && time - value < num)
		{
			return false;
		}
		LastAnimShootTime[((Il2CppObjectBase)(object)plant).Pointer] = time;
		return true;
	}
}
