using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using Il2CppInterop.Runtime;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace UltimateLunarStar.BepInEx;

public static class Patches
{
	[HarmonyPatch(typeof(Bullet_ultimateStar), "HitZombie")]
	public static class Bullet_ultimateStarHitZombiePatch
	{
		private static System.Collections.Generic.HashSet<Bullet> _processedBullets = new System.Collections.Generic.HashSet<Bullet>();

		[HarmonyPrefix]
		public static bool Prefix(Bullet_ultimateStar __instance, ref Zombie zombie)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Invalid comparison between Unknown and I4
			try
			{
				if ((int)((Bullet)__instance).theBulletType != 507)
				{
					return true;
				}
				if ((UnityEngine.Object)(object)zombie == null)
				{
					return true;
				}
				int num = ((Bullet)__instance).Damage;
				if (zombie.theFirstArmorHealth > 0 || zombie.theFirstArmorMaxHealth > 0)
				{
					num *= 2;
				}
				if (((Component)(object)zombie).gameObject != null && ((Component)(object)zombie).gameObject.activeInHierarchy && !zombie.beforeDying)
				{
					zombie.BodyTakeDamage(num);
					try
					{
						((Bullet)__instance).PlaySound(zombie);
					}
					catch
					{
					}
					if (Core.Buff2Id >= 0 && Lawnf.TravelAdvanced((AdvBuff)Core.Buff2Id))
					{
						ApplyBuff2ExtraDamage(zombie, num);
					}
				}
				try
				{
					((Bullet)__instance).Die();
				}
				catch
				{
				}
				return false;
			}
			catch (Exception ex)
			{
				Core instance = Core.Instance;
				if (instance != null)
				{
					ManualLogSource log = instance.Log;
					bool isEnabled = true;
					BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(30, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[UltimateLunarStar] 子弹命中补丁失败: ");
						bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					log.LogError(bepInExErrorLogInterpolatedStringHandler);
				}
				try
				{
					if ((UnityEngine.Object)(object)__instance != null && ((Component)(object)__instance).gameObject != null)
					{
						((Bullet)__instance).Die();
					}
				}
				catch
				{
				}
				return false;
			}
		}

		private static void ApplyBuff2ExtraDamage(Zombie originalTarget, int originalDamage)
		{
			try
			{
				if ((UnityEngine.Object)(object)Board.Instance == null)
				{
					return;
				}
				int num = Mathf.RoundToInt((float)originalDamage * 0.5f);
				Il2CppSystem.Collections.Generic.List<Zombie> zombieArray = Board.Instance.zombieArray;
				if (zombieArray == null)
				{
					return;
				}
				System.Collections.Generic.List<Zombie> list = new System.Collections.Generic.List<Zombie>();
				int count = zombieArray.Count;
				for (int i = 0; i < count; i++)
				{
					Zombie val = zombieArray[i];
					if ((UnityEngine.Object)(object)val != null && (UnityEngine.Object)(object)val != (UnityEngine.Object)(object)originalTarget && ((Component)(object)val).gameObject.activeInHierarchy && !val.isMindControlled && !val.beforeDying)
					{
						list.Add(val);
					}
				}
				if (list.Count == 0)
				{
					return;
				}
				int num2 = Mathf.Min(2, list.Count);
				System.Collections.Generic.List<Zombie> list2 = new System.Collections.Generic.List<Zombie>();
				for (int j = 0; j < num2; j++)
				{
					if (list.Count == 0)
					{
						break;
					}
					int index = UnityEngine.Random.Range(0, list.Count);
					list2.Add(list[index]);
					list.RemoveAt(index);
				}
				foreach (Zombie item in list2)
				{
					if ((UnityEngine.Object)(object)item != null && ((Component)(object)item).gameObject.activeInHierarchy)
					{
						item.BodyTakeDamage(num);
					}
				}
			}
			catch (Exception ex)
			{
				Core instance = Core.Instance;
				if (instance != null)
				{
					ManualLogSource log = instance.Log;
					bool isEnabled = true;
					BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(33, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[UltimateLunarStar] 应用词条2额外伤害失败: ");
						bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					log.LogError(bepInExErrorLogInterpolatedStringHandler);
				}
			}
		}
	}

