using Il2Cpp;
using MelonLoader;
using CustomizeLib.MelonLoader;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace GarlicSuperGatling.BepInEx;

[HarmonyPatch(typeof(Bullet_firePea_garlic))]
public static class Bullet_firePea_garlicPatch
{
	[HarmonyPatch("HitZombie")]
	[HarmonyPrefix]
	public static bool PreHitZombie(Bullet_firePea_garlic __instance, ref Zombie zombie)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		if (((Bullet)__instance).fromType == ((ID)(GarlicSuperGatling.PlantID)))
		{
			GameAPP.PlaySound(Random.Range(59, 61), 0.5f, 1f);
			zombie.AddToxin(1);
			ParticleManager.Instance.SetParticle((ParticleType)33, (Vector2)((Component)__instance).transform.position, zombie.theZombieRow, true, 0f);
			((Bullet)__instance).FireZombie(zombie, false);
			zombie.AddPoisonLevel();
			zombie.SetPoison(10f);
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
				ParticleManager.Instance.SetParticle((ParticleType)(int)GarlicSuperGatling.ParticleID, (Vector2)((Component)__instance).transform.position, 11, true, 0f);
				zombie.SetToxin(0);
			}
			if (((Bullet)__instance).theBulletType == ((ID)(Bullet_garlicPea_fire_super.BulletID)))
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
			}
			PoisonMiasma.SetMiasma(((Vector2)(((Component)((Entity)zombie).axis).transform.position)), ((Bullet)__instance).Damage, zombie.theZombieRow, ((Bullet)__instance).board);
			((Bullet)__instance).Die();
			return false;
		}
		return true;
	}
}
