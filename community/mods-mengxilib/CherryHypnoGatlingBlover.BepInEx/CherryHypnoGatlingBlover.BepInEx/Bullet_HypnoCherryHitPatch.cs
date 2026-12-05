using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace CherryHypnoGatlingBlover.BepInEx;

internal static class Bullet_HypnoCherryHitPatch
{
	[HarmonyPatch(typeof(Bullet_superCherry), "HitZombie")]
	private static class HitZombiePatch
	{
		[HarmonyPrefix]
		private static void Prefix(Bullet_superCherry __instance)
		{
			if (IsOurBullet(__instance))
			{
				((Bullet)__instance).Damage = 300;
			}
		}

		[HarmonyPostfix]
		private static void Postfix(Bullet_superCherry __instance, Zombie zombie)
		{
			if (!IsOurBullet(__instance) || (Object)(object)zombie == null)
			{
				return;
			}
			try
			{
				Transform parent = ((GameAPP.board != null) ? GameAPP.board.transform : null);
				global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(37, (Vector3)zombie.ColliderPosition, zombie.theZombieRow, true).transform.SetParent(parent);
			}
			catch
			{
			}
			try
			{
				int num = (int)(zombie.theMaxHealth + zombie.theSecondArmorMaxHealth + zombie.theFirstArmorMaxHealth);
				if (num <= 0 || (double)(int)(zombie.theHealth + zombie.theSecondArmorHealth + zombie.theFirstArmorHealth) / (double)num > 0.4 || Random.Range(0, 100) >= 10)
				{
					return;
				}
				zombie.SetMindControl(0);
				if (Random.Range(0, 100) >= 10)
				{
					return;
				}
				Transform parent2 = ((GameAPP.board != null) ? GameAPP.board.transform : null);
				global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(99, (Vector3)zombie.ColliderPosition, zombie.theZombieRow, true).transform.SetParent(parent2);
				CreateZombie instance = CreateZombie.Instance;
				if (!((Object)(object)instance == null))
				{
					Zombie component = ((Component)(object)instance.SetZombie(zombie.theZombieRow, (ZombieType)203, zombie.ColliderPosition.x, false)).GetComponent<Zombie>();
					if ((Object)(object)component != null)
					{
						component.SetMindControl(0);
					}
					zombie.Die(0);
				}
			}
			catch
			{
			}
		}
	}

	private static bool IsOurBullet(Bullet_superCherry bullet)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((Object)(object)bullet != null)
		{
			return (int)((Bullet)bullet).theBulletType == CherryHypnoGatlingBlover.BulletID;
		}
		return false;
	}
}
