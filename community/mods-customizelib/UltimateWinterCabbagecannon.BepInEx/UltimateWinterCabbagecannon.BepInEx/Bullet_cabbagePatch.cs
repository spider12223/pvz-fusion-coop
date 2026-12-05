using Il2Cpp;
using MelonLoader;
using Object = UnityEngine.Object;
using Math = System.Math;
using Random = UnityEngine.Random;
using Exception = System.Exception;
using Type = System.Type;
using String = System.String;
using System;
using CustomizeLib.MelonLoader;
using HarmonyLib;
using Il2CppSystem;
using UnityEngine;

namespace UltimateWinterCabbagecannon.BepInEx;

[HarmonyPatch(typeof(Bullet_cabbage))]
public static class Bullet_cabbagePatch
{
	[HarmonyPatch("HitZombie")]
	[HarmonyPrefix]
	public static bool PreZombie(Bullet_cabbage __instance, ref Zombie zombie)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		if (((Bullet)__instance).theBulletType == UltimateWinterCabbagecannon.BulletID)
		{
			if ((Object)(object)zombie != (Object)null)
			{
				BombCherry item = CoreTools.CreateCherryExplode(((Vector2)(((Component)__instance).transform.position)), ((Bullet)__instance).theBulletRow, UltimateWinterCabbagecannon.BombID, 1800, (PlantType)(-1), (System.Action<Zombie>)null, false, false, 40, 0.2f, 1f).Item1;
				int damage = ((Bullet)__instance).Damage;
				if (Lawnf.TravelUltimate((UltiBuff)14))
				{
					damage *= 4;
				}
				item.damageToZombie = damage;
				item.bombRow = ((Bullet)__instance).theBulletRow;
				item.bombType = (CherryBombType)4;
				item.range = 1f;
				item.fromType = ((Bullet)__instance).fromType;
				item.maxRow = 1;
				System.Action<Zombie> action = (Zombie z) =>
				{
					//IL_0068: Unknown result type (might be due to invalid IL or missing references)
					//IL_0045: Unknown result type (might be due to invalid IL or missing references)
					z.SetCold(10f, 0, false);
					z.AddfreezeLevel(25, 0);
					if (ZombieExtensions.GetAttrTimers(z).freezeTimer > 0f)
					{
						PlantExtensions.TakeDamage(z, (DmgType)1, damage * 4, ((Bullet)__instance).fromType, false);
					}
					else
					{
						PlantExtensions.TakeDamage(z, (DmgType)1, damage, ((Bullet)__instance).fromType, false);
					}
				};
				item.zombieAction = ((System.Action<Zombie>)(action));
				GameExtensions.Explode(item);
				((Bullet)__instance).Die();
			}
			return false;
		}
		return true;
	}

	[HarmonyPatch("HitLand")]
	[HarmonyPrefix]
	public static bool PreLand(Bullet_cabbage __instance)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		if (((Bullet)__instance).theBulletType == UltimateWinterCabbagecannon.BulletID)
		{
			BombCherry item = CoreTools.CreateCherryExplode(((Vector2)(((Component)__instance).transform.position)), ((Bullet)__instance).theBulletRow, UltimateWinterCabbagecannon.BombID, 1800, (PlantType)(-1), (System.Action<Zombie>)null, false, false, 40, 0.2f, 1f).Item1;
			int damage = ((Bullet)__instance).Damage;
			if (Lawnf.TravelUltimate((UltiBuff)14))
			{
				damage *= 4;
			}
			item.damageToZombie = damage;
			item.bombRow = ((Bullet)__instance).theBulletRow;
			item.bombType = (CherryBombType)3;
			item.range = 1f;
			item.fromType = ((Bullet)__instance).fromType;
			item.maxRow = 1;
			System.Action<Zombie> action = (Zombie z) =>
			{
				//IL_0065: Unknown result type (might be due to invalid IL or missing references)
				//IL_0044: Unknown result type (might be due to invalid IL or missing references)
				z.SetCold(10f, 0, false);
				z.AddfreezeLevel(25, 0);
				if (ZombieExtensions.GetAttrTimers(z).freezeTimer > 0f)
				{
					PlantExtensions.TakeDamage(z, (DmgType)1, damage * 4, ((Bullet)__instance).fromType, false);
				}
				else
				{
					PlantExtensions.TakeDamage(z, (DmgType)1, damage, ((Bullet)__instance).fromType, false);
				}
			};
			item.zombieAction = ((System.Action<Zombie>)(action));
			GameExtensions.Explode(item);
			((Bullet)__instance).Die();
			return false;
		}
		return true;
	}
}
