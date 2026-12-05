using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace JalaFireGatling;

[HarmonyPatch]
public static class Patches
{
	[HarmonyPatch(typeof(SnowPeaShooter), "GetBulletType")]
	public static class SnowPeaShooterGetBulletTypePatch
	{
		public static bool Prefix(SnowPeaShooter __instance, ref BulletType __result)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Invalid comparison between Unknown and I4
			try
			{
				if ((int)((Plant)__instance).thePlantType != 5089)
				{
					return true;
				}
				__result = (BulletType)180;
				return false;
			}
			catch (Exception t)
			{
				Core instance = Core.Instance;
				if (instance != null)
				{
					ManualLogSource log = instance.Log;
					bool isEnabled = true;
					BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(53, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExErrorLogInterpolatedStringHandler.AppendLiteral("JalaFireGatling.SnowPeaShooterGetBulletTypePatch 错误: ");
						bepInExErrorLogInterpolatedStringHandler.AppendFormatted(t);
					}
					log.LogError(bepInExErrorLogInterpolatedStringHandler);
				}
				return true;
			}
		}
	}

	[HarmonyPatch(typeof(SnowPeaShooter), "Shoot1")]
	public static class SnowPeaShooterShoot1Patch
	{
		[HarmonyPostfix]
		public static void Postfix(SnowPeaShooter __instance, ref Bullet __result)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Invalid comparison between Unknown and I4
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Invalid comparison between Unknown and I4
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				if ((int)((Plant)__instance).thePlantType != 5089)
				{
					return;
				}
				JalaFireGatlingComponent component = ((Component)(object)__instance).gameObject.GetComponent<JalaFireGatlingComponent>();
				if (component == null)
				{
					return;
				}
				bool flag = component.HasBuffRage();
				bool flag2 = component.HasBuffStarFire();
				if (((UnityEngine.Object)(object)__result != null) & flag)
				{
					Bullet obj = __result;
					obj.Damage *= 2;
				}
				int damage;
				if ((UnityEngine.Object)(object)__result != null)
				{
					damage = __result.Damage;
				}
				else
				{
					damage = (flag ? 600 : 300);
				}
				BulletType val = (BulletType)((!((UnityEngine.Object)(object)__result != null)) ? 180 : ((int)__result.theBulletType));
				BulletMoveWay moveWay = (BulletMoveWay)(((int)val == 180) ? 3 : 0);
				component.StaggerMainBullets(__instance, 3, damage, val, moveWay);
				if (component.subShoot == null)
				{
					return;
				}
				CreateBullet instance = CreateBullet.Instance;
				if (!((UnityEngine.Object)(object)instance == null))
				{
					int damage2 = (flag ? 600 : 300);
					Bullet val2 = instance.SetBullet(component.subShoot.position.x, component.subShoot.position.y, ((Plant)__instance).thePlantRow, (BulletType)180, (BulletMoveWay)3, false);
					if ((UnityEngine.Object)(object)val2 != null)
					{
						val2.Damage = damage2;
						val2.fromType = ((Plant)__instance).thePlantType;
					}
					if (flag2)
					{
						component.StaggerOneSubBullet(__instance, damage2);
					}
				}
			}
			catch (Exception t)
			{
				Core instance2 = Core.Instance;
				if (instance2 != null)
				{
					ManualLogSource log = instance2.Log;
					bool isEnabled = true;
					BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(46, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExErrorLogInterpolatedStringHandler.AppendLiteral("JalaFireGatling.SnowPeaShooterShoot1Patch 错误: ");
						bepInExErrorLogInterpolatedStringHandler.AppendFormatted(t);
					}
					log.LogError(bepInExErrorLogInterpolatedStringHandler);
				}
			}
		}
	}

	[HarmonyPatch(typeof(Bullet_ultimateCattail), "HitZombie")]
	public static class BulletUltimateCattailHitZombiePatch
	{
		[HarmonyPostfix]
		public static void Postfix(Bullet_ultimateCattail __instance, Zombie zombie)
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Invalid comparison between Unknown and I4
			try
			{
				if ((UnityEngine.Object)(object)__instance == null || (UnityEngine.Object)(object)zombie == null || (int)((Bullet)__instance).fromType != 5089)
				{
					return;
				}
				BurningStatus burningStatus = ((Component)(object)zombie).gameObject.GetComponent<BurningStatus>();
				if (burningStatus == null)
				{
					burningStatus = ((Component)(object)zombie).gameObject.AddComponent<BurningStatus>();
				}
				int num = 100;
				try
				{
					if (Core.BuffRageId >= 0 && Lawnf.TravelAdvanced((AdvBuff)Core.BuffRageId))
					{
						num *= 2;
					}
				}
				catch
				{
				}
				burningStatus.ResetBurn(num, 10f);
			}
			catch (Exception t)
			{
				Core instance = Core.Instance;
				if (instance != null)
				{
					ManualLogSource log = instance.Log;
					bool isEnabled = true;
					BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(56, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExErrorLogInterpolatedStringHandler.AppendLiteral("JalaFireGatling.BulletUltimateCattailHitZombiePatch 错误: ");
						bepInExErrorLogInterpolatedStringHandler.AppendFormatted(t);
					}
					log.LogError(bepInExErrorLogInterpolatedStringHandler);
				}
			}
		}
	}

	[HarmonyPatch(typeof(Bullet), "Update")]
	public static class BulletUpdateBypassPatch
	{
		[HarmonyPrefix]
		[HarmonyPriority(800)]
		public static bool Prefix(Bullet __instance)
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Invalid comparison between Unknown and I4
			try
			{
				if ((UnityEngine.Object)(object)__instance == null)
				{
					return true;
				}
				if ((int)__instance.theBulletType != 950)
				{
					return true;
				}
				EnsureSafePhysics(((Component)(object)__instance).gameObject);
				if (((Component)(object)__instance).gameObject.GetComponent<JalaFireGatlingBulletMover>() == null)
				{
					try
					{
						((Component)(object)__instance).gameObject.AddComponent<JalaFireGatlingBulletMover>();
					}
					catch
					{
					}
				}
				return false;
			}
			catch
			{
				return true;
			}
		}

		private static void EnsureSafePhysics(GameObject go)
		{
			if (go == null)
			{
				return;
			}
			try
			{
				Rigidbody2D rigidbody2D = go.GetComponent<Rigidbody2D>();
				if (rigidbody2D == null)
				{
					rigidbody2D = go.AddComponent<Rigidbody2D>();
				}
				rigidbody2D.bodyType = RigidbodyType2D.Kinematic;
				rigidbody2D.useFullKinematicContacts = true;
				rigidbody2D.interpolation = RigidbodyInterpolation2D.Interpolate;
				rigidbody2D.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
				rigidbody2D.constraints = RigidbodyConstraints2D.FreezeRotation;
				Collider2D collider2D = go.GetComponent<Collider2D>();
				if (collider2D == null)
				{
					collider2D = go.AddComponent<CircleCollider2D>();
				}
				collider2D.isTrigger = true;
			}
			catch
			{
			}
		}
	}
}
