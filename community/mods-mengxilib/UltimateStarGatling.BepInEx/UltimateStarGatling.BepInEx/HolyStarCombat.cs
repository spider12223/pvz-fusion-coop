using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Text;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace UltimateStarGatling.BepInEx;

internal static class HolyStarCombat
{
	private static GameObject _satelliteProto;

	private static bool _satelliteProtoFailed;

	private static Vector3 _satelliteScale = Vector3.one;

	private static bool _satelliteScaleResolved;

	private static int _boardCacheFrame = -1;

	private static bool _boardCached;

	private static readonly System.Collections.Generic.Dictionary<IntPtr, float> BulletSpawnTime = new System.Collections.Generic.Dictionary<IntPtr, float>();

	private static readonly System.Collections.Generic.Dictionary<IntPtr, Vector2> BulletSpawnPosition = new System.Collections.Generic.Dictionary<IntPtr, Vector2>();

	internal static float SupernovaEndTime;

	private const int BulletTrackPruneThreshold = 256;

	private const float BulletTrackKeepSeconds = 8f;

	private static float _superChargeFxAt = -99f;

	internal static bool SupernovaActive
	{
		get
		{
			try
			{
				return SupernovaEndTime > Time.time;
			}
			catch
			{
				return false;
			}
		}
	}

