using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace HeliosCattailLour.BepInEx;

[HarmonyPatch(typeof(LourFly))]
public static class LourFlyPatch
{
	[HarmonyPatch("ShootUpdate")]
	[HarmonyPrefix]
	public static bool PreShootUpdate(LourFly __instance)
	{
		try
		{
			if (!__instance.TryGetComponent<HeliosCattailLour_fly>(out var _))
			{
				return true;
			}
			__instance.timer -= Time.deltaTime;
			if (__instance.timer < 0f && (UnityEngine.Object)(object)__instance.lour != null)
			{
				__instance.timer = UnityEngine.Random.Range(0.95f, 1.05f) * 0.1f;
				if (__instance.shootPos != null)
				{
					Vector3 position = __instance.shootPos.position;
					int num = ((!Lawnf.TravelAdvanced((AdvBuff)34)) ? 1 : 3);
					Bullet val = CreateBullet.Instance.SetBullet(position.x, position.y, __instance.theRow, (BulletType)904, (BulletMoveWay)11, false);
					if ((UnityEngine.Object)(object)val != null)
					{
						((Component)(object)val).GetComponent<Bullet_lourCactus>().lour = __instance.lour;
						((Component)(object)val).GetComponent<Rigidbody2D>().velocity = new Vector2(-1f, 1f);
						val.Damage = ((Plant)__instance.lour).attackDamage * num;
					}
					Bullet val2 = CreateBullet.Instance.SetBullet(position.x, position.y, __instance.theRow, (BulletType)904, (BulletMoveWay)11, false);
					if ((UnityEngine.Object)(object)val2 != null)
					{
						((Component)(object)val2).GetComponent<Bullet_lourCactus>().lour = __instance.lour;
						((Component)(object)val2).GetComponent<Rigidbody2D>().velocity = new Vector2(-1f, -1f);
						val2.Damage = ((Plant)__instance.lour).attackDamage * num;
					}
					Bullet val3 = CreateBullet.Instance.SetBullet(position.x, position.y, __instance.theRow, (BulletType)904, (BulletMoveWay)11, false);
					if ((UnityEngine.Object)(object)val3 != null)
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
				UnityEngine.Object.Destroy(__instance.gameObject);
			}
			return false;
		}
		catch (Exception ex)
		{
			Debug.LogError("HeliosCattailLour: Error in LourFlyPatch.PreShootUpdate: " + ex.Message);
			Debug.LogError("HeliosCattailLour: Stack trace: " + ex.StackTrace);
			return true;
		}
	}
}
