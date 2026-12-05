using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace OlivionLunarCabbage.BepInEx;

[HarmonyPatch(typeof(Bullet_lunarCabbage), "HitZombie")]
public static class BulletLunarCabbageHitZombiePatch
{
	[HarmonyPrefix]
	public static bool Prefix(Bullet_lunarCabbage __instance, Zombie zombie)
	{
		if ((Object)(object)__instance == null || (Object)(object)zombie == null || ((Component)(object)zombie).gameObject == null)
		{
			return true;
		}
		int damage = ((Bullet)__instance).Damage;
		if (damage >= 3000 && damage <= 8000)
		{
			return zombie.theZombieRow != ((Bullet)__instance).theBulletRow;
		}
		return true;
	}
}