	[HarmonyPatch(typeof(UltimateStar), "PlantShootUpdate")]
	public static class UltimateStarPlantShootUpdatePatch
	{
		[HarmonyPrefix]
		public static bool Prefix(UltimateStar __instance)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Invalid comparison between Unknown and I4
			try
			{
				if ((UnityEngine.Object)(object)__instance != null && (int)((Plant)__instance).thePlantType == 5083)
				{
					return false;
				}
			}
			catch (Exception ex)
			{
				Core instance = Core.Instance;
				if (instance != null)
				{
					ManualLogSource log = instance.Log;
					bool isEnabled = true;
					BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(42, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[UltimateLunarStar] PlantShootUpdate补丁失败: ");
						bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					log.LogError(bepInExErrorLogInterpolatedStringHandler);
				}
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(UltimateStar), "GetBulletType")]
	public static class UltimateStarGetBulletTypePatch
	{
		[HarmonyPrefix]
		public static bool Prefix(UltimateStar __instance, ref BulletType __result)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Invalid comparison between Unknown and I4
			try
			{
				if ((UnityEngine.Object)(object)__instance != null && (int)((Plant)__instance).thePlantType == 5083)
				{
					__result = (BulletType)507;
					return false;
				}
			}
			catch (Exception ex)
			{
				Core instance = Core.Instance;
				if (instance != null)
				{
					ManualLogSource log = instance.Log;
					bool isEnabled = true;
					BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(39, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[UltimateLunarStar] GetBulletType补丁失败: ");
						bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					log.LogError(bepInExErrorLogInterpolatedStringHandler);
				}
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(UltimateStar), "SetBullet")]
	public static class UltimateStarSetBulletPatch
	{
		[HarmonyPrefix]
		public static bool Prefix(UltimateStar __instance, Transform _transform, BulletMoveWay theMovingWay)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Invalid comparison between Unknown and I4
			try
			{
				if ((UnityEngine.Object)(object)__instance == null || (int)((Plant)__instance).thePlantType != 5083)
				{
					return true;
				}
				return false;
			}
			catch (Exception ex)
			{
				Core instance = Core.Instance;
				if (instance != null)
				{
					ManualLogSource log = instance.Log;
					bool isEnabled = true;
					BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(48, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[UltimateLunarStar] UltimateStar.SetBullet补丁失败: ");
						bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					log.LogError(bepInExErrorLogInterpolatedStringHandler);
				}
				return false;
			}
		}
	}

	[HarmonyPatch(typeof(CreateBullet), "SetBullet", new Type[]
	{
		typeof(float),
		typeof(float),
		typeof(int),
		typeof(BulletType),
		typeof(BulletMoveWay),
		typeof(bool)
	})]
	public static class CreateBulletSetBulletPatch
	{
		[HarmonyPostfix]
		public static void Postfix(float x, float y, int theRow, BulletType theBulletType, BulletMoveWay theMovingWay, bool fromEnermy, ref Bullet __result)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Invalid comparison between Unknown and I4
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Invalid comparison between Unknown and I4
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				if ((int)theBulletType == 507 && (UnityEngine.Object)(object)__result != null && (int)__result.fromType == 5083)
				{
					if (__result.theBulletType != theBulletType)
					{
						__result.theBulletType = theBulletType;
					}
					if (__result.theBulletRow != theRow)
					{
						__result.theBulletRow = theRow;
					}
					if (__result.MoveWay != theMovingWay)
					{
						__result.MoveWay = theMovingWay;
					}
					if ((UnityEngine.Object)(object)__result.board == null && (UnityEngine.Object)(object)Board.Instance != null)
					{
						__result.board = Board.Instance;
					}
					SafeInitBullet(__result);
				}
			}
			catch (Exception ex)
			{
				Core instance = Core.Instance;
				if (instance != null)
				{
					ManualLogSource log = instance.Log;
					bool isEnabled = true;
					BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(48, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[UltimateLunarStar] CreateBullet.SetBullet补丁失败: ");
						bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					log.LogError(bepInExErrorLogInterpolatedStringHandler);
				}
			}
		}
	}

