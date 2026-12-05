using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using Il2CppSystem;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace UltimateWinterMelonCannon.BepInEx;

[HarmonyPatch(typeof(Bullet_cannon))]
public static class Bullet_cannonPatch
{
	[HarmonyPrefix]
	[HarmonyPatch("HitLand")]
	public static bool PreHitLand(Bullet_cannon __instance)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		if ((int)((Bullet)__instance).theBulletType == UltimateWinterMelonCannon.BulletId)
		{
			global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(200, new Vector3(((Bullet)__instance).cannonPos.x, ((Bullet)__instance).cannonPos.y), ((Bullet)__instance).theBulletRow, true);
			Vector3 position = ((Component)(object)__instance).transform.position;
			_ = (LayerMask)((Bullet)__instance).zombieLayer.m_Mask;
			foreach (Collider2D item in Physics2D.OverlapCircleAll(new Vector2(position.x, position.y), 3f))
			{
				if ((object)item != null && item.gameObject.TryGetComponent<Zombie>(out var component) && !component.isMindControlled)
				{
					component.TakeDamage(DmgType.IceAll, ((Bullet)__instance).Damage * ((!Lawnf.TravelUltimate((UltiBuff)14)) ? 1 : 3), (PlantType)(-1));
					component.SetFreeze(10f, 0);
					component.AddfreezeLevel(400, 0);
					component.SetCold(30f, 0, false);
					if (Lawnf.TravelAdvanced((AdvBuff)UltimateWinterMelonCannon.Buff1))
					{
						component.TakeDamage(DmgType.IceAll, (int)(0.05 * (double)(component.theHealth + component.theFirstArmorHealth + component.theSecondArmorHealth)), (PlantType)(-1));
					}
				}
			}
			GameAPP.PlaySound(UnityEngine.Random.RandomRangeInt(104, 106), 0.5f, 1f);
			if (Lawnf.TravelAdvanced((AdvBuff)UltimateWinterMelonCannon.Buff2))
			{
				Board.Instance.boardAction.SetDoom(Mouse.Instance.GetColumnFromX(((Component)(object)__instance).transform.position.x), ((Bullet)__instance).theBulletRow, false, default(Vector2), 3600, DoomCompat.Effects(true, null), true, (PlantType)(-1), (ParticleType)(25));
			}
			((Bullet)__instance).Die();
			return false;
		}
		return true;
	}
}
