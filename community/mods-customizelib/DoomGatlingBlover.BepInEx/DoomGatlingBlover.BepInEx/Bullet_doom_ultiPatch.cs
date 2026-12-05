using Il2Cpp;
using MelonLoader;
using CustomizeLib.MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace DoomGatlingBlover.BepInEx;

[HarmonyPatch(typeof(Bullet_doom_ulti))]
public static class Bullet_doom_ultiPatch
{
	[HarmonyPatch("HitZombie")]
	[HarmonyPrefix]
	public static void PreHitZombie(Bullet_doom_ulti __instance, ref Zombie zombie)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (Lawnf.TravelAdvanced(((BuffID)(UltimateDoomGatlingBlover.BuffID))) && ((Bullet)__instance).fromType == UltimateDoomGatlingBlover.PlantID)
		{
			DoomBomb doomBomb = DoomBomb.TryAddBomb(zombie);
			if (!((Object)(object)doomBomb == (Object)null))
			{
				doomBomb.AddDamage(((Bullet)__instance).Damage);
				doomBomb.SmallBomb();
			}
		}
	}
}
