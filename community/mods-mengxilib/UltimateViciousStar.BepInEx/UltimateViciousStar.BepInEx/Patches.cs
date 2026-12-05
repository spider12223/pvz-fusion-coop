using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using HarmonyLib;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace UltimateViciousStar.BepInEx;

public static class Patches
{
	[HarmonyPatch(typeof(UltimateStar), "PlantShootUpdate")]
	private static class UltimateStar_PlantShootUpdate_Disable
	{
		[HarmonyPrefix]
		private static bool Prefix(UltimateStar __instance)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Invalid comparison between Unknown and I4
			if (!((UnityEngine.Object)(object)__instance == null))
			{
				return (int)((Plant)__instance).thePlantType != 5116;
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(UltimateStar), "SetBullet")]
	private static class UltimateStar_SetBullet_Disable
	{
		[HarmonyPrefix]
		private static bool Prefix(UltimateStar __instance, Transform _transform, BulletMoveWay theMovingWay)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Invalid comparison between Unknown and I4
			if (!((UnityEngine.Object)(object)__instance == null))
			{
				return (int)((Plant)__instance).thePlantType != 5116;
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(Bullet_ultimateStar), "HitZombie")]
	private static class Bullet_ultimateStarHitZombiePatch
	{
		private struct HitCache
		{
			public Vector3 position;

			public int zombieRow;

			public int zombieLayer;

			public int damage;
		}

		private static readonly System.Collections.Generic.Dictionary<int, HitCache> HitCacheByBulletInstanceId = new System.Collections.Generic.Dictionary<int, HitCache>();

