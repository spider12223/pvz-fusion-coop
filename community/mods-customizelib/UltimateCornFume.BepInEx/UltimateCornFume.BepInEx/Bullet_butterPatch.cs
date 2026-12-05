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
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using UnityEngine;

namespace UltimateCornFume.BepInEx;

[HarmonyPatch(typeof(Bullet_butter))]
public static class Bullet_butterPatch
{
	[HarmonyPatch("HitZombie")]
	[HarmonyPrefix]
	public static bool PreHitZombie(Bullet __instance, ref Zombie zombie)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		if (__instance.theBulletType == ((ID)(UltimateCornFume.BulletID)))
		{
			GameAPP.PlaySound(100, 0.5f, 1f);
			ParticleManager.Instance.SetParticle((ParticleType)44, (Vector2)((Component)__instance).transform.position, zombie.theZombieRow, true);
			PlantExtensions.TakeDamage(zombie, (DmgType)4, __instance.Damage, __instance.fromType, false);
			zombie.Buttered(4f, true);
			__instance.hitCount = int.MinValue;
			__instance.velocity = new Vector2(0.5f, 0f);
			return false;
		}
		return true;
	}

	[HarmonyPatch("HitLand")]
	[HarmonyPrefix]
	public static bool PreHitLand(Bullet __instance)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		if (__instance.theBulletType == ((ID)(UltimateCornFume.BulletID)))
		{
			GameObject val = Resources.Load<GameObject>("items/littlesquash/LittleSquash_butter");
			if ((Object)(object)val == (Object)null)
			{
				return false;
			}
			LittleSquash littleSquash = Object.Instantiate<GameObject>(val, ((Component)__instance).transform.position, Quaternion.identity, ((Component)__instance.board).transform).GetComponent<LittleSquash>();
			if ((Object)(object)littleSquash != (Object)null)
			{
				littleSquash.theDamage = 300;
				littleSquash.theRow = __instance.theBulletRow;
				littleSquash.thePlantType = __instance.fromType;
				System.Action<int, int> action = (int row, int damage) =>
				{
					//IL_000c: Unknown result type (might be due to invalid IL or missing references)
					//IL_0011: Unknown result type (might be due to invalid IL or missing references)
					//IL_0016: Unknown result type (might be due to invalid IL or missing references)
					//IL_0017: Unknown result type (might be due to invalid IL or missing references)
					//IL_0060: Unknown result type (might be due to invalid IL or missing references)
					//IL_00af: Unknown result type (might be due to invalid IL or missing references)
					Vector2 val2 = ((Vector2)(littleSquash.axis.position));
					Collider2D[] array = ((Il2CppArrayBase<Collider2D>)((Il2CppArrayBase<Collider2D>)(object)Physics2D.OverlapCircleAll(val2, 1f, LayerMask.GetMask(new string[1] { "Zombie" }))));
					Collider2D[] array2 = array;
					Zombie val4 = default;
					foreach (Collider2D val3 in array2)
					{
						if (((Component)val3).TryGetComponent<Zombie>(out val4) && Lawnf.InLandStatus(val4.theStatus) && val4.theZombieRow == row)
						{
							val4.Buttered(4f, true);
							if (CoreTools.TravelAdvanced("滑滑梯") && ZombieExtensions.GetAttrTimers(val4).butterTimer <= 0f && !TypeMgr.IsDriverZombie(val4.theZombieType))
							{
								val4.butterSpeed = 0f;
								ZombieExtensions.GetAttrTimers(val4).butterTimer = 1f;
							}
						}
					}
				};
				littleSquash.crashAction = (Il2CppSystem.Action<int, int>)action;
				GameAPP.PlaySound(22, 0.5f, 1f);
			}
			__instance.Die();
			return false;
		}
		return true;
	}
}
