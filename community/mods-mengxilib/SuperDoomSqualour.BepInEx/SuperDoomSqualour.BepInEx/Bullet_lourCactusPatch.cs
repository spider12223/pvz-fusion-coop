using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using MengxiLib.MelonLoader;
using Unity.VisualScripting;
using UnityEngine;

namespace SuperDoomSqualour.BepInEx;

[HarmonyPatch(typeof(Bullet_lourCactus))]
public static class Bullet_lourCactusPatch
{
	[HarmonyPrefix]
	[HarmonyPatch("HitZombie")]
	public static bool PreHitZombie(Bullet_lourCactus __instance, ref Zombie zombie)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)((Bullet)__instance).theBulletType != 904 || ((Component)(object)zombie).gameObject.IsDestroyed() || zombie.isMindControlled)
		{
			return true;
		}
		bool beforeDying = zombie.beforeDying;
		bool flag = (float)zombie.theHealth <= 0f;
		bool flag2 = false;
		if (Random.Range(0, 10) == 0 || Lawnf.TravelAdvanced((AdvBuff)SuperDoomSqualour.Buff))
		{
			zombie.TakeDamage(DmgType.Normal, ((Bullet)__instance).Damage, (PlantType)(-1), fix: true);
			zombie.SetMindControl(0);
			zombie.isDoom = true;
			zombie.doomWithPit = false;
			zombie.UpdateColor((Zombie.ZombieColor)4);
			if (!zombie.isMindControlled)
			{
				zombie.Die(0);
			}
			flag2 = true;
		}
		else
		{
			zombie.TakeDamage(DmgType.NormalAll, ((Bullet)__instance).Damage, (PlantType)(-1), fix: true);
			zombie.isDoom = true;
			zombie.doomWithPit = false;
			zombie.UpdateColor((Zombie.ZombieColor)4);
		}
		((Bullet)__instance).PlaySound(zombie);
		try
		{
			if (__instance.lour != null && (object)((Component)(object)__instance.lour).gameObject != null && !((Component)(object)__instance.lour).gameObject.IsDestroyed() && ((Component)(object)__instance.lour).gameObject.TryGetComponent<SuperHypnoDoomCattailLour>(out var component) && (((!beforeDying && zombie.beforeDying) || ((float)zombie.theHealth <= 0f && !flag && !zombie.beforeDying)) | flag2))
			{
				component.Supply();
			}
		}
		catch
		{
		}
		return false;
	}
}
