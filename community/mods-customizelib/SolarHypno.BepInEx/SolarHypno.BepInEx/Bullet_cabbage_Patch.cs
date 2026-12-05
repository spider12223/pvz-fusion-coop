using Il2Cpp;
using MelonLoader;
using CustomizeLib.MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace SolarHypno.BepInEx;

[HarmonyPatch(typeof(Bullet_cabbage))]
public static class Bullet_cabbage_Patch
{
	[HarmonyPatch("HitZombie")]
	[HarmonyPrefix]
	public static bool Prefix(Bullet_cabbage __instance, ref Zombie zombie)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)__instance != (Object)null && (Object)(object)zombie != (Object)null && (((Bullet)__instance).theBulletType == SolarHypno.BulletID || ((Bullet)__instance).theBulletType == SolarHypno.BulletSkinID))
		{
			long num = zombie.theHealth + zombie.theFirstArmorHealth + zombie.theSecondArmorHealth;
			long num2 = zombie.theMaxHealth + zombie.theFirstArmorMaxHealth + zombie.theSecondArmorMaxHealth;
			if (num < num2 / 2 && Random.Range(1, 100) <= Random.Range(1, 25))
			{
				zombie.SetMindControl(0);
			}
			PlantExtensions.TakeDamage(zombie, (DmgType)0, ((Bullet)__instance).Damage, (PlantType)(-1), false);
			((Bullet)__instance).PlaySound(zombie);
			CreateItem.Instance.SetCoin(0, 0, 13, 0, ((Component)__instance).transform.position, false);
			SolarHypno solarHypno = default;
			if ((Object)(object)((Bullet)__instance).from != (Object)null && ((Component)((Bullet)__instance).from).TryGetComponent<SolarHypno>(out solarHypno) && (Object)(object)solarHypno != (Object)null)
			{
				if (((Object)((Bullet)__instance).from).name.Contains("Skin"))
				{
					UltimateJumpSun component = Object.Instantiate<GameObject>(SolarHypno.SmallSunSkin, ((Component)__instance).transform.position + new Vector3(0f, 0.5f, 0f), Quaternion.identity, ((Component)((Entity)((Bullet)__instance).from).board).transform).GetComponent<UltimateJumpSun>();
					component.damage = ((Bullet)__instance).Damage * 2;
				}
				else
				{
					UltimateJumpSun component2 = Object.Instantiate<GameObject>(SolarHypno.SmallSun, ((Component)__instance).transform.position + new Vector3(0f, 0.5f, 0f), Quaternion.identity, ((Component)((Entity)((Bullet)__instance).from).board).transform).GetComponent<UltimateJumpSun>();
					component2.damage = ((Bullet)__instance).Damage * 2;
				}
			}
			((Bullet)__instance).Die();
			return false;
		}
		return true;
	}

	[HarmonyPatch("HitLand")]
	[HarmonyPrefix]
	public static bool PreHitLand(Bullet_cabbage __instance)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)__instance != (Object)null && (((Bullet)__instance).theBulletType == SolarHypno.BulletID || ((Bullet)__instance).theBulletType == SolarHypno.BulletSkinID))
		{
			CreateItem.Instance.SetCoin(0, 0, 13, 0, ((Component)__instance).transform.position, false);
			GameAPP.PlaySound(Random.Range(0, 3), 0.5f, 1f);
			((Bullet)__instance).Die();
			return false;
		}
		return true;
	}
}
