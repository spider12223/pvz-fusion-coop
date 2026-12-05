using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace WildSuperCaltrop.BepInEx;

public static class WildSuperCaltropPatches
{
	private const int PlantID = 5109;

	private static readonly Dictionary<int, int> HitCounter = new Dictionary<int, int>();

	private static readonly Dictionary<int, float> LastCornSpawnTime = new Dictionary<int, float>();

	private static GameObject _cachedBulletSquashPrefab;

	internal static GameObject _cachedCornSquashPrefab;

	[HarmonyPrefix]
	[HarmonyPatch(typeof(TypeMgr), "UncrashablePlant")]
	private static bool TypeMgr_UncrashablePlant_Prefix(Plant plant, ref bool __result)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)plant != null && (int)plant.thePlantType == 5109)
			{
				__result = true;
				return false;
			}
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Core.Logger;
			if (logger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(47, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[WildSuperCaltrop] UncrashablePlant Prefix 异常: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				logger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
		return true;
	}

	[HarmonyPrefix]
	[HarmonyPatch(typeof(Plant), "Crashed")]
	private static bool Plant_Crashed_Prefix(Plant __instance, int level, int soundID, Zombie zombie)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)__instance == null)
			{
				return true;
			}
			if ((int)__instance.thePlantType != 5109)
			{
				return true;
			}
			if ((UnityEngine.Object)(object)zombie != null)
			{
				try
				{
					zombie.KnockBack(2f, (Zombie.KnockBackReason)2);
				}
				catch
				{
				}
			}
			((Entity)__instance).TakeDamage(10, (IDamageMaker)null, (DamageType)0, (PlantType)(-1), false);
			return false;
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Core.Logger;
			if (logger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(44, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[WildSuperCaltrop] Plant.Crashed Prefix 异常: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				logger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
			return true;
		}
	}

	[HarmonyPostfix]
	[HarmonyPatch(typeof(SuperCaltrop), "AnimAttack")]
	private static void SuperCaltrop_AnimAttack_Postfix(SuperCaltrop __instance)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Plant component = ((Component)(object)__instance).GetComponent<Plant>();
			if ((UnityEngine.Object)(object)component == null || (int)component.thePlantType != 5109)
			{
				return;
			}
			Transform axis = ((Entity)__instance).axis;
			if (axis == null)
			{
				return;
			}
			float range = ((Caltrop)__instance).range;
			Vector2 point = axis.position;
			Vector2 size = new Vector3(range, 1f);
			string text = $"[WildSuperCaltrop] AnimAttack：row={component.thePlantRow}, range={range:F2}, center=({point.x:F2},{point.y:F2}), size=({size.x:F2},{size.y:F2})";
			Core.Logger?.LogInfo(text);
			Debug.LogWarning(text);
			LayerMask zombieLayer = ((Entity)__instance).zombieLayer;
			Il2CppReferenceArray<Collider2D> il2CppReferenceArray = Physics2D.OverlapBoxAll(point, size, 0f, zombieLayer);
			int value = il2CppReferenceArray?.Length ?? 0;
			string text2 = $"[WildSuperCaltrop] AnimAttack：OverlapBoxAll 命中 Collider 数量 = {value}";
			Core.Logger?.LogInfo(text2);
			Debug.LogWarning(text2);
			int num = 0;
			ManualLogSource logger;
			if (il2CppReferenceArray != null && il2CppReferenceArray.Length > 0)
			{
				foreach (Collider2D item in il2CppReferenceArray)
				{
					if (item == null || !item.TryGetComponent<Zombie>(out var component2) || (UnityEngine.Object)(object)component2 == null)
					{
						continue;
					}
					bool flag = false;
					try
					{
						flag = TypeMgr.IsDriverZombie(component2.theZombieType);
					}
					catch
					{
					}
					string text3 = $"[WildSuperCaltrop] AnimAttack 命中僵尸：id={((UnityEngine.Object)(object)component2).GetInstanceID()}, type={component2.theZombieType}, row={component2.theZombieRow}, isDriver={flag}, beforeDying={component2.beforeDying}";
					Core.Logger?.LogInfo(text3);
					Debug.LogWarning(text3);
					if (component2.theZombieRow != component.thePlantRow)
					{
						string text4 = $"[WildSuperCaltrop] AnimAttack 命中僵尸但行不匹配：zombieRow={component2.theZombieRow}, plantRow={component.thePlantRow}";
						Core.Logger?.LogInfo(text4);
						Debug.LogWarning(text4);
						continue;
					}
					try
					{
						if (flag && !component2.beforeDying)
						{
							string text5 = $"[WildSuperCaltrop] AnimAttack：检测到车类僵尸，尝试触发爆胎死亡，zombieId={((UnityEngine.Object)(object)component2).GetInstanceID()}";
							Core.Logger?.LogInfo(text5);
							Debug.LogWarning(text5);
							try
							{
								component2.Die(0);
								string text6 = $"[WildSuperCaltrop] AnimAttack：已调用 zombie.Die()，zombieId={((UnityEngine.Object)(object)component2).GetInstanceID()}";
								Core.Logger?.LogInfo(text6);
								Debug.LogWarning(text6);
							}
							catch (Exception ex)
							{
								logger = Core.Logger;
								if (logger != null)
								{
									bool isEnabled = true;
									BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(49, 1, ref isEnabled);
									if (isEnabled)
									{
										bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[WildSuperCaltrop] AnimAttack：调用 zombie.Die() 失败：");
										bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
									}
									logger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
								}
							}
							try
							{
								GameAPP.PlaySound(77, 0.5f, 1f);
								string text7 = $"[WildSuperCaltrop] AnimAttack：已播放爆胎音效 77，zombieId={((UnityEngine.Object)(object)component2).GetInstanceID()}";
								Core.Logger?.LogInfo(text7);
								Debug.LogWarning(text7);
							}
							catch (Exception ex2)
							{
								logger = Core.Logger;
								if (logger != null)
								{
									bool isEnabled2 = true;
									BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler2 = new BepInExWarningLogInterpolatedStringHandler(39, 1, ref isEnabled2);
									if (isEnabled2)
									{
										bepInExWarningLogInterpolatedStringHandler2.AppendLiteral("[WildSuperCaltrop] AnimAttack：播放爆胎音效失败：");
										bepInExWarningLogInterpolatedStringHandler2.AppendFormatted(ex2.Message);
									}
									logger.LogWarning(bepInExWarningLogInterpolatedStringHandler2);
								}
							}
							continue;
						}
					}
					catch (Exception ex3)
					{
						string text8 = "[WildSuperCaltrop] AnimAttack：车类判定或爆胎逻辑异常：" + ex3.Message;
						Core.Logger?.LogWarning(text8);
						Debug.LogWarning(text8);
					}
					try
					{
						Vector3 position = ((Component)(object)component2).transform.position;
						position.x += 0.4f;
						((Component)(object)component2).transform.position = position;
					}
					catch
					{
					}
					num++;
				}
			}
			bool flag2 = false;
			int instanceID = ((UnityEngine.Object)(object)component).GetInstanceID();
			float time = Time.time;
			if (!LastCornSpawnTime.TryGetValue(instanceID, out var value2) || time - value2 >= 3f)
			{
				LastCornSpawnTime[instanceID] = time;
				flag2 = true;
				logger = Core.Logger;
				if (logger != null)
				{
					bool isEnabled3 = true;
					BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(63, 3, ref isEnabled3);
					if (isEnabled3)
					{
						bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[WildSuperCaltrop] AnimAttack 触发玉米小窝冷却通过：instance=");
						bepInExInfoLogInterpolatedStringHandler.AppendFormatted(instanceID);
						bepInExInfoLogInterpolatedStringHandler.AppendLiteral(", row=");
						bepInExInfoLogInterpolatedStringHandler.AppendFormatted(component.thePlantRow);
						bepInExInfoLogInterpolatedStringHandler.AppendLiteral(", time=");
						bepInExInfoLogInterpolatedStringHandler.AppendFormatted(string.Format("{0:F2}", time));
					}
					logger.LogInfo(bepInExInfoLogInterpolatedStringHandler);
				}
			}
			else
			{
				logger = Core.Logger;
				if (logger != null)
				{
					bool isEnabled4 = true;
					BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler2 = new BepInExInfoLogInterpolatedStringHandler(58, 2, ref isEnabled4);
					if (isEnabled4)
					{
						bepInExInfoLogInterpolatedStringHandler2.AppendLiteral("[WildSuperCaltrop] AnimAttack 未通过玉米小窝冷却：instance=");
						bepInExInfoLogInterpolatedStringHandler2.AppendFormatted(instanceID);
						bepInExInfoLogInterpolatedStringHandler2.AppendLiteral(", delta=");
						bepInExInfoLogInterpolatedStringHandler2.AppendFormatted(string.Format("{0:F2}", time - value2));
						bepInExInfoLogInterpolatedStringHandler2.AppendLiteral("s");
					}
					logger.LogInfo(bepInExInfoLogInterpolatedStringHandler2);
				}
			}
			logger = Core.Logger;
			if (logger != null)
			{
				bool isEnabled5 = true;
				BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler3 = new BepInExInfoLogInterpolatedStringHandler(70, 3, ref isEnabled5);
				if (isEnabled5)
				{
					bepInExInfoLogInterpolatedStringHandler3.AppendLiteral("[WildSuperCaltrop] AnimAttack Postfix：row=");
					bepInExInfoLogInterpolatedStringHandler3.AppendFormatted(component.thePlantRow);
					bepInExInfoLogInterpolatedStringHandler3.AppendLiteral(", hitThisAttack=");
					bepInExInfoLogInterpolatedStringHandler3.AppendFormatted(num);
					bepInExInfoLogInterpolatedStringHandler3.AppendLiteral(", spawnCorn=");
					bepInExInfoLogInterpolatedStringHandler3.AppendFormatted(flag2);
				}
				logger.LogInfo(bepInExInfoLogInterpolatedStringHandler3);
			}
			TryFireSquashBulletsAndSummonCorn(__instance, component, 0, flag2);
			if (num > 0)
			{
				int instanceID2 = ((UnityEngine.Object)(object)component).GetInstanceID();
				if (!HitCounter.TryGetValue(instanceID2, out var value3))
				{
					value3 = 0;
				}
				value3 += num;
				HitCounter[instanceID2] = value3;
				if (value3 >= 3)
				{
					HitCounter[instanceID2] = 0;
					ApplyButterStunToUpperZombies(component, 2f);
				}
			}
		}
		catch (Exception ex4)
		{
			Debug.LogWarning("[WildSuperCaltrop] AnimAttack Postfix 异常: " + ex4.Message);
		}
	}

	private static void TryFireSquashBulletsAndSummonCorn(SuperCaltrop self, Plant plant, int bulletCount, bool spawnCorn)
	{
		try
		{
			if (!spawnCorn)
			{
				Core.Logger?.LogInfo("[WildSuperCaltrop] TryFireSquashBulletsAndSummonCorn：spawnCorn=false，本次不生成。");
				return;
			}
			if ((UnityEngine.Object)(object)plant == null || ((Entity)plant).axis == null || (UnityEngine.Object)(object)((Entity)plant).board == null)
			{
				Core.Logger?.LogWarning("[WildSuperCaltrop] TryFireSquashBulletsAndSummonCorn：plant/axis/board 为空，本次中止。");
				return;
			}
			ManualLogSource logger = Core.Logger;
			if (logger != null)
			{
				bool isEnabled = true;
				BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(71, 2, ref isEnabled);
				if (isEnabled)
				{
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[WildSuperCaltrop] TryFireSquashBulletsAndSummonCorn：准备获取玉米小窝预制体，行=");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(plant.thePlantRow);
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral(", 列=");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(plant.thePlantColumn);
				}
				logger.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			}
			GameObject cornSquashPrefab = GetCornSquashPrefab();
			if (cornSquashPrefab == null)
			{
				Core.Logger?.LogWarning("[WildSuperCaltrop] TryFireSquashBulletsAndSummonCorn：GetCornSquashPrefab 返回 null，本次不生成。");
				return;
			}
			Vector3 position = ((Entity)plant).axis.position;
			Transform transform = ((Component)(object)((Entity)plant).board).transform;
			SpawnLittleSquashInstance(cornSquashPrefab, position, transform, plant, isBullet: false);
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[WildSuperCaltrop] 发射窝瓜子弹 / 召唤玉米小窝失败: " + ex.Message);
		}
	}

	private static GameObject GetBulletSquashPrefab()
	{
		if (_cachedBulletSquashPrefab != null)
		{
			return _cachedBulletSquashPrefab;
		}
		try
		{
			GameObject gameObject = null;
			gameObject = Resources.Load<GameObject>("items/littlesquash/LittleSquash_butter");
			if (gameObject == null)
			{
				gameObject = Resources.Load<GameObject>("LittleSquash_butter");
			}
			if (gameObject == null)
			{
				gameObject = Resources.Load<GameObject>("LittleSquash");
			}
			if (gameObject == null)
			{
				gameObject = Resources.Load<GameObject>("littleSquash");
			}
			if (gameObject == null)
			{
				gameObject = Resources.Load<GameObject>("MiniCatSquash");
			}
			if (gameObject == null)
			{
				gameObject = Resources.Load<GameObject>("MiniSquash");
			}
			if (gameObject == null)
			{
				gameObject = Resources.Load<GameObject>("LittleSquashPrefab");
			}
			if (gameObject == null && Core.CachedBundle != null)
			{
				try
				{
					AssetBundle cachedBundle = Core.CachedBundle;
					UnityEngine.Object obj = cachedBundle.LoadAsset("LittleSquash_butter");
					gameObject = ((obj != null) ? obj.TryCast<GameObject>() : null);
					if (gameObject == null)
					{
						UnityEngine.Object obj2 = cachedBundle.LoadAsset("LittleSquash_lour");
						gameObject = ((obj2 != null) ? obj2.TryCast<GameObject>() : null);
					}
					if (gameObject == null)
					{
						UnityEngine.Object obj3 = cachedBundle.LoadAsset("MiniCatSquash");
						gameObject = ((obj3 != null) ? obj3.TryCast<GameObject>() : null);
					}
					if (gameObject == null)
					{
						UnityEngine.Object obj4 = cachedBundle.LoadAsset("LittleSquash");
						gameObject = ((obj4 != null) ? obj4.TryCast<GameObject>() : null);
					}
					if (gameObject == null)
					{
						foreach (UnityEngine.Object item in cachedBundle.LoadAllAssets())
						{
							GameObject gameObject2 = item as GameObject;
							if (gameObject2 != null && (UnityEngine.Object)(object)gameObject2.GetComponent<LittleSquash>() != null)
							{
								gameObject = gameObject2;
								Debug.Log("[WildSuperCaltrop] 在 AssetBundle 中自动识别到 LittleSquash 预制体（子弹）：" + gameObject2.name);
								break;
							}
						}
					}
				}
				catch (Exception ex)
				{
					Debug.LogWarning("[WildSuperCaltrop] 从 AssetBundle 搜索 LittleSquash_butter 失败: " + ex.Message);
				}
			}
			if (gameObject != null && (UnityEngine.Object)(object)gameObject.GetComponent<LittleSquash>() != null)
			{
				_cachedBulletSquashPrefab = gameObject;
				return _cachedBulletSquashPrefab;
			}
			if (gameObject != null)
			{
				Debug.LogWarning("[WildSuperCaltrop] 找到的子弹预制体 " + gameObject.name + " 不包含 LittleSquash 组件，已跳过缓存。");
			}
		}
		catch (Exception ex2)
		{
			Debug.LogWarning("[WildSuperCaltrop] 搜索子弹 LittleSquash 预制体失败: " + ex2.Message);
		}
		return null;
	}

	internal static GameObject GetCornSquashPrefab()
	{
		if (_cachedCornSquashPrefab != null)
		{
			return _cachedCornSquashPrefab;
		}
		try
		{
			GameObject gameObject = null;
			gameObject = Resources.Load<GameObject>("plants/wildsupercaltrop/wildsupercaltrop/LittleSquash_butter");
			if (gameObject == null)
			{
				gameObject = Resources.Load<GameObject>("LittleSquash_butter");
			}
			if (gameObject == null)
			{
				gameObject = Resources.Load<GameObject>("LittleSquash");
			}
			if (gameObject == null)
			{
				gameObject = Resources.Load<GameObject>("littleSquash");
			}
			if (gameObject == null)
			{
				gameObject = Resources.Load<GameObject>("MiniCatSquash");
			}
			if (gameObject == null)
			{
				gameObject = Resources.Load<GameObject>("MiniSquash");
			}
			if (gameObject == null)
			{
				gameObject = Resources.Load<GameObject>("LittleSquashPrefab");
			}
			if (gameObject == null && Core.CachedBundle != null)
			{
				try
				{
					AssetBundle cachedBundle = Core.CachedBundle;
					UnityEngine.Object obj = cachedBundle.LoadAsset("LittleSquash_butter");
					gameObject = ((obj != null) ? obj.TryCast<GameObject>() : null);
					if (gameObject == null)
					{
						UnityEngine.Object obj2 = cachedBundle.LoadAsset("LittleSquash_lour");
						gameObject = ((obj2 != null) ? obj2.TryCast<GameObject>() : null);
					}
					if (gameObject == null)
					{
						UnityEngine.Object obj3 = cachedBundle.LoadAsset("MiniCatSquash");
						gameObject = ((obj3 != null) ? obj3.TryCast<GameObject>() : null);
					}
					if (gameObject == null)
					{
						UnityEngine.Object obj4 = cachedBundle.LoadAsset("LittleSquash");
						gameObject = ((obj4 != null) ? obj4.TryCast<GameObject>() : null);
					}
					if (gameObject == null)
					{
						foreach (UnityEngine.Object item in cachedBundle.LoadAllAssets())
						{
							GameObject gameObject2 = item as GameObject;
							if (gameObject2 != null && (UnityEngine.Object)(object)gameObject2.GetComponent<LittleSquash>() != null)
							{
								gameObject = gameObject2;
								Debug.Log("[WildSuperCaltrop] 在 AssetBundle 中自动识别到 LittleSquash 预制体（小窝）：" + gameObject2.name);
								break;
							}
						}
					}
				}
				catch (Exception ex)
				{
					Debug.LogWarning("[WildSuperCaltrop] 从 AssetBundle 搜索玉米小窝 LittleSquash 失败: " + ex.Message);
				}
			}
			if (gameObject == null)
			{
				Core.Logger?.LogWarning("[WildSuperCaltrop] GetCornSquashPrefab：未能找到任何玉米小窝 LittleSquash 预制体（包括 Resources 与 AssetBundle），本次不生成。");
				return null;
			}
			if (gameObject != null && (UnityEngine.Object)(object)gameObject.GetComponent<LittleSquash>() != null)
			{
				_cachedCornSquashPrefab = gameObject;
				return _cachedCornSquashPrefab;
			}
			if (gameObject != null)
			{
				ManualLogSource logger = Core.Logger;
				if (logger != null)
				{
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(57, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[WildSuperCaltrop] 找到的玉米小窝预制体 ");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(gameObject.name);
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral(" 不包含 LittleSquash 组件，已跳过缓存。");
					}
					logger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
		}
		catch (Exception ex2)
		{
			ManualLogSource logger2 = Core.Logger;
			if (logger2 != null)
			{
				bool isEnabled2 = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler2 = new BepInExWarningLogInterpolatedStringHandler(46, 1, ref isEnabled2);
				if (isEnabled2)
				{
					bepInExWarningLogInterpolatedStringHandler2.AppendLiteral("[WildSuperCaltrop] 搜索玉米小窝 LittleSquash 预制体失败: ");
					bepInExWarningLogInterpolatedStringHandler2.AppendFormatted(ex2.Message);
				}
				logger2.LogWarning(bepInExWarningLogInterpolatedStringHandler2);
			}
		}
		return null;
	}

	internal static void SpawnLittleSquashInstance(GameObject prefab, Vector3 pos, Transform parent, Plant plant, bool isBullet)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(prefab, pos, Quaternion.identity, parent);
			if (gameObject == null)
			{
				return;
			}
			LittleSquash component = gameObject.GetComponent<LittleSquash>();
			if (!((UnityEngine.Object)(object)component != null))
			{
				return;
			}
			component.theRow = plant.thePlantRow;
			component.thePlantType = plant.thePlantType;
			if (isBullet)
			{
				component.theDamage = Mathf.Max(1, plant.attackDamage);
				return;
			}
			component.theDamage = 500;
			WildSuperCaltropCornSquashButter wildSuperCaltropCornSquashButter = gameObject.GetComponent<WildSuperCaltropCornSquashButter>();
			if (wildSuperCaltropCornSquashButter == null)
			{
				wildSuperCaltropCornSquashButter = gameObject.AddComponent<WildSuperCaltropCornSquashButter>();
			}
			if (wildSuperCaltropCornSquashButter != null)
			{
				wildSuperCaltropCornSquashButter.squash = component;
				wildSuperCaltropCornSquashButter.butterDuration = 1f;
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[WildSuperCaltrop] 生成 LittleSquash 实例失败: " + ex.Message);
		}
	}

	private static void ApplyButterStunToUpperZombies(Plant plant, float duration)
	{
		try
		{
			Board instance = Board.Instance;
			if ((UnityEngine.Object)(object)instance == null || (UnityEngine.Object)(object)plant == null)
			{
				return;
			}
			int thePlantRow = plant.thePlantRow;
			foreach (Zombie item in instance.zombieArray)
			{
				if (!((UnityEngine.Object)(object)item == null) && item.theZombieRow >= thePlantRow)
				{
					try
					{
						item.Buttered(4f, true);
					}
					catch
					{
					}
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[WildSuperCaltrop] 应用黄油定身失败: " + ex.Message);
		}
	}

	[HarmonyPostfix]
	[HarmonyPatch(typeof(Zombie), "TakeDamage")]
	private static void Zombie_TakeDamage_Postfix(Zombie __instance, DamageType theDamageType, int theDamage, PlantType reportType, bool fix)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if ((UnityEngine.Object)(object)__instance == null || theDamage <= 0 || (int)reportType != 5109)
			{
				return;
			}
			bool flag = false;
			try
			{
				flag = TypeMgr.IsDriverZombie(__instance.theZombieType);
			}
			catch
			{
			}
			string text = $"[WildSuperCaltrop] Zombie.TakeDamage Postfix：zombieId={((UnityEngine.Object)(object)__instance).GetInstanceID()}, zombieType={__instance.theZombieType}, row={__instance.theZombieRow}, dmgType={theDamageType}, damage={theDamage}, isDriver={flag}, beforeDying={__instance.beforeDying}";
			Core.Logger?.LogInfo(text);
			Debug.LogWarning(text);
			if (flag && !__instance.beforeDying)
			{
				try
				{
					__instance.Die(0);
				}
				catch
				{
				}
				try
				{
					GameAPP.PlaySound(77, 0.5f, 1f);
					return;
				}
				catch
				{
					return;
				}
			}
		}
		catch
		{
		}
	}
}