	[HarmonyPatch(typeof(Bullet), "Die")]
	public static class BulletDiePatch
	{
		[HarmonyPostfix]
		public static void Postfix(Bullet __instance)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Invalid comparison between Unknown and I4
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Invalid comparison between Unknown and I4
			try
			{
				if ((UnityEngine.Object)(object)__instance != null && (int)__instance.theBulletType == 507 && (int)__instance.fromType == 5083)
				{
					BulletManager.UnregisterBullet(__instance);
				}
			}
			catch (Exception ex)
			{
				Core instance = Core.Instance;
				if (instance != null)
				{
					ManualLogSource log = instance.Log;
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(28, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[UltimateLunarStar] 注销子弹失败: ");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
		}
	}

	[HarmonyPatch(typeof(Money), "ReinforcePlant")]
	public static class MoneyReinforcePlantPatch
	{
		private const int MONEY_COST = 1000;

		private static float _lastMoneySummonTime;

		private const float MONEY_SUMMON_COOLDOWN = 0.5f;

		[HarmonyPrefix]
		public static bool Prefix(Plant plant)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Invalid comparison between Unknown and I4
			try
			{
				if ((UnityEngine.Object)(object)plant == null || (int)plant.thePlantType != 5083)
				{
					return true;
				}
				float time = Time.time;
				if (time - _lastMoneySummonTime < 0.5f)
				{
					return false;
				}
				if ((UnityEngine.Object)(object)Board.Instance == null || Board.Instance.theMoney < 1000)
				{
					return false;
				}
				UltimateLunarStarComponent component = ((Component)(object)plant).gameObject.GetComponent<UltimateLunarStarComponent>();
				if (component == null)
				{
					Core.Instance?.Log.LogWarning("[UltimateLunarStar] MoneyReinforcePlant: 无法获取UltimateLunarStarComponent组件");
					return false;
				}
				_lastMoneySummonTime = time;
				Board instance = Board.Instance;
				instance.theMoney -= 1000;
				component.SummonLunarStarBomb(3, ignoreCooldown: true);
				Core.GlobalLunarStarBombCooldown = 15f;
				if (plant.shoot != null)
				{
					global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(69, plant.shoot.position, plant.thePlantRow, true);
				}
				GameAPP.PlaySound(66, 0.5f, 1f);
				Core instance2 = Core.Instance;
				if (instance2 != null)
				{
					ManualLogSource log = instance2.Log;
					bool isEnabled = true;
					BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(39, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[UltimateLunarStar] 消耗");
						bepInExInfoLogInterpolatedStringHandler.AppendFormatted(1000);
						bepInExInfoLogInterpolatedStringHandler.AppendLiteral("金钱，立即召唤3光照等级的月神流星");
					}
					log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
				}
				return false;
			}
			catch (Exception ex)
			{
				Core instance3 = Core.Instance;
				if (instance3 != null)
				{
					ManualLogSource log2 = instance3.Log;
					bool isEnabled2 = true;
					BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(45, 1, ref isEnabled2);
					if (isEnabled2)
					{
						bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[UltimateLunarStar] MoneyReinforcePlant补丁失败: ");
						bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					log2.LogError(bepInExErrorLogInterpolatedStringHandler);
				}
				return true;
			}
		}
	}

	public static Zombie FindNearestZombie(Bullet bullet)
	{
		try
		{
			if ((UnityEngine.Object)(object)Board.Instance == null)
			{
				return null;
			}
			Vector3 position = ((Component)(object)bullet).transform.position;
			Zombie result = null;
			float num = float.MaxValue;
			Il2CppSystem.Collections.Generic.List<Zombie> zombieArray = Board.Instance.zombieArray;
			if (zombieArray == null)
			{
				return null;
			}
			int count = zombieArray.Count;
			for (int i = 0; i < count; i++)
			{
				Zombie val = zombieArray[i];
				if (!((UnityEngine.Object)(object)val == null) && !(((Component)(object)val).gameObject == null) && ((Component)(object)val).gameObject.activeInHierarchy && !val.isMindControlled && !val.beforeDying)
				{
					Vector3 position2 = ((Component)(object)val).transform.position;
					float num2 = position2.x - position.x;
					float num3 = position2.y - position.y;
					float num4 = num2 * num2 + num3 * num3;
					if (num4 < num)
					{
						num = num4;
						result = val;
					}
				}
			}
			return result;
		}
		catch
		{
			return null;
		}
	}

	public static void SafeInitBullet(Bullet bullet)
	{
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c3: Invalid comparison between Unknown and I4
		//IL_0614: Unknown result type (might be due to invalid IL or missing references)
		//IL_061e: Invalid comparison between Unknown and I4
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d3: Invalid comparison between Unknown and I4
		//IL_0621: Unknown result type (might be due to invalid IL or missing references)
		//IL_062b: Invalid comparison between Unknown and I4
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
			}
			try
			{
				Component component3 = ((Component)(object)bullet).gameObject.GetComponent(Il2CppType.Of<Collider2D>());
				Collider2D collider2D = ((component3 != null) ? component3.TryCast<Collider2D>() : null);
				if (collider2D != null && !collider2D.isTrigger)
				{
					collider2D.isTrigger = true;
				}
			}
			catch (Exception ex)
			{
				Core instance = Core.Instance;
				if (instance != null)
				{
					ManualLogSource log = instance.Log;
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(41, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[UltimateLunarStar] 设置 Collider2D 触发器失败: ");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
		}
		catch (Exception ex2)
		{
			Core instance2 = Core.Instance;
			if (instance2 != null)
			{
				ManualLogSource log2 = instance2.Log;
				bool isEnabled2 = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler2 = new BepInExWarningLogInterpolatedStringHandler(39, 1, ref isEnabled2);
				if (isEnabled2)
				{
					bepInExWarningLogInterpolatedStringHandler2.AppendLiteral("[UltimateLunarStar] 添加 Rigidbody2D 失败: ");
					bepInExWarningLogInterpolatedStringHandler2.AppendFormatted(ex2.Message);
				}
				log2.LogWarning(bepInExWarningLogInterpolatedStringHandler2);
			}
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
					if (gameObject.GetComponent<SpriteRenderer>() == null)
					{
						gameObject.AddComponent<SpriteRenderer>().enabled = true;
					}
				}
				Transform child = ((Component)(object)bullet).transform.GetChild(0);
				if (child != null)
				{
					while (child.childCount < 2)
					{
						GameObject gameObject2 = new GameObject((child.childCount == 0) ? "skin0" : "skin1");
						gameObject2.transform.SetParent(child, worldPositionStays: false);
						gameObject2.transform.localPosition = Vector3.zero;
						gameObject2.transform.localRotation = Quaternion.identity;
						gameObject2.transform.localScale = Vector3.one;
						if (gameObject2.GetComponent<SpriteRenderer>() == null)
						{
							gameObject2.AddComponent<SpriteRenderer>().enabled = true;
						}
					}
				}
			}
		}
		catch (Exception ex3)
		{
			Core instance3 = Core.Instance;
			if (instance3 != null)
			{
				ManualLogSource log3 = instance3.Log;
				bool isEnabled3 = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler3 = new BepInExWarningLogInterpolatedStringHandler(31, 1, ref isEnabled3);
				if (isEnabled3)
				{
					bepInExWarningLogInterpolatedStringHandler3.AppendLiteral("[UltimateLunarStar] 创建子对象结构失败: ");
					bepInExWarningLogInterpolatedStringHandler3.AppendFormatted(ex3.Message);
				}
				log3.LogWarning(bepInExWarningLogInterpolatedStringHandler3);
			}
		}
		try
		{
			bool flag = true;
			if (bullet is Bullet_ultimateStar)
			{
				if (((Component)(object)bullet).transform.childCount == 0)
				{
					flag = false;
				}
				else
				{
					Transform child2 = ((Component)(object)bullet).transform.GetChild(0);
					if (child2 == null || child2.childCount < 2)
					{
						flag = false;
					}
				}
			}
			if (flag)
			{
				bullet.InitData();
			}
		}
		catch (Exception ex4)
		{
			Core instance4 = Core.Instance;
			if (instance4 != null)
			{
				ManualLogSource log4 = instance4.Log;
				bool isEnabled4 = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler4 = new BepInExWarningLogInterpolatedStringHandler(40, 1, ref isEnabled4);
				if (isEnabled4)
				{
					bepInExWarningLogInterpolatedStringHandler4.AppendLiteral("[UltimateLunarStar] 子弹 InitData() 调用失败: ");
					bepInExWarningLogInterpolatedStringHandler4.AppendFormatted(ex4.Message);
				}
				log4.LogWarning(bepInExWarningLogInterpolatedStringHandler4);
			}
		}
		try
		{
			if ((UnityEngine.Object)(object)bullet != null && (int)bullet.theBulletType == 507 && (int)bullet.fromType == 5083)
			{
				LunarStarBulletMover lunarStarBulletMover = null;
				try
				{
					foreach (MonoBehaviour component5 in ((Component)(object)bullet).gameObject.GetComponents<MonoBehaviour>())
					{
						LunarStarBulletMover lunarStarBulletMover2 = component5 as LunarStarBulletMover;
						if (lunarStarBulletMover2 != null)
						{
							lunarStarBulletMover = lunarStarBulletMover2;
							break;
						}
					}
				}
				catch
				{
				}
				if (lunarStarBulletMover == null)
				{
					Component component4 = ((Component)(object)bullet).gameObject.AddComponent(Il2CppType.Of<LunarStarBulletMover>());
					lunarStarBulletMover = ((component4 != null) ? component4.TryCast<LunarStarBulletMover>() : null);
					if (lunarStarBulletMover == null)
					{
						Core.Instance?.Log.LogWarning("[UltimateLunarStar] 添加 LunarStarBulletMover 组件失败，返回 null");
						return;
					}
					lunarStarBulletMover.bullet = bullet;
					if (((Component)(object)bullet).transform != null)
					{
						float z = ((Component)(object)bullet).transform.eulerAngles.z;
						if (Mathf.Abs(z) < 0.01f || Mathf.Abs(z - 360f) < 0.01f)
						{
							lunarStarBulletMover.velocity = Vector2.right * lunarStarBulletMover.speed;
						}
						else
						{
							float f = (z - 90f) * ((float)Math.PI / 180f);
							lunarStarBulletMover.velocity = new Vector2(Mathf.Cos(f), Mathf.Sin(f)) * lunarStarBulletMover.speed;
						}
					}
					else
					{
						lunarStarBulletMover.velocity = Vector2.right * lunarStarBulletMover.speed;
					}
				}
				else if (((Component)(object)bullet).transform != null)
				{
					float z2 = ((Component)(object)bullet).transform.eulerAngles.z;
					if (Mathf.Abs(z2) > 0.01f && Mathf.Abs(z2 - 360f) > 0.01f)
					{
						float f2 = (z2 - 90f) * ((float)Math.PI / 180f);
						lunarStarBulletMover.velocity = new Vector2(Mathf.Cos(f2), Mathf.Sin(f2)) * lunarStarBulletMover.speed;
					}
				}
			}
		}
		catch (Exception ex5)
		{
			Core instance5 = Core.Instance;
			if (instance5 != null)
			{
				ManualLogSource log5 = instance5.Log;
				bool isEnabled5 = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler5 = new BepInExWarningLogInterpolatedStringHandler(48, 1, ref isEnabled5);
				if (isEnabled5)
				{
					bepInExWarningLogInterpolatedStringHandler5.AppendLiteral("[UltimateLunarStar] 添加 LunarStarBulletMover 失败: ");
					bepInExWarningLogInterpolatedStringHandler5.AppendFormatted(ex5.Message);
				}
				log5.LogWarning(bepInExWarningLogInterpolatedStringHandler5);
			}
		}
		try
		{
			if ((UnityEngine.Object)(object)bullet != null && (int)bullet.theBulletType == 507 && (int)bullet.fromType == 5083)
			{
				BulletManager.RegisterBullet(bullet);
			}
		}
		catch (Exception ex6)
		{
			Core instance6 = Core.Instance;
			if (instance6 != null)
			{
				ManualLogSource log6 = instance6.Log;
				bool isEnabled6 = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler6 = new BepInExWarningLogInterpolatedStringHandler(32, 1, ref isEnabled6);
				if (isEnabled6)
				{
					bepInExWarningLogInterpolatedStringHandler6.AppendLiteral("[UltimateLunarStar] 注册子弹到管理器失败: ");
					bepInExWarningLogInterpolatedStringHandler6.AppendFormatted(ex6.Message);
				}
				log6.LogWarning(bepInExWarningLogInterpolatedStringHandler6);
			}
		}
	}
}
