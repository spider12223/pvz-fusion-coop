using Il2Cpp;
using MelonLoader;
using CustomizeLib.MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace DoomGatlingBlover.BepInEx;

[HarmonyPatch(typeof(Bullet_superCherry))]
public static class Bullet_superCherryPatch
{
	[HarmonyPatch("HitZombie")]
	[HarmonyPrefix]
	public static void Prefix(Bullet_superCherry __instance, ref Zombie zombie)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		if (!Lawnf.TravelAdvanced(((BuffID)(UltimateDoomGatlingBlover.BuffID))) || (int)((Bullet)__instance).fromType != 901)
		{
			return;
		}
		((Bullet)__instance).Damage = ((Bullet)__instance).Damage * 6;
		if (ZombieExtensions.GetAttrTimers(zombie).coldTimer > 0f)
		{
			if (zombie.freezeSpeed != 0f)
			{
				zombie.SetFreeze(1f, 0);
			}
			((Bullet)__instance).Damage = ((Bullet)__instance).Damage * 4;
		}
		if (ZombieExtensions.GetAttrTimers(zombie).isJalaed)
		{
			zombie.JalaedExplode(true, ((Bullet)__instance).Damage, false);
		}
		if (ZombieExtensions.GetAttrTimers(zombie).poisonTimer > 0f)
		{
			zombie.DamagedByPoison((float)((Bullet)__instance)._damage / 40f);
		}
		if (DoomBomb.HasBomb(zombie))
		{
			DoomBomb doomBomb = DoomBomb.TryAddBomb(zombie);
			if (!((Object)(object)doomBomb == (Object)null))
			{
				doomBomb.AddDamage(((Bullet)__instance).Damage * 5);
				doomBomb.SmallBomb();
			}
		}
	}
}
