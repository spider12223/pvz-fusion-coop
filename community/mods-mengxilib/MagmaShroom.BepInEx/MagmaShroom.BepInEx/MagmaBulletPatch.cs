using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace MagmaShroom.BepInEx;

[HarmonyPatch(typeof(Bullet_firePea_purple))]
public static class MagmaBulletPatch
{
	[HarmonyPostfix]
	[HarmonyPatch("HitZombie")]
	public static void PostHitZombie(Bullet_firePea_purple __instance, Zombie zombie)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		if ((int)((Bullet)__instance).theBulletType != 110 || ((Bullet)__instance).Damage != 60)
		{
			return;
		}
		try
		{
			if (zombie.GetAttrTimers().isJalaed)
			{
				bool flag = Random.Range(0, 2) == 0;
				int num = (flag ? (((Bullet)__instance).theBulletRow + 1) : (((Bullet)__instance).theBulletRow - 1));
				if (num >= 0 && num < Board.Instance.rowNum)
				{
					int num2 = (flag ? 5 : 4);
					Bullet val = CreateBullet.Instance.SetBullet(((Component)(object)__instance).transform.position.x, ((Component)(object)__instance).transform.position.y, num, (BulletType)110, (BulletMoveWay)num2, false);
					if ((Object)(object)val != null)
					{
						val.maxHitCount = int.MaxValue;
						val.Damage = 60;
					}
				}
			}
			foreach (Collider2D item in Physics2D.OverlapBoxAll(((Entity)zombie).axis.position, new Vector2(1f, 1f), 0f))
			{
				if (item != null && item.gameObject.TryGetComponent<Zombie>(out var component) && !component.isMindControlled && component.theZombieRow == ((Bullet)__instance).theBulletRow)
				{
					component.SetJalaed();
					component.isDoom = true;
					component.doomWithPit = false;
				}
			}
		}
		catch
		{
		}
	}
}
