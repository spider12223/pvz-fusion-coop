using Il2Cpp;
using MelonLoader;
using CustomizeLib.MelonLoader;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace GarlicSuperGatling.BepInEx;

[HarmonyPatch(typeof(Bullet_pea_garlic))]
public static class Bullet_pea_garlicPatch
{
	[HarmonyPatch("HitZombie")]
	[HarmonyPrefix]
	public static bool PreHitZombie(Bullet_pea_garlic __instance, ref Zombie zombie)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		if (((Bullet)__instance).fromType == ((ID)(GarlicSuperGatling.PlantID)))
		{
			((Bullet)__instance).PlaySound(zombie);
			zombie.AddToxin(1);
			InterfaceExtensions.TakeDamage(zombie, ((Bullet)__instance).Damage, (Bullet)(object)__instance, (DamageType)0, ((Bullet)__instance).fromType, false);
			zombie.AddPoisonLevel();
			bool flag = true;
			if (zombie.GetToxin() >= 5)
			{
				Zombie val = default;
				foreach (Collider2D item in (Il2CppArrayBase<Collider2D>)(object)Physics2D.OverlapCircleAll(((Vector2)(((Component)__instance).transform.position)), CoreTools.ColumnX, ((LayerMask)(((Bullet)__instance).zombieLayer))))
				{
					if (CoreTools.IsObjExist((Component)(object)item) && ((Component)item).TryGetComponent<Zombie>(out val) && CoreTools.IsObjExist((Component)(object)val))
					{
						InterfaceExtensions.TakeDamage(val, 300, (Bullet)(object)__instance, (DamageType)1, ((Bullet)__instance).fromType, false);
					}
				}
				PoisonMiasma.SetMiasma(((Vector2)(((Component)((Entity)zombie).axis).transform.position)), ((Bullet)__instance).Damage, zombie.theZombieRow, ((Bullet)__instance).board);
				zombie.SetToxin(0);
				ParticleManager.Instance.SetParticle((ParticleType)(int)GarlicSuperGatling.ParticleID, (Vector2)((Component)__instance).transform.position, 11, true, 0f);
				flag = false;
			}
			if (((Bullet)__instance).theBulletType == ((ID)(Bullet_garlicPea_super.BulletID)))
			{
				Zombie val2 = default;
				foreach (Collider2D item2 in (Il2CppArrayBase<Collider2D>)(object)Physics2D.OverlapCircleAll(((Vector2)(((Component)__instance).transform.position)), CoreTools.ColumnX, ((LayerMask)(((Bullet)__instance).zombieLayer))))
				{
					if (CoreTools.IsObjExist((Component)(object)item2) && ((Component)item2).TryGetComponent<Zombie>(out val2) && CoreTools.IsObjExist((Component)(object)val2))
					{
						InterfaceExtensions.TakeDamage(val2, 300, (Bullet)(object)__instance, (DamageType)1, ((Bullet)__instance).fromType, false);
					}
				}
				PoisonMiasma.SetMiasma(((Vector2)(((Component)((Entity)zombie).axis).transform.position)), ((Bullet)__instance).Damage, zombie.theZombieRow, ((Bullet)__instance).board);
				ParticleManager.Instance.SetParticle((ParticleType)(int)GarlicSuperGatling.ParticleID, (Vector2)((Component)__instance).transform.position, 11, true, 0f);
				flag = false;
			}
			if (flag && (Object)(object)zombie != (Object)null && (Object)(object)ParticleManager.Instance != (Object)null)
			{
				ParticleManager.Instance.SetParticle((ParticleType)57, ((Vector2)(((Component)__instance).transform.position)), zombie.theZombieRow, true, 0f);
			}
			if (((Entity)zombie).HasBuff((EffectType)4))
			{
				PoisonMiasma.SetMiasma(((Vector2)(((Component)((Entity)zombie).axis).transform.position)), ((Bullet)__instance).Damage, zombie.theZombieRow, ((Bullet)__instance).board);
			}
			((Bullet)__instance).Die();
			return false;
		}
		return true;
	}
}
