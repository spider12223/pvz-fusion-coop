using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace ZombiePeaShooter.BepInEx;

internal static class ZombiePeaShooterPatches
{
	[HarmonyPatch(typeof(Shooter), "AnimShoot")]
	internal static class Shooter_AnimShoot_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(Shooter __instance, ref Bullet __result)
		{
			if ((UnityEngine.Object)(object)__instance == null || ((Il2CppObjectBase)(object)__instance).Pointer == IntPtr.Zero)
			{
				return true;
			}
			PeaShooter val = (PeaShooter)(object)((__instance is PeaShooter) ? __instance : null);
			if ((UnityEngine.Object)(object)val == null || !IsOurPlant((Plant)(object)val))
			{
				return true;
			}
			__result = ZombiePeaShooterCombat.FireZombieHeadBullet(val);
			return false;
		}
	}

	[HarmonyPatch(typeof(PeaShooter), "Shoot1")]
	internal static class PeaShooter_Shoot1_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(PeaShooter __instance, ref Bullet __result)
		{
			if ((UnityEngine.Object)(object)__instance == null || ((Il2CppObjectBase)(object)__instance).Pointer == IntPtr.Zero)
			{
				return true;
			}
			if (!IsOurPlant((Plant)(object)__instance))
			{
				return true;
			}
			__result = ZombiePeaShooterCombat.FireZombieHeadBullet(__instance);
			return false;
		}
	}

	internal static class Plant_Update_SilenceImmune_Patch
	{
		public static void Postfix(Plant __instance)
		{
			if (IsOurPlant(__instance))
			{
				ZombiePeaShooterBehaviour.StripSilenceDebuffs(__instance);
			}
		}
	}

	private static bool IsOurPlant(Plant plant)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)plant == null || ((Il2CppObjectBase)(object)plant).Pointer == IntPtr.Zero)
		{
			return false;
		}
		try
		{
			_ = GameAPP.theGameStatus;
			return false;
		}
		catch
		{
			return false;
		}
	}
}