		[HarmonyPrefix]
		private static bool Prefix(Bullet_ultimateStar __instance, Zombie zombie)
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				if ((UnityEngine.Object)(object)__instance == null)
				{
					return true;
				}
				if (((Bullet)__instance).theBulletType != Core.GetBulletType())
				{
					return true;
				}
				if ((UnityEngine.Object)(object)zombie == null)
				{
					return true;
				}
			}
			catch
			{
			}
			try
			{
				int instanceID = ((UnityEngine.Object)(object)__instance).GetInstanceID();
				HitCacheByBulletInstanceId[instanceID] = new HitCache
				{
					position = ((((Component)(object)__instance).transform != null) ? ((Component)(object)__instance).transform.position : Vector3.zero),
					zombieRow = zombie.theZombieRow,
					zombieLayer = ((Bullet)__instance).zombieLayer,
					damage = ((Bullet)__instance)._damage
				};
			}
			catch
			{
			}
			return true;
		}

		[HarmonyPostfix]
		private static void Postfix(Bullet_ultimateStar __instance, Zombie zombie)
		{
			int instanceID;
			try
			{
				instanceID = ((UnityEngine.Object)(object)__instance).GetInstanceID();
			}
			catch
			{
				return;
			}
			if (!HitCacheByBulletInstanceId.TryGetValue(instanceID, out var value))
			{
				return;
			}
			HitCacheByBulletInstanceId.Remove(instanceID);
			try
			{
				Board instance = Board.Instance;
				Il2CppSystem.Collections.Generic.List<Zombie> list = (((UnityEngine.Object)(object)instance != null) ? instance.zombieArray : null);
				if (list != null)
				{
					Vector2 a = new Vector3(value.position.x, value.position.y);
					for (int i = 0; i < list.Count; i++)
					{
						Zombie val = list[i];
						if (!((UnityEngine.Object)(object)val == null) && !val.beforeDying && !((UnityEngine.Object)(object)val == (UnityEngine.Object)(object)zombie) && (int)((Entity)val).zombieLayer == value.zombieLayer)
						{
							Vector2 b = new Vector3(((Component)(object)val).transform.position.x, ((Component)(object)val).transform.position.y);
							if (Vector2.Distance(a, b) <= 3f)
							{
								val.BodyTakeDamage(value.damage);
							}
						}
					}
				}
				try
				{
					GameAPP.PlaySound(40, 0.3f, 1f);
				}
				catch
				{
				}
				if (Core.ViciousBombParticlePrefab != null && (UnityEngine.Object)(object)Board.Instance != null)
				{
					UnityEngine.Object.Instantiate(Core.ViciousBombParticlePrefab, new Vector3(value.position.x, value.position.y, 0f), Quaternion.identity, ((Component)(object)Board.Instance).transform);
				}
			}
			catch
			{
			}
		}
	}

	[HarmonyPatch(typeof(BigStar), "Crash")]
	private static class BigStar_Crash_UltimateStarBoneSynergy
	{
		[HarmonyPrefix]
		private static bool Prefix(BigStar __instance)
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Invalid comparison between Unknown and I4
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Invalid comparison between Unknown and I4
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Invalid comparison between Unknown and I4
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Invalid comparison between Unknown and I4
			try
			{
				if ((UnityEngine.Object)(object)__instance == null)
				{
					return true;
				}
				if ((int)__instance.fromType != 909)
				{
					return true;
				}
				if (!Core.IsBoneSynergyUnlocked())
				{
					return true;
				}
				if ((int)__instance.type != 2)
				{
					return true;
				}
				int num = 0;
				Il2CppSystem.Collections.Generic.List<Plant> allPlants = Lawnf.GetAllPlants();
				if (allPlants != null)
				{
					for (int i = 0; i < allPlants.Count; i++)
					{
						Plant val = allPlants[i];
						if ((UnityEngine.Object)(object)val == null || val.isCrashed || val.dying || (int)val.thePlantType != 909)
						{
							continue;
						}
						try
						{
							Il2CppSystem.Collections.Generic.List<Plant> plants = MagnetSystem.GetPlants(val);
							bool flag = false;
							for (int j = 0; j < plants.Count; j++)
							{
								Plant val2 = plants[j];
								if ((UnityEngine.Object)(object)val2 != null && !val2.isCrashed && (int)val2.thePlantType == 5116)
								{
									flag = true;
									break;
								}
							}
							if (flag)
							{
								num = Mathf.Max(num, Core.ComputeHighestBulletDamageInChain(val));
							}
						}
						catch
						{
						}
					}
				}
				if (num <= 0)
				{
					return true;
				}
				Vector3 position = ((Component)(object)__instance).transform.position;
				int rowFromY = Mouse.Instance.GetRowFromY(position.x, position.y);
				int num2 = num * 10;
				Board instance = Board.Instance;
				Il2CppSystem.Collections.Generic.List<Zombie> list = (((UnityEngine.Object)(object)instance != null) ? instance.zombieArray : null);
				if (list != null)
				{
					for (int k = 0; k < list.Count; k++)
					{
						Zombie val3 = list[k];
						if (!((UnityEngine.Object)(object)val3 == null) && !val3.beforeDying)
						{
							val3.BodyTakeDamage(num2);
						}
					}
				}
				CreateSplitBullets(position, rowFromY, num);
				UnityEngine.Object.Destroy(((Component)(object)__instance).gameObject);
				return false;
			}
			catch
			{
				return true;
			}
		}

		private static void CreateSplitBullets(Vector3 centerPos, int centerRow, int bulletDamage)
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				if ((UnityEngine.Object)(object)CreateBullet.Instance == null)
				{
					return;
				}
				BulletType val = (BulletType)49;
				for (int i = 0; i < 3; i++)
				{
					float num = 0.8f + (float)i * 0.6f;
					float num2 = 6f;
					for (int j = 0; j < 60; j++)
					{
						float num3 = num2 * (float)j + (float)i * 2f;
						float f = num3 * ((float)Math.PI / 180f);
						Vector3 vector = new Vector3(centerPos.x + Mathf.Cos(f) * num, centerPos.y + Mathf.Sin(f) * num, 0f);
						Bullet val2 = CreateBullet.Instance.SetBullet(vector.x, vector.y, centerRow, val, (BulletMoveWay)3, false);
						if (!((UnityEngine.Object)(object)val2 == null))
						{
							val2.fromType = (PlantType)909;
							val2.Damage = bulletDamage;
							((Component)(object)val2).transform.rotation = Quaternion.Euler(0f, 0f, num3);
						}
					}
				}
			}
			catch
			{
			}
		}
	}

	[HarmonyPatch(typeof(UltimateStar), "PlantShootUpdate")]
	private static class UltimateStar_PlantShootUpdate_BoneSynergyCooldown
	{
		[HarmonyPrefix]
		private static void Prefix(UltimateStar __instance)
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Invalid comparison between Unknown and I4
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Invalid comparison between Unknown and I4
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Invalid comparison between Unknown and I4
			try
			{
				if ((UnityEngine.Object)(object)__instance == null || (int)((Plant)__instance).thePlantType != 909)
				{
					return;
				}
				if (!Core.IsBoneSynergyUnlocked())
				{
					Last909AttackCountDownSnapshot.Remove((Plant)(object)__instance);
					Last909AppliedCooldownReductionSeconds.Remove((Plant)(object)__instance);
					return;
				}
				Il2CppSystem.Collections.Generic.List<Plant> plants = MagnetSystem.GetPlants((Plant)(object)__instance);
				int num = 0;
				int num2 = 0;
				for (int i = 0; i < plants.Count; i++)
				{
					Plant val = plants[i];
					if (!((UnityEngine.Object)(object)val == null) && !val.isCrashed && !val.dying)
					{
						if ((int)val.thePlantType == 5116)
						{
							num++;
						}
						if ((int)val.thePlantType == 909)
						{
							num2++;
						}
					}
				}
				int num3 = Math.Min(num, num2);
				if (num3 <= 0)
				{
					return;
				}
				float thePlantAttackCountDown = ((Plant)__instance).thePlantAttackCountDown;
				bool num4 = !Last909AttackCountDownSnapshot.TryGetValue((Plant)(object)__instance, out var value) || thePlantAttackCountDown > value + 0.01f;
				Last909AttackCountDownSnapshot[(Plant)(object)__instance] = thePlantAttackCountDown;
				if (num4)
				{
					((Plant)__instance).thePlantAttackCountDown = Mathf.Max(0f, thePlantAttackCountDown - (float)num3);
					Last909AppliedCooldownReductionSeconds[(Plant)(object)__instance] = num3;
					return;
				}
				int value2 = 0;
				Last909AppliedCooldownReductionSeconds.TryGetValue((Plant)(object)__instance, out value2);
				if (num3 > value2 && thePlantAttackCountDown > 0f)
				{
					int num5 = num3 - value2;
					((Plant)__instance).thePlantAttackCountDown = Mathf.Max(0f, thePlantAttackCountDown - (float)num5);
					Last909AppliedCooldownReductionSeconds[(Plant)(object)__instance] = num3;
				}
			}
			catch
			{
			}
		}
	}

	private static readonly System.Collections.Generic.Dictionary<Plant, float> Last909AttackCountDownSnapshot = new System.Collections.Generic.Dictionary<Plant, float>();

	private static readonly System.Collections.Generic.Dictionary<Plant, int> Last909AppliedCooldownReductionSeconds = new System.Collections.Generic.Dictionary<Plant, int>();

	public static void SafeInitBullet(Bullet bullet)
	{
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)bullet == null)
		{
			return;
		}
		try
		{
			if ((UnityEngine.Object)(object)bullet.board == null && (UnityEngine.Object)(object)Board.Instance != null)
			{
				bullet.board = Board.Instance;
			}
		}
		catch
		{
		}
		try
		{
			Component component = ((Component)(object)bullet).gameObject.GetComponent(Il2CppType.Of<Rigidbody2D>());
			Rigidbody2D rigidbody2D = ((component != null) ? component.TryCast<Rigidbody2D>() : null);
			if (rigidbody2D == null)
			{
				Component component2 = ((Component)(object)bullet).gameObject.AddComponent(Il2CppType.Of<Rigidbody2D>());
				rigidbody2D = ((component2 != null) ? component2.TryCast<Rigidbody2D>() : null);
			}
			if (rigidbody2D != null)
			{
				rigidbody2D.gravityScale = 0f;
				rigidbody2D.drag = 0f;
				rigidbody2D.angularDrag = 0f;
				rigidbody2D.constraints = RigidbodyConstraints2D.FreezeRotation;
				rigidbody2D.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
				rigidbody2D.interpolation = RigidbodyInterpolation2D.Interpolate;
				rigidbody2D.isKinematic = true;
			}
			Component component3 = ((Component)(object)bullet).gameObject.GetComponent(Il2CppType.Of<Collider2D>());
			Collider2D collider2D = ((component3 != null) ? component3.TryCast<Collider2D>() : null);
			if (collider2D != null && !collider2D.isTrigger)
			{
				collider2D.isTrigger = true;
			}
		}
		catch
		{
		}
		try
		{
			if (bullet is Bullet_ultimateStar)
			{
				if (((Component)(object)bullet).transform.childCount == 0)
				{
					GameObject gameObject = new GameObject("star");
					gameObject.transform.SetParent(((Component)(object)bullet).transform, worldPositionStays: false);
					gameObject.transform.localPosition = Vector3.zero;
					gameObject.transform.localRotation = Quaternion.identity;
					gameObject.transform.localScale = Vector3.one;
					gameObject.AddComponent<SpriteRenderer>().enabled = true;
				}
				Transform child = ((Component)(object)bullet).transform.GetChild(0);
				if (child != null && child.childCount < 2)
				{
					while (child.childCount < 2)
					{
						GameObject gameObject2 = new GameObject((child.childCount == 0) ? "skin0" : "skin1");
						gameObject2.transform.SetParent(child, worldPositionStays: false);
						gameObject2.transform.localPosition = Vector3.zero;
						gameObject2.transform.localRotation = Quaternion.identity;
						gameObject2.transform.localScale = Vector3.one;
						gameObject2.AddComponent<SpriteRenderer>().enabled = true;
					}
				}
			}
			bullet.InitData();
		}
		catch
		{
		}
		try
		{
			if (bullet.theBulletType != Core.GetBulletType() || bullet.fromType != Core.GetPlantType())
			{
				return;
			}
			Il2CppArrayBase<MonoBehaviour> components = ((Component)(object)bullet).gameObject.GetComponents<MonoBehaviour>();
			ViciousStarBulletMover viciousStarBulletMover = null;
			foreach (MonoBehaviour item in components)
			{
				ViciousStarBulletMover viciousStarBulletMover2 = item as ViciousStarBulletMover;
				if (viciousStarBulletMover2 != null)
				{
					viciousStarBulletMover = viciousStarBulletMover2;
					break;
				}
			}
			if (viciousStarBulletMover == null)
			{
				Component component4 = ((Component)(object)bullet).gameObject.AddComponent(Il2CppType.Of<ViciousStarBulletMover>());
				viciousStarBulletMover = ((component4 != null) ? component4.TryCast<ViciousStarBulletMover>() : null);
			}
			if (viciousStarBulletMover != null)
			{
				viciousStarBulletMover.bullet = bullet;
				float z = ((Component)(object)bullet).transform.eulerAngles.z;
				if (Mathf.Abs(z) < 0.01f || Mathf.Abs(z - 360f) < 0.01f)
				{
					viciousStarBulletMover.velocity = Vector2.right * viciousStarBulletMover.speed;
					return;
				}
				float f = (z - 90f) * ((float)Math.PI / 180f);
				viciousStarBulletMover.velocity = new Vector2(Mathf.Cos(f), Mathf.Sin(f)) * viciousStarBulletMover.speed;
			}
		}
		catch
		{
		}
	}
}
