using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace UltimateFireHypno.BepInEx;

[HarmonyPatch]
internal static class Bullet_firepuffLoveHitPatch
{
	[HarmonyPatch(typeof(Bullet_puffLove), "HitZombie")]
	private static class HitZombiePatch
	{
		[HarmonyPrefix]
		private static bool Prefix(Bullet_puffLove __instance, Zombie zombie)
		{
			if (!IsOurBullet((Bullet)(object)__instance))
			{
				return true;
			}
			UltimateFireHypnoBulletUtil.HandleHitZombie(__instance, zombie);
			return false;
		}
	}

	[HarmonyPatch(typeof(Bullet_puffLove), "HitLand")]
	private static class HitLandPatch
	{
		[HarmonyPrefix]
		private static bool Prefix(Bullet_puffLove __instance)
		{
			if (!IsOurBullet((Bullet)(object)__instance))
			{
				return true;
			}
			UltimateFireHypnoBulletUtil.HandleHitLand(__instance);
			return false;
		}
	}

	[HarmonyPatch(typeof(Bullet), "Die")]
	private static class DiePatch
	{
		[HarmonyPrefix]
		private static bool Prefix(Bullet __instance)
		{
			if (!IsOurBullet(__instance))
			{
				return true;
			}
			ClearHitSet(__instance);
			return true;
		}
	}

	private static readonly Dictionary<IntPtr, HashSet<IntPtr>> HitZombiesByBullet = new Dictionary<IntPtr, HashSet<IntPtr>>();

	private static bool IsOurBullet(Bullet bullet)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)bullet != null)
		{
			return (int)bullet.theBulletType == 51901;
		}
		return false;
	}

	internal static HashSet<IntPtr> GetHitSet(Bullet bullet)
	{
		IntPtr pointer = ((Il2CppObjectBase)(object)bullet).Pointer;
		if (!HitZombiesByBullet.TryGetValue(pointer, out var value))
		{
			value = new HashSet<IntPtr>();
			HitZombiesByBullet[pointer] = value;
		}
		return value;
	}

	internal static void ClearHitSet(Bullet bullet)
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

	internal static void PreparePierceBullet(Bullet bullet)
	{
		if ((UnityEngine.Object)(object)bullet == null)
		{
			return;
		}
		try
		{
			bullet.hitCount = 0;
			bullet.maxHitCount = int.MaxValue;
		}
		catch
		{
		}
	}
}
