using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace IceMelonCannon.BepInEx;

[HarmonyPatch(typeof(Bullet_cannon))]
public static class CannonBulletPatch
{
	[HarmonyPrefix]
	[HarmonyPatch("HitLand")]
	public static bool PostHitLand(Bullet_cannon __instance)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)((Bullet)__instance).theBulletType == IceMelonCannon.BulletId)
		{
			global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(56, new Vector3(((Bullet)__instance).cannonPos.x, ((Bullet)__instance).cannonPos.y), ((Bullet)__instance).theBulletRow, true);
			Vector3 position = ((Component)(object)__instance).transform.position;
			_ = (LayerMask)((Bullet)__instance).zombieLayer.m_Mask;
			foreach (Collider2D item in Physics2D.OverlapCircleAll(new Vector2(position.x, position.y), 1.5f))
			{
				if ((object)item != null && item.gameObject.TryGetComponent<Zombie>(out var component) && !component.isMindControlled)
				{
					component.TakeDamage(DmgType.IceAll, ((Bullet)__instance).Damage, (PlantType)(-1));
					component.AddfreezeLevel(50, 0);
					component.SetCold(15f, 0, false);
				}
			}
			GameAPP.PlaySound(Random.RandomRangeInt(104, 106), 0.5f, 1f);
			((Bullet)__instance).Die();
			return false;
		}
		return true;
	}
}
