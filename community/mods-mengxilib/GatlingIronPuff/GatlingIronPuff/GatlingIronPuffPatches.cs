using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace GatlingIronPuff;

internal static class GatlingIronPuffPatches
{
	[HarmonyPatch(typeof(Bullet_firePea_super), "SetPenetrationTime")]
	private static class Bullet_firePea_super_SetPenetrationTime_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(Bullet_firePea_super __instance)
		{
			if (!IsOurBullet((Bullet)(object)__instance))
			{
				return true;
			}
			ClearHitSet((Bullet)(object)__instance);
			try
			{
				((Bullet)__instance).maxHitCount = ((!Lawnf.TravelAdvanced((AdvBuff)GatlingIronPuff.Buff2)) ? 1 : 5) + 1;
			}
			catch
			{
			}
			return false;
		}
	}

	[HarmonyPatch(typeof(Bullet_firePea_super), "HitZombie")]
	private static class Bullet_firePea_super_HitZombie_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(Bullet_firePea_super __instance, Zombie zombie)
		{
			if (!IsOurBullet((Bullet)(object)__instance))
			{
				return true;
			}
			try
			{
				ApplyIronPeaHit(__instance, zombie);
			}
			catch
			{
			}
			return false;
		}
	}

	[HarmonyPatch(typeof(Bullet), "Die")]
	private static class Bullet_Die_Patch
	{
		[HarmonyPostfix]
		private static void Postfix(Bullet __instance)
		{
			if (IsOurBullet(__instance))
			{
				ClearHitSet(__instance);
			}
		}
	}

	private static readonly Dictionary<IntPtr, HashSet<IntPtr>> HitZombiesByBullet = new Dictionary<IntPtr, HashSet<IntPtr>>();

	private static bool IsOurBullet(Bullet bullet)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)bullet != null)
		{
			return (int)bullet.theBulletType == GatlingIronPuff.BulletID;
		}
		return false;
	}

	private static HashSet<IntPtr> GetHitSet(Bullet bullet)
	{
		IntPtr pointer = ((Il2CppObjectBase)(object)bullet).Pointer;
		if (!HitZombiesByBullet.TryGetValue(pointer, out var value))
		{
			value = new HashSet<IntPtr>();
			HitZombiesByBullet[pointer] = value;
		}
		return value;
	}

	private static void ClearHitSet(Bullet bullet)
	{
		if ((UnityEngine.Object)(object)bullet == null)
		{
			return;
		}
		try
		{
			HitZombiesByBullet.Remove(((Il2CppObjectBase)(object)bullet).Pointer);
		}
		catch
		{
		}
	}

	private static IntPtr GetZombiePointer(Zombie zombie)
	{
		try
		{
			return ((Il2CppObjectBase)(object)zombie).Pointer;
		}
		catch
		{
			return IntPtr.Zero;
		}
	}

	private static bool IsValidTarget(Zombie zombie)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)zombie == null)
		{
			return false;
		}
		try
		{
			if (zombie.isMindControlled || zombie.beforeDying)
			{
				return false;
			}
			GameObject gameObject = ((Component)(object)zombie).gameObject;
			if (gameObject == null || !gameObject.activeInHierarchy)
			{
				return false;
			}
			if ((int)zombie.theZombieType != 54 && zombie.theHealth <= 0)
			{
				return false;
			}
		}
		catch
		{
			return false;
		}
		return true;
	}

	private static bool ShouldKnockBack(Zombie zombie)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		try
		{
			return (int)zombie.theZombieType != 54;
		}
		catch
		{
			return true;
		}
	}

	private static bool ShouldUpdateHealthText(Zombie zombie)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		try
		{
			return (int)zombie.theZombieType != 54;
		}
		catch
		{
			return true;
		}
	}

	private static void ApplyIronPeaDamage(Bullet bullet, Zombie zombie)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			((Entity)zombie).TakeDamage(bullet.Damage, (IDamageMaker)null, (DamageType)1, bullet.fromType, false);
			return;
		}
		catch
		{
		}
		try
		{
			((Entity)zombie).TakeDamage(bullet.Damage, (IDamageMaker)null, (DamageType)1, (PlantType)(-1), false);
		}
		catch
		{
		}
	}

	private static void ApplyIronPeaHit(Bullet_firePea_super bullet, Zombie zombie)
	{
		if (!IsValidTarget(zombie))
		{
			return;
		}
		IntPtr zombiePointer = GetZombiePointer(zombie);
		if (zombiePointer == IntPtr.Zero)
		{
			return;
		}
		HashSet<IntPtr> hitSet = GetHitSet((Bullet)(object)bullet);
		if (hitSet.Contains(zombiePointer))
		{
			return;
		}
		hitSet.Add(zombiePointer);
		ApplyIronPeaDamage((Bullet)(object)bullet, zombie);
		if (ShouldUpdateHealthText(zombie))
		{
			try
			{
				zombie.UpdateHealthText();
			}
			catch
			{
			}
		}
		if (ShouldKnockBack(zombie))
		{
			try
			{
				zombie.KnockBack(0.2f, (Zombie.KnockBackReason)2);
			}
			catch
			{
			}
		}
		try
		{
			global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(18, ((Component)(object)bullet).transform.position, ((Bullet)bullet).theBulletRow, true);
		}
		catch
		{
		}
	}
}
