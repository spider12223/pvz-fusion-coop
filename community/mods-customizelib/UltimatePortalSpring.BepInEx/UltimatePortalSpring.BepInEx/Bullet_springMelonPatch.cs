using Il2Cpp;
using MelonLoader;
using CustomizeLib.MelonLoader;
using CustomizeLib.MelonLoader.ExtensionData.Basic;
using HarmonyLib;
using UnityEngine;

namespace UltimatePortalSpring.BepInEx;

[HarmonyPatch(typeof(Bullet_springMelon))]
public static class Bullet_springMelonPatch
{
	[HarmonyPatch("HitZombie")]
	[HarmonyPrefix]
	public static bool PreHitZombie(Bullet_springMelon __instance, ref Zombie zombie)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		if (((Bullet)__instance).theBulletType == ((ID)(UltimatePortalSpring.BulletID)))
		{
			if (!ExtensionData.GetData<bool>((Component)(object)__instance, "UltimatePortalSpring_BulletDieByHole") || !PortalHole.IsPortalHoleInRange(((Component)__instance).transform.position, 1f))
			{
				PlantExtensions.TakeDamage(zombie, (DmgType)0, ((Bullet)__instance).Damage, ((Bullet)__instance).fromType, false);
				zombie.SetJalaed();
				Vector3 val = ((Entity)zombie).axis.position + new Vector3(0f, 0.5f, 0f);
				GameObject val2 = Object.Instantiate<GameObject>(UltimatePortalSpring.hole, val, Quaternion.identity, ((Component)((Bullet)__instance).board).transform);
				PortalHole portalHole = ((val2 != null) ? val2.GetComponent<PortalHole>() : null);
				if ((Object)(object)portalHole != (Object)null)
				{
					portalHole.timer = ExtensionData.GetData<float>((Component)(object)__instance, "UltimatePortalSpring_HoleTime");
				}
				ParticleManager.Instance.SetParticle((ParticleType)(int)(UltimatePortalSpring.BombID), (Vector2)(val), 11, true, 0f);
				((Bullet_melon)__instance).AttackOtherZombie(zombie, (MelonSputterType)5);
				GameAPP.PlaySound(40, 0.5f, 1f);
				((Bullet)__instance).Die();
			}
			return false;
		}
		return true;
	}

	[HarmonyPatch("HitLand")]
	[HarmonyPrefix]
	public static bool PreHitLand(Bullet_springMelon __instance)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		if (((Bullet)__instance).theBulletType == ((ID)(UltimatePortalSpring.BulletID)))
		{
			if (!ExtensionData.GetData<bool>((Component)(object)__instance, "UltimatePortalSpring_BulletDieByHole") || !PortalHole.IsPortalHoleInRange(((Component)__instance).transform.position, 1f))
			{
				Vector3 position = ((Component)__instance).transform.position;
				GameObject val = Object.Instantiate<GameObject>(UltimatePortalSpring.hole, position, Quaternion.identity, ((Component)((Bullet)__instance).board).transform);
				PortalHole portalHole = ((val != null) ? val.GetComponent<PortalHole>() : null);
				if ((Object)(object)portalHole != (Object)null)
				{
					portalHole.timer = ExtensionData.GetData<float>((Component)(object)__instance, "UltimatePortalSpring_HoleTime");
				}
				ParticleManager.Instance.SetParticle((ParticleType)(int)(UltimatePortalSpring.BombID), (Vector2)(position), 11, true, 0f);
				GameAPP.PlaySound(40, 0.5f, 1f);
				((Bullet)__instance).Die();
			}
			return false;
		}
		return true;
	}
}
