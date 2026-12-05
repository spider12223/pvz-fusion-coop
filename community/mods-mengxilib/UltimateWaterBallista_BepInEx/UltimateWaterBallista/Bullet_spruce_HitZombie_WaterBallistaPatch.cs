using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace UltimateWaterBallista;

[HarmonyPatch(typeof(Bullet_spruce), "HitZombie")]
public static class Bullet_spruce_HitZombie_WaterBallistaPatch
{
	public static bool Prefix(Bullet_spruce __instance, ref Zombie zombie)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Invalid comparison between Unknown and I4
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Invalid comparison between Unknown and I4
		if ((Object)(object)__instance == null)
		{
			return true;
		}
		if ((Object)(object)zombie == null || zombie.isMindControlled)
		{
			return true;
		}
		bool flag = false;
		if ((Object)(object)((Bullet)__instance).from != null && (int)((Bullet)__instance).from.thePlantType == 5201)
		{
			flag = true;
		}
		if ((int)((Bullet)__instance).theBulletType == Bullet_UltimateWaterBallista.BulletId)
		{
			flag = true;
		}
		if (!flag)
		{
			return true;
		}
		Bullet_UltimateWaterBallista bullet_UltimateWaterBallista = ((Component)(object)__instance).gameObject.GetComponent<Bullet_UltimateWaterBallista>();
		if (bullet_UltimateWaterBallista == null)
		{
			bullet_UltimateWaterBallista = ((Component)(object)__instance).gameObject.AddComponent<Bullet_UltimateWaterBallista>();
		}
		bullet_UltimateWaterBallista.OnHitZombie(zombie);
		return true;
	}
}
