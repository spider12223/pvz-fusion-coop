using Il2Cpp;
using MelonLoader;
using CustomizeLib.MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace PuffHypnoSuperGatling.BepInEx;

[HarmonyPatch(typeof(Bullet_firePea), "HitZombie")]
public class Bullet_firePea_Patch
{
	[HarmonyPrefix]
	public static bool Prefix(Bullet_firePea __instance, ref Zombie zombie)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Invalid comparison between Unknown and I4
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		if ((int)((Bullet)__instance).theBulletType == Bullet_puffHypnoPea_fire.BulletID)
		{
			if ((Object)(object)zombie == (Object)null)
			{
				return false;
			}
			bool beforeDying = zombie.beforeDying;
			long theHealth = zombie.theHealth;
			PlantExtensions.TakeDamage(zombie, (DmgType)0, ((Bullet)__instance).Damage, (PlantType)(-1), false);
			int num = Random.Range(59, 61);
			GameAPP.PlaySound(num, 0.5f, 1f);
			ParticleManager.Instance.SetParticle((ParticleType)33, (Vector2)((Component)__instance).transform.position, ((Bullet)__instance).theBulletRow, true);
			((Bullet)__instance).Die();
			if (ZombieExtensions.GetAttrTimers(zombie).freezeTimer > 0f)
			{
				zombie.Unfreezing();
			}
			if (ZombieExtensions.GetAttrTimers(zombie).coldTimer > 0f)
			{
				zombie.Warm();
			}
			if (CoreTools.TravelAdvanced("怒火攻心"))
			{
				zombie.SetJalaed();
			}
			if ((int)zombie.BoxType != 1 && ((!beforeDying && zombie.beforeDying) || (zombie.theHealth <= 0 && theHealth > 0 && !zombie.beforeDying)))
			{
				PeaShooterZ component = ((Component)CreateZombie.Instance.SetZombie(zombie.theZombieRow, (ZombieType)100, ((Component)((Entity)zombie).axis).transform.position.x, false)).GetComponent<PeaShooterZ>();
				if ((Object)(object)component != (Object)null)
				{
					long theHealth2 = ((Zombie)component).theHealth;
					long theMaxHealth = ((Zombie)component).theMaxHealth;
					component.hypnoPea = true;
					component.normalHead.SetActive(false);
					component.hypnoHead.SetActive(true);
					ParticleManager.Instance.SetParticle((ParticleType)99, ((Vector2)(((Component)((Entity)zombie).axis).transform.position)), zombie.theZombieRow, true, 0f);
					((Zombie)component).SetMindControl(0);
					((Zombie)component).BeSmall(0.7f);
					((Zombie)component).theHealth = theHealth2 / 2;
					((Zombie)component).theMaxHealth = theMaxHealth / 2;
					((Zombie)component).UpdateHealthText();
				}
			}
			return false;
		}
		return true;
	}
}
