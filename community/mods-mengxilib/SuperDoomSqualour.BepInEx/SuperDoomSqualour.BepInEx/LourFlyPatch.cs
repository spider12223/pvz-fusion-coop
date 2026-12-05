using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace SuperDoomSqualour.BepInEx;

[HarmonyPatch(typeof(LourFly))]
public static class LourFlyPatch
{
	[HarmonyPatch("ShootUpdate")]
	[HarmonyPrefix]
	public static bool PreShootUpdate(LourFly __instance)
	{
		if (!__instance.TryGetComponent<SuperHypnoDoomCattailLour_fly>(out var _))
		{
			return true;
		}
		__instance.timer -= Time.deltaTime;
		if (__instance.timer < 0f && __instance.lour != null)
		{
			__instance.timer = Random.Range(0.95f, 1.05f) * 0.1f;
			if ((object)__instance.shootPos != null)
			{
				Vector3 position = __instance.shootPos.position;
				int num = ((!Lawnf.TravelAdvanced((AdvBuff)34)) ? 1 : 3);
				Bullet val = CreateBullet.Instance.SetBullet(position.x, position.y, __instance.theRow, (BulletType)904, (BulletMoveWay)11, false);
				if ((Object)(object)val != null)
				{
					((Component)(object)val).GetComponent<Bullet_lourCactus>().lour = __instance.lour;
					((Component)(object)val).GetComponent<Rigidbody2D>().velocity = new Vector2(-1f, 1f);
					val.Damage = ((Plant)__instance.lour).attackDamage * num;
				}
				Bullet val2 = CreateBullet.Instance.SetBullet(position.x, position.y, __instance.theRow, (BulletType)904, (BulletMoveWay)11, false);
				if ((Object)(object)val2 != null)
				{
					((Component)(object)val2).GetComponent<Bullet_lourCactus>().lour = __instance.lour;
					((Component)(object)val2).GetComponent<Rigidbody2D>().velocity = new Vector2(-1f, -1f);
					val2.Damage = ((Plant)__instance.lour).attackDamage * num;
				}
				Bullet val3 = CreateBullet.Instance.SetBullet(position.x, position.y, __instance.theRow, (BulletType)904, (BulletMoveWay)11, false);
				if ((Object)(object)val3 != null)
				{
					((Component)(object)val3).GetComponent<Bullet_lourCactus>().lour = __instance.lour;
					((Component)(object)val3).GetComponent<Rigidbody2D>().velocity = new Vector2(1.4f, 0f);
					val3.Damage = ((Plant)__instance.lour).attackDamage * num;
				}
				__instance.shootCount += 3;
			}
		}
		if (__instance.shootCount >= 60)
		{
			Object.Destroy(__instance.gameObject);
		}
		return false;
	}
}
