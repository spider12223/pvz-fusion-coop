using Il2Cpp;
using MelonLoader;
using CustomizeLib.MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace MegaSuperGatling.BepInEx;

[HarmonyPatch(typeof(Bullet_iceSpark))]
public static class Bullet_iceSparkPatch
{
	[HarmonyPatch("HitZombie")]
	[HarmonyPrefix]
	public static bool PreHitZombie(Bullet_iceSpark __instance, ref Zombie zombie)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		if ((int)((Bullet)__instance).fromType == 1165)
		{
			((Bullet)__instance).maxHitCount = 3;
			if (CoreTools.TravelAdvanced("势如破竹"))
			{
				((Bullet)__instance).maxHitCount = int.MaxValue;
			}
			if (((Bullet)__instance).hitCount == 0)
			{
				zombie.SetFreeze(1f, 0);
			}
			zombie.AddfreezeLevel(10, 0);
			zombie.SetCold(10f, 0, false);
			int num = ((Bullet)__instance).Damage;
			if (((Entity)zombie).HasBuff((EffectType)2) || !((Entity)zombie).HasBuff((EffectType)0))
			{
				num *= 10;
			}
			ParticleManager.Instance.SetParticle((ParticleType)24, ((Vector2)(((Component)__instance).transform.position)), zombie.theZombieRow, true, 0f);
			PlantExtensions.TakeDamage(zombie, (DmgType)3, num, ((Bullet)__instance).fromType, false);
			((Bullet)__instance).PlaySound(zombie);
			return false;
		}
		return true;
	}
}
