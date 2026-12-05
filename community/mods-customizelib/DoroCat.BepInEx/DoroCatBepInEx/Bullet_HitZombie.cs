using Il2Cpp;
using MelonLoader;
using CustomizeLib.MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace DoroCatBepInEx;

[HarmonyPatch(typeof(Bullet_cactus), "HitZombie")]
public class Bullet_HitZombie
{
	[HarmonyPrefix]
	public static bool Prefix(Bullet_cactus __instance, ref Zombie zombie)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected I4, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if ((int)((Bullet)__instance).theBulletType == Bullet_doroCat.BulletID)
		{
			int num = Random.Range(0, 3);
			int num2 = (int)zombie.theZombieType;
			bool flag = Core.ReadWhiteList(zombie);
			if ((num == 0) & flag)
			{
				((Component)zombie).transform.rotation = Quaternion.Euler(0f, 180f, 0f);
			}
			if (!flag)
			{
				PlantExtensions.TakeDamage(zombie, (DmgType)0, ((Bullet)__instance).Damage * 8, (PlantType)(-1), false);
			}
			else
			{
				PlantExtensions.TakeDamage(zombie, (DmgType)0, ((Bullet)__instance).Damage, (PlantType)(-1), false);
			}
			((Bullet)__instance).PlaySound(zombie);
			((Bullet)__instance).Die();
			return false;
		}
		return true;
	}
}