	internal static bool IsOurPlant(Plant plant)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)plant == null)
		{
			return false;
		}
		try
		{
			return (int)plant.thePlantType == 8003;
		}
		catch
		{
			return false;
		}
	}

	internal static bool IsOurBullet(Bullet bullet)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)bullet == null)
		{
			return false;
		}
		try
		{
			if ((int)bullet.theBulletType != 249)
			{
				return false;
			}
			if ((int)bullet.fromType == 8003)
			{
				return true;
			}
			return IsOurPlant(bullet.from);
		}
		catch
		{
			return false;
		}
	}

	internal static bool IsHolyGatlingOnBoard()
	{
		try
		{
			int frameCount = Time.frameCount;
			if (_boardCacheFrame == frameCount)
			{
				return _boardCached;
			}
			_boardCacheFrame = frameCount;
			Board instance = Board.Instance;
			_boardCached = (UnityEngine.Object)(object)instance != null && Lawnf.GetPlantCount((PlantType)8003, instance) > 0;
			return _boardCached;
		}
		catch
		{
			return false;
		}
	}

	internal static bool TryGetBehaviour(Plant plant, out HolyStarGatlingBehaviour behaviour)
	{
		behaviour = null;
		if (!IsOurPlant(plant))
		{
			return false;
		}
		behaviour = HolyStarGatlingBehaviour.TryGetBehaviour(plant);
		return behaviour != null;
	}

	internal static int ComputeDamage(Plant plant, int baseDamage)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)plant == null)
		{
			return baseDamage;
		}
		try
		{
			Board val = ((Entity)plant).board ?? Board.Instance;
			if ((UnityEngine.Object)(object)val != null && val.boardTag.rogueShooting)
			{
				return baseDamage;
			}
		}
		catch
		{
		}
		float num = baseDamage;
		try
		{
			if (plant.currentLightLevel > 0)
			{
				num += (float)(plant.currentLightLevel * 20);
			}
		}
		catch
		{
		}
		try
		{
			num *= 1f + (float)plant.magnetCount * 0.05f;
		}
		catch
		{
		}
		int starPowerLevel = GetStarPowerLevel();
		if (starPowerLevel >= 2)
		{
			num *= 3f;
		}
		else if (starPowerLevel == 1)
		{
			num *= 2f;
			num = Mathf.Min(num, 3000f);
		}
		else
		{
			num = Mathf.Min(num, 1800f);
		}
		return Mathf.Max(1, Mathf.RoundToInt(num));
	}

	public static int GetStarPowerLevel()
	{
		try
		{
			return Lawnf.TravelUltimateLevel((UltiBuff)9);
		}
		catch
		{
			return 0;
		}
	}

	public static bool HasMeteorShowerBuff()
	{
		try
		{
			return Lawnf.TravelUltimate((UltiBuff)8);
		}
		catch
		{
			return false;
		}
	}

	internal static void ConfigureBullet(Bullet bullet, SuperSnowGatling plant, int baseDamage)
	{
		if (!((UnityEngine.Object)(object)bullet == null) && !((UnityEngine.Object)(object)plant == null))
		{
			try
			{
				HolyStarTorch.ResetBulletState(bullet);
				bullet.Damage = ComputeDamage((Plant)(object)plant, baseDamage) + StarBulletMerge.TakePending((Plant)(object)plant);
				bullet.from = (Plant)(object)plant;
				bullet.fromType = (PlantType)8003;
			}
			catch
			{
			}
			TrackBullet(bullet);
		}
	}

	internal static void TrackBullet(Bullet bullet)
	{
		if ((UnityEngine.Object)(object)bullet == null)
		{
			return;
		}
		try
		{
			float time = Time.time;
			IntPtr pointer = ((Il2CppObjectBase)(object)bullet).Pointer;
			BulletSpawnTime[pointer] = time;
			Vector3 position = ((Component)(object)bullet).transform.position;
			BulletSpawnPosition[pointer] = new Vector2(position.x, position.y);
			PruneBulletTrackers(time);
		}
		catch
		{
		}
	}

	private static void PruneBulletTrackers(float now)
	{
		if (BulletSpawnTime.Count < 256)
		{
			return;
		}
		try
		{
			System.Collections.Generic.List<IntPtr> list = null;
			foreach (System.Collections.Generic.KeyValuePair<IntPtr, float> item in BulletSpawnTime)
			{
				if (now - item.Value > 8f)
				{
					if (list == null)
					{
						list = new System.Collections.Generic.List<IntPtr>();
					}
					list.Add(item.Key);
				}
			}
			if (list != null)
			{
				for (int i = 0; i < list.Count; i++)
				{
					BulletSpawnTime.Remove(list[i]);
					BulletSpawnPosition.Remove(list[i]);
				}
			}
		}
		catch
		{
		}
	}

	internal static void UnregisterBullet(Bullet bullet)
	{
		if (!((UnityEngine.Object)(object)bullet == null))
		{
			try
			{
				IntPtr pointer = ((Il2CppObjectBase)(object)bullet).Pointer;
				BulletSpawnTime.Remove(pointer);
				BulletSpawnPosition.Remove(pointer);
			}
			catch
			{
			}
			HolyStarTorch.ClearMark(bullet);
		}
	}

	internal static bool HasPassedShootPoint(Bullet bullet, Plant torch)
	{
		if ((UnityEngine.Object)(object)bullet == null)
		{
			return false;
		}
		try
		{
			IntPtr pointer = ((Il2CppObjectBase)(object)bullet).Pointer;
			if (!BulletSpawnTime.TryGetValue(pointer, out var value))
			{
				return true;
			}
			if (Time.time - value < 0.05f)
			{
				return false;
			}
			if (!BulletSpawnPosition.TryGetValue(pointer, out var value2))
			{
				return true;
			}
			Vector3 position = ((Component)(object)bullet).transform.position;
			Vector2 vector = new Vector2(position.x, position.y) - value2;
			if (vector.sqrMagnitude < 0.36f)
			{
				return false;
			}
			return vector.x >= 0.18f;
		}
		catch
		{
			return false;
		}
	}

	internal static void ResetLevelState()
	{
		BulletSpawnTime.Clear();
		BulletSpawnPosition.Clear();
		_boardCacheFrame = -1;
		SupernovaEndTime = 0f;
		HolyStarTorch.ResetLevelState();
	}

	internal static void TriggerSuperShoot(SuperSnowGatling plant)
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return;
		}
		try
		{
			plant.SuperShoot(5f);
		}
		catch (Exception ex)
		{
			HolyStarGatling.LogWarn("[终焉·撰星极帝机枪射手] 触发大招失败：" + ex.Message);
		}
	}

	internal static void TrySpawnUltimateMeteor()
	{
		try
		{
			Board instance = Board.Instance;
			if ((UnityEngine.Object)(object)instance != null)
			{
				instance.CreateUltimateMateorite();
			}
		}
		catch (Exception ex)
		{
			HolyStarGatling.LogWarn("[终焉·撰星极帝机枪射手] 召唤究极流星失败：" + ex.Message);
		}
	}

	internal static void SpawnSatellite(Plant owner)
	{
		try
		{
			if ((UnityEngine.Object)(object)owner == null)
			{
				return;
			}
			Board val = ((Entity)owner).board ?? Board.Instance;
			if ((UnityEngine.Object)(object)val == null)
			{
				return;
			}
			GameObject satellitePrototype = GetSatellitePrototype();
			if (satellitePrototype == null)
			{
				return;
			}
			EnsureSatelliteScale();
			GameObject gameObject = UnityEngine.Object.Instantiate(satellitePrototype);
			if (gameObject == null)
			{
				return;
			}
			gameObject.name = "HolyStarSatellite";
			gameObject.transform.SetParent(((Component)(object)val).transform, worldPositionStays: false);
			gameObject.SetActive(value: true);
			ForceVisible(gameObject);
			Transform transform = ResolveVisualAnchor(gameObject, out var source);
			HolyStarSatelliteBehaviour holyStarSatelliteBehaviour = gameObject.AddComponent<HolyStarSatelliteBehaviour>();
			if (holyStarSatelliteBehaviour != null)
			{
				holyStarSatelliteBehaviour.Init(owner, ComputeDamage(owner, 300), transform, _satelliteScale);
				if (HolyStarGatling.VerboseSatellite)
				{
					HolyStarGatling.LogInfo("[终焉·撰星极帝机枪射手] 卫星生成：缩放=" + _satelliteScale.x + " 视觉锚点=" + source + DescribeAnchor(transform));
				}
				if (transform == null)
				{
					HolyStarGatling.LogWarn("[终焉·撰星极帝机枪射手] 卫星层级：" + DumpChildNames(gameObject.transform, 2));
				}
			}
		}
		catch (Exception ex)
		{
			HolyStarGatling.LogWarn("[终焉·撰星极帝机枪射手] 召唤卫星失败：" + ex.Message);
		}
	}

	private static GameObject GetSatellitePrototype()
	{
		if (_satelliteProto != null)
		{
			return _satelliteProto;
		}
		if (_satelliteProtoFailed)
		{
			return null;
		}
		try
		{
			ResourcesManager resourcesManager = GameAPP.resourcesManager;
			if (resourcesManager == null || resourcesManager.plantPrefabs == null)
			{
				return null;
			}
			Il2CppSystem.Collections.Generic.Dictionary<PlantType, GameObject> plantPrefabs = resourcesManager.plantPrefabs;
			if (!plantPrefabs.ContainsKey((PlantType)311))
			{
				_satelliteProtoFailed = true;
				HolyStarGatling.LogWarn("[终焉·撰星极帝机枪射手] 找不到究极星辰大帝预制体，卫星不可用");
				return null;
			}
			GameObject gameObject = plantPrefabs[(PlantType)311];
			if (gameObject == null)
			{
				_satelliteProtoFailed = true;
				return null;
			}
			GameObject gameObject2 = null;
			UltimateHolyStar component = gameObject.GetComponent<UltimateHolyStar>();
			if ((UnityEngine.Object)(object)component != null)
			{
				gameObject2 = component.starWeapon;
			}
			if (gameObject2 == null)
			{
				gameObject2 = FindDeep(gameObject.transform, "StarWeapon");
			}
			if (gameObject2 == null)
			{
				_satelliteProtoFailed = true;
				HolyStarGatling.LogWarn("[终焉·撰星极帝机枪射手] 究极星辰大帝预制体里没有 StarWeapon，卫星不可用");
				return null;
			}
			_satelliteProto = gameObject2;
			if (HolyStarGatling.VerboseSatellite)
			{
				HolyStarGatling.LogInfo("[终焉·撰星极帝机枪射手] 卫星模板已就绪：" + gameObject2.name);
			}
			return _satelliteProto;
		}
		catch (Exception ex)
		{
			_satelliteProtoFailed = true;
			HolyStarGatling.LogWarn("[终焉·撰星极帝机枪射手] 取卫星模板失败：" + ex.Message);
			return null;
		}
	}

	private static void EnsureSatelliteScale()
	{
		if (_satelliteScaleResolved)
		{
			return;
		}
		_satelliteScaleResolved = true;
		try
		{
			ResourcesManager resourcesManager = GameAPP.resourcesManager;
			if (resourcesManager != null && resourcesManager.plantPrefabs != null && resourcesManager.plantPrefabs.ContainsKey((PlantType)311))
			{
				GameObject gameObject = resourcesManager.plantPrefabs[(PlantType)311];
				if (gameObject != null && gameObject.transform != null)
				{
					Vector3 localScale = gameObject.transform.localScale;
					if (localScale.x > 0.0001f && localScale.y > 0.0001f)
					{
						_satelliteScale = localScale;
						if (HolyStarGatling.VerboseSatellite)
						{
							HolyStarGatling.LogInfo("[终焉·撰星极帝机枪射手] 卫星缩放取自究极星辰大帝预制体根：" + localScale.x);
						}
						return;
					}
				}
			}
		}
		catch
		{
		}
		_satelliteScale = new Vector3(0.32f, 0.32f, 0.32f);
		HolyStarGatling.LogWarn("[终焉·撰星极帝机枪射手] 取不到大帝预制体根缩放，卫星回退到 " + 0.32f);
	}

	internal static void SuperChargeStrike(Plant plant)
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return;
		}
		try
		{
			Vector3 position = ((Component)(object)plant).transform.position;
			float x = position.x;
			float num = position.y + 0.5f;
			float num2 = 6.25f;
			int num3 = ComputeDamage(plant, 300);
			int thePlantRow = plant.thePlantRow;
			int num4 = 0;
			IDamageMaker val = ((Il2CppObjectBase)(object)plant).TryCast<IDamageMaker>();
			Board val2 = ((Entity)plant).board ?? Board.Instance;
			Il2CppSystem.Collections.Generic.List<Zombie> list = (((UnityEngine.Object)(object)val2 != null) ? val2.zombieArray : null);
			if (list == null)
			{
				return;
			}
			int count = list.Count;
			for (int i = 0; i < count; i++)
			{
				Zombie val3 = list[i];
				if ((UnityEngine.Object)(object)val3 == null)
				{
					continue;
				}
				try
				{
					if (!val3.isMindControlled && !val3.beforeDying && Mathf.Abs(val3.theZombieRow - thePlantRow) <= 1)
					{
						Vector3 position2 = ((Component)(object)val3).transform.position;
						float num5 = position2.x - x;
						float num6 = position2.y - num;
						if (!(num5 * num5 + num6 * num6 > num2))
						{
							((Entity)val3).TakeDamage(num3, val, (DamageType)1, (PlantType)8003, false);
							num4++;
						}
					}
				}
				catch
				{
				}
			}
			if (num4 <= 0 || !(Time.time - _superChargeFxAt >= 0.25f))
			{
				return;
			}
			_superChargeFxAt = Time.time;
			try
			{
				GameAPP.PlaySound(UnityEngine.Random.Range(0, 3), 0.5f, 1f);
			}
			catch
			{
			}
			try
			{
				ParticleManager instance = ParticleManager.Instance;
				if ((UnityEngine.Object)(object)instance != null)
				{
					instance.SetParticle((ParticleType)85, new Vector2(x, num), thePlantRow, true, 0f);
				}
			}
			catch
			{
			}
		}
		catch
		{
		}
	}

	internal static GameObject SpawnRedDwarf(Vector2 center)
	{
		try
		{
			GameObject satellitePrototype = GetSatellitePrototype();
			if (satellitePrototype == null)
			{
				return null;
			}
			EnsureSatelliteScale();
			GameObject gameObject = UnityEngine.Object.Instantiate(satellitePrototype);
			if (gameObject == null)
			{
				return null;
			}
			gameObject.name = "HolyStarRedDwarf";
			gameObject.transform.position = new Vector3(center.x, center.y, 0f);
			gameObject.transform.localScale = _satelliteScale * 0.8f;
			ForceVisible(gameObject);
			foreach (SpriteRenderer componentsInChild in gameObject.GetComponentsInChildren<SpriteRenderer>(includeInactive: true))
			{
				if (!(componentsInChild == null))
				{
					Color color = componentsInChild.color;
					float r = Mathf.Clamp01(color.r * 0.85f + 0.45f);
					componentsInChild.color = new Color(r, color.g * 0.3f, color.b * 0.2f, 1f);
				}
			}
			SortingGroup sortingGroup = gameObject.GetComponent<SortingGroup>();
			if (sortingGroup == null)
			{
				sortingGroup = gameObject.GetComponentInChildren<SortingGroup>(includeInactive: true);
			}
			if (sortingGroup != null)
			{
				sortingGroup.sortingLayerName = "particle11";
				sortingGroup.sortingOrder = 9000;
			}
			else
			{
				foreach (Renderer componentsInChild2 in gameObject.GetComponentsInChildren<Renderer>(includeInactive: true))
				{
					if (!(componentsInChild2 == null))
					{
						componentsInChild2.sortingLayerName = "particle11";
						componentsInChild2.sortingOrder = 9000;
					}
				}
			}
			return gameObject;
		}
		catch (Exception ex)
		{
			HolyStarGatling.LogWarn("[终焉·撰星极帝机枪射手] 红矮星创建失败：" + ex.Message);
			return null;
		}
	}

	private static void ForceVisible(GameObject root)
	{
		try
		{
			foreach (SpriteRenderer componentsInChild in root.GetComponentsInChildren<SpriteRenderer>(includeInactive: true))
			{
				if (!(componentsInChild == null))
				{
					componentsInChild.enabled = true;
					Color color = componentsInChild.color;
					if (color.a < 0.9f)
					{
						componentsInChild.color = new Color(color.r, color.g, color.b, 1f);
					}
				}
			}
		}
		catch
		{
		}
	}

	private static Transform ResolveVisualAnchor(GameObject root, out string source)
	{
		try
		{
			Transform transform = root.transform.Find("BigStar");
			if (transform != null)
			{
				source = "BigStar(直接子物体)";
				return transform;
			}
		}
		catch
		{
		}
		try
		{
			GameObject gameObject = FindDeep(root.transform, "BigStar");
			if (gameObject != null)
			{
				source = "BigStar(递归)";
				return gameObject.transform;
			}
		}
		catch
		{
		}
		try
		{
			Transform transform2 = null;
			float num = 0f;
			foreach (SpriteRenderer componentsInChild in root.GetComponentsInChildren<SpriteRenderer>(includeInactive: true))
			{
				if (!(componentsInChild == null) && !(componentsInChild.sprite == null))
				{
					Vector3 size = componentsInChild.bounds.size;
					float num2 = Mathf.Abs(size.x * size.y);
					if (num2 > num)
					{
						num = num2;
						transform2 = componentsInChild.transform;
					}
				}
			}
			if (transform2 != null)
			{
				source = "最大可见贴图(" + transform2.name + " " + num.ToString("F2") + ")";
				return transform2;
			}
		}
		catch
		{
		}
		source = "未找到（用原点）";
		return null;
	}

	private static string DescribeAnchor(Transform anchor)
	{
		if (anchor == null)
		{
			return "";
		}
		try
		{
			SpriteRenderer component = anchor.GetComponent<SpriteRenderer>();
			if (component == null)
			{
				return " [无 SpriteRenderer]";
			}
			Vector3 size = component.bounds.size;
			Color color = component.color;
			return " [sr=" + (component.enabled ? 1 : 0) + " a=" + color.a.ToString("F2") + " size=" + size.x.ToString("F2") + "x" + size.y.ToString("F2") + " active=" + (anchor.gameObject.activeInHierarchy ? 1 : 0) + "]";
		}
		catch
		{
			return "";
		}
	}

	private static string DumpChildNames(Transform root, int depth)
	{
		StringBuilder stringBuilder = new StringBuilder();
		try
		{
			DumpChildNamesCore(root, 0, depth, stringBuilder);
		}
		catch
		{
		}
		return stringBuilder.ToString();
	}

	private static void DumpChildNamesCore(Transform node, int level, int maxDepth, StringBuilder sb)
	{
		if (node == null || level > maxDepth)
		{
			return;
		}
		int childCount = node.childCount;
		for (int i = 0; i < childCount; i++)
		{
			Transform child = node.GetChild(i);
			if (!(child == null))
			{
				sb.Append((level == 0) ? "" : "  ").Append(child.name).Append("(a=")
					.Append(child.gameObject.activeSelf ? "1" : "0")
					.Append(") ");
				if (level < maxDepth)
				{
					DumpChildNamesCore(child, level + 1, maxDepth, sb);
				}
			}
		}
	}

	internal static GameObject FindDeep(Transform root, string name)
	{
		if (root == null)
		{
			return null;
		}
		try
		{
			if (root.name == name)
			{
				return root.gameObject;
			}
			int childCount = root.childCount;
			for (int i = 0; i < childCount; i++)
			{
				GameObject gameObject = FindDeep(root.GetChild(i), name);
				if (gameObject != null)
				{
					return gameObject;
				}
			}
		}
		catch
		{
		}
		return null;
	}

	internal static void SpawnSplitBullets(Plant owner, Vector2 pos, int damage)
	{
		if ((UnityEngine.Object)(object)owner == null)
		{
			return;
		}
		try
		{
			CreateBullet instance = CreateBullet.Instance;
			if ((UnityEngine.Object)(object)instance == null)
			{
				return;
			}
			for (int i = 0; i < 5; i++)
			{
				if (!StarBulletMerge.AllowSpawn(owner, damage))
				{
					continue;
				}
				float zAngle = (float)i * 72f;
				Bullet val = instance.SetBullet(pos.x, pos.y, owner.thePlantRow, (BulletType)249, (BulletMoveWay)0, false);
				if (!((UnityEngine.Object)(object)val == null))
				{
					try
					{
						((Component)(object)val).transform.Rotate(0f, 0f, zAngle);
						val.Damage = damage;
						val.from = owner;
						val.fromType = (PlantType)8003;
					}
					catch
					{
					}
					TrackBullet(val);
				}
			}
		}
		catch
		{
		}
	}

	internal static void TriggerSupernova(Plant plant)
	{
		if ((UnityEngine.Object)(object)plant == null || (UnityEngine.Object)(object)(((Entity)plant).board ?? Board.Instance) == null)
		{
			return;
		}
		Vector3 position = ((Component)(object)plant).transform.position;
		Vector2 center = new Vector2(position.x, position.y);
		HolyStarSupernova.Begin(plant, center, plant.thePlantRow);
		try
		{
			Il2CppSystem.Collections.Generic.List<Plant> allPlants = Lawnf.GetAllPlants();
			if (allPlants != null)
			{
				int count = allPlants.Count;
				for (int i = 0; i < count; i++)
				{
					Plant val = allPlants[i];
					if (!((UnityEngine.Object)(object)val == null))
					{
						try
						{
							val.GetShield(4000f);
						}
						catch
						{
						}
					}
				}
			}
		}
		catch
		{
		}
		SupernovaEndTime = Time.time + 5f;
	}
}
