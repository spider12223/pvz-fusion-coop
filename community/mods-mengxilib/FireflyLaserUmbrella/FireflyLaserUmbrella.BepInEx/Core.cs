using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MengxiLib.MelonLoader;
using UnityEngine;
using UnityEngine.Rendering;

namespace FireflyLaserUmbrella.BepInEx;

[BepInPlugin("inf75.fireflyumbrella", "FireflyUmbrella", "1.0")]
public class Core : BasePlugin
{
	private sealed class TrackedRedLine
	{
		public GameObject Root;

		public LineRenderer Line;

		public Transform EndFx;

		public Zombie Target;

		public Zombie LastTarget;

		public Vector3 CurrentEndPos;

		public bool HasEndPos;

		public float RetargetBlendLeft;
	}

	public static Core Instance;

	public static GameObject RedLightBallPrefab;

	public static GameObject RedLightLinePrefab;

	private static Material RedLineMaterialTemplate;

	public static int Buff1 = -1;

	public static int Buff2 = -1;

	private static readonly Dictionary<int, List<TrackedRedLine>> RedLinesByPlant = new Dictionary<int, List<TrackedRedLine>>();

	private static readonly Dictionary<int, Plant> RedLineOwners = new Dictionary<int, Plant>();

	private static readonly HashSet<int> BallAttachedPlants = new HashSet<int>();

	private const float RetargetBlendDuration = 0.18f;

	private static readonly List<Zombie> ValidZombieBuffer = new List<Zombie>(64);

	private static readonly List<Zombie> FreeZombieBuffer = new List<Zombie>(64);

	private static readonly HashSet<int> UsedZombieIdsBuffer = new HashSet<int>();

	private static readonly List<int> RemovePlantKeyBuffer = new List<int>(16);

	private static float nextHousekeepingAt = 0f;

	private const float HousekeepingInterval = 0.25f;

	private static float nextNoBoardSweepAt = 0f;

	private const float NoBoardSweepInterval = 1.5f;

	public override void Load()
	{
		try
		{
			Instance = this;
			HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
			ClassInjector.RegisterTypeInIl2Cpp<FireflyUmbrella>();
			AssetBundle assetBundle = null;
			bool isEnabled = true;
			try
			{
				assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "fireflylaserumbrella" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
				if (assetBundle == null)
				{
					Log.LogError("AssetBundle加载失败：返回null");
					return;
				}
				try
				{
					Log.LogInfo("=== AssetBundle资源列表 ===");
					foreach (UnityEngine.Object allAsset in assetBundle.LoadAllAssetsAsync().allAssets)
					{
						if (allAsset != null)
						{
							ManualLogSource log = Log;
							BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(12, 2, ref isEnabled);
							if (isEnabled)
							{
								bepInExInfoLogInterpolatedStringHandler.AppendLiteral("资源名称: ");
								bepInExInfoLogInterpolatedStringHandler.AppendFormatted(allAsset.name);
								bepInExInfoLogInterpolatedStringHandler.AppendLiteral(", 类型: ");
								bepInExInfoLogInterpolatedStringHandler.AppendFormatted(allAsset.GetType().Name);
							}
							log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
						}
					}
					Log.LogInfo("=== 资源列表结束 ===");
				}
				catch (Exception t)
				{
					ManualLogSource log2 = Log;
					BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(8, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExErrorLogInterpolatedStringHandler.AppendLiteral("列出资源时出错：");
						bepInExErrorLogInterpolatedStringHandler.AppendFormatted(t);
					}
					log2.LogError(bepInExErrorLogInterpolatedStringHandler);
				}
			}
			catch (Exception t2)
			{
				ManualLogSource log3 = Log;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler2 = new BepInExErrorLogInterpolatedStringHandler(16, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler2.AppendLiteral("AssetBundle加载异常：");
					bepInExErrorLogInterpolatedStringHandler2.AppendFormatted(t2);
				}
				log3.LogError(bepInExErrorLogInterpolatedStringHandler2);
				return;
			}
			try
			{
				AssetBundle assetBundle2 = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "laserumbrellaballline" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
				if (assetBundle2 != null)
				{
					RedLightBallPrefab = assetBundle2.GetAsset<GameObject>("RedLightBall");
					RedLightLinePrefab = assetBundle2.GetAsset<GameObject>("theRedLight");
					ManualLogSource log4 = Log;
					BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler2 = new BepInExInfoLogInterpolatedStringHandler(34, 2, ref isEnabled);
					if (isEnabled)
					{
						bepInExInfoLogInterpolatedStringHandler2.AppendLiteral("特效资源加载：RedLightBall=");
						bepInExInfoLogInterpolatedStringHandler2.AppendFormatted(RedLightBallPrefab != null);
						bepInExInfoLogInterpolatedStringHandler2.AppendLiteral(", theRedLight=");
						bepInExInfoLogInterpolatedStringHandler2.AppendFormatted(RedLightLinePrefab != null);
					}
					log4.LogInfo(bepInExInfoLogInterpolatedStringHandler2);
				}
				else
				{
					Log.LogWarning("未找到资源包 laserumbrellaballline，将使用旧的红线回退逻辑");
				}
			}
			catch (Exception ex)
			{
				ManualLogSource log5 = Log;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(28, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("加载 laserumbrellaballline 失败：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log5.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
			GameObject gameObject = null;
			try
			{
				GameObject asset = assetBundle.GetAsset<GameObject>("FireflyLaserUmbrellaPrefab");
				if (asset == null)
				{
					Log.LogError("无法从AssetBundle中找到FireflyLaserUmbrellaPrefab（返回null）");
					return;
				}
				if (asset.TryCast<GameObject>() == null)
				{
					ManualLogSource log6 = Log;
					BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler3 = new BepInExErrorLogInterpolatedStringHandler(46, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExErrorLogInterpolatedStringHandler3.AppendLiteral("FireflyLaserUmbrellaPrefab不是GameObject类型，实际类型：");
						bepInExErrorLogInterpolatedStringHandler3.AppendFormatted(asset.GetType().Name);
					}
					log6.LogError(bepInExErrorLogInterpolatedStringHandler3);
					return;
				}
				gameObject = asset.Cast<GameObject>();
				if (gameObject == null)
				{
					Log.LogError("转换GameObject失败");
					return;
				}
				gameObject.tag = "Plant";
				Log.LogInfo("Prefab加载成功");
			}
			catch (Exception t3)
			{
				ManualLogSource log7 = Log;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler4 = new BepInExErrorLogInterpolatedStringHandler(11, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler4.AppendLiteral("获取Prefab失败：");
					bepInExErrorLogInterpolatedStringHandler4.AppendFormatted(t3);
				}
				log7.LogError(bepInExErrorLogInterpolatedStringHandler4);
				return;
			}
			GameObject gameObject2 = null;
			try
			{
				GameObject asset2 = assetBundle.GetAsset<GameObject>("FireflyLaserUmbrellaPreview");
				if (asset2 == null)
				{
					Log.LogError("无法从AssetBundle中找到FireflyLaserUmbrellaPreview（返回null）");
					return;
				}
				if (asset2.TryCast<GameObject>() == null)
				{
					ManualLogSource log8 = Log;
					BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler5 = new BepInExErrorLogInterpolatedStringHandler(47, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExErrorLogInterpolatedStringHandler5.AppendLiteral("FireflyLaserUmbrellaPreview不是GameObject类型，实际类型：");
						bepInExErrorLogInterpolatedStringHandler5.AppendFormatted(asset2.GetType().Name);
					}
					log8.LogError(bepInExErrorLogInterpolatedStringHandler5);
					return;
				}
				gameObject2 = asset2.Cast<GameObject>();
				if (gameObject2 == null)
				{
					Log.LogError("转换GameObject失败");
					return;
				}
				gameObject2.tag = "Preview";
				Log.LogInfo("Preview加载成功");
			}
			catch (Exception t4)
			{
				ManualLogSource log9 = Log;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler6 = new BepInExErrorLogInterpolatedStringHandler(12, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler6.AppendLiteral("获取Preview失败：");
					bepInExErrorLogInterpolatedStringHandler6.AppendFormatted(t4);
				}
				log9.LogError(bepInExErrorLogInterpolatedStringHandler6);
				return;
			}
			try
			{
				CustomCore.RegisterCustomPlant<Umbrellaleaf, FireflyUmbrella>(573, gameObject, gameObject2, new List<(int, int)>(), 3f, 0f, 20, 4000, 7.5f, 300);
				try
				{
					Umbrellaleaf component = gameObject.GetComponent<Umbrellaleaf>();
					if ((UnityEngine.Object)(object)component != null)
					{
						((Plant)component).shoot = null;
						((Plant)component).shoot2 = null;
						try
						{
							((Plant)(object)component).FindShoot(gameObject.transform);
						}
						catch
						{
						}
						if (((Entity)component).axis == null)
						{
							Transform transform = gameObject.transform.Find("axis");
							if (transform == null)
							{
								((Entity)component).axis = gameObject.transform;
								Log.LogInfo("提示：未找到axis子对象，已使用prefab本身作为axis（功能正常，但建议在Unity中添加axis子对象）");
							}
							else
							{
								((Entity)component).axis = transform;
								Log.LogInfo("已找到并使用axis子对象");
							}
						}
						else
						{
							Log.LogInfo("axis字段已存在");
						}
						try
						{
							FieldInfo field = typeof(Umbrellaleaf).GetField("sortingGroup", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
							if (field != null)
							{
								if (!(field.GetValue(component) is SortingGroup))
								{
									SortingGroup sortingGroup = gameObject.GetComponent<SortingGroup>();
									if (sortingGroup == null)
									{
										sortingGroup = gameObject.AddComponent<SortingGroup>();
									}
									if (sortingGroup != null)
									{
										try
										{
											field.SetValue(component, sortingGroup);
											Log.LogInfo("sortingGroup字段初始化成功");
										}
										catch (Exception t5)
										{
											ManualLogSource log10 = Log;
											BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler2 = new BepInExWarningLogInterpolatedStringHandler(19, 1, ref isEnabled);
											if (isEnabled)
											{
												bepInExWarningLogInterpolatedStringHandler2.AppendLiteral("设置sortingGroup字段失败：");
												bepInExWarningLogInterpolatedStringHandler2.AppendFormatted(t5);
											}
											log10.LogWarning(bepInExWarningLogInterpolatedStringHandler2);
										}
									}
								}
								else
								{
									Log.LogInfo("sortingGroup字段已经有效");
								}
							}
						}
						catch (Exception t6)
						{
							ManualLogSource log11 = Log;
							BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler3 = new BepInExWarningLogInterpolatedStringHandler(21, 1, ref isEnabled);
							if (isEnabled)
							{
								bepInExWarningLogInterpolatedStringHandler3.AppendLiteral("初始化sortingGroup字段时出错：");
								bepInExWarningLogInterpolatedStringHandler3.AppendFormatted(t6);
							}
							log11.LogWarning(bepInExWarningLogInterpolatedStringHandler3);
						}
						ManualLogSource log12 = Log;
						BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler3 = new BepInExInfoLogInterpolatedStringHandler(17, 1, ref isEnabled);
						if (isEnabled)
						{
							bepInExInfoLogInterpolatedStringHandler3.AppendLiteral("Prefab初始化完成：axis=");
							bepInExInfoLogInterpolatedStringHandler3.AppendFormatted(((Entity)component).axis != null);
						}
						log12.LogInfo(bepInExInfoLogInterpolatedStringHandler3);
					}
					else
					{
						Log.LogWarning("Prefab中没有找到Umbrellaleaf组件，这不应该发生（RegisterCustomPlant应该已经添加了）");
					}
				}
				catch (Exception t7)
				{
					ManualLogSource log13 = Log;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler4 = new BepInExWarningLogInterpolatedStringHandler(22, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler4.AppendLiteral("Prefab初始化时出错（可能不影响功能）：");
						bepInExWarningLogInterpolatedStringHandler4.AppendFormatted(t7);
					}
					log13.LogWarning(bepInExWarningLogInterpolatedStringHandler4);
				}
				CustomCore.RegisterSuperSkill(573, (Plant _) => 1000, (Plant plant) =>
				{
					Umbrellaleaf val = (Umbrellaleaf)(object)((plant is Umbrellaleaf) ? plant : null);
					if ((UnityEngine.Object)(object)val != null && (UnityEngine.Object)(object)Board.Instance != null)
					{
						try
						{
							Vector3 position = ((Entity)plant).axis.position;
							foreach (Collider2D item in Physics2D.OverlapCircleAll(new Vector2(position.x, position.y), 3f))
							{
								if (item != null && item.gameObject.TryGetComponent<Zombie>(out var component2) && !component2.isMindControlled && (component2.theZombieRow == plant.thePlantRow || component2.theZombieRow == plant.thePlantRow - 1 || component2.theZombieRow == plant.thePlantRow + 1))
								{
									try
									{
										component2.KnockBack(1.5f * (float)((!((UnityEngine.Object)(object)val.UmbrellaPot != null)) ? 1 : 2), (Zombie.KnockBackReason)0);
									}
									catch
									{
									}
								}
							}
							try
							{
								FieldInfo field2 = typeof(Plant).GetField("flashCountDown", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
								if (field2 != null)
								{
									field2.SetValue(plant, 0f);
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
				});
				CustomCore.TypeMgrExtra.UmbrellaPlants.Add((PlantType)573);
				CustomCore.AddFusion(573, 937, 16);
				CustomCore.AddFusion(573, 16, 937);
				CustomCore.AddFusion(937, 573, 20);
				CustomCore.AddFusion(937, 20, 573);
				CustomCore.AddPlantAlmanacStrings(573, "流萤伞(573)", "流萤伞拥有攻击能力和免疫除机制杀的所有死亡方式\n<color=#3D1400>作者：梧萱梦汐X、NVAT</color>\n<color=#3D1400>特点：</color>\n<color=#3D1400>①在场时每1秒对场上随机僵尸施加红温，并在其位置释放爆炸（伤害1800）</color>\n<color=#3D1400>②免疫除机制杀的所有死亡方式</color>\n<color=#3D1400>③至多可以对四个僵尸目标释放爆炸</color>\n<color=#3D1400>④每秒为全场最多4个受伤植物回血2000点</color>\n<color=#3D1400>⑤无词条情况下每次攻击有10%的概率触发全屏火焰（伤害1800）</color>\n<color=#3D1400>⑥在场时禁止所有僵尸回血</color>\n<color=#3D1400>融合配方：流光仙萤伞+火爆辣椒（可反融合：火爆辣椒+流光仙萤伞）</color>\n<color=#3D1400>获取流光仙萤伞：流萤伞+路灯花（可反融合：路灯花+流萤伞）</color>\n<color=#3D1400>词条1：</color><color=red>点燃星海：每次攻击百分之百会触发全屏火爆辣椒效果</color>\n<color=#3D1400>词条2：</color><color=red>向死而生：攻击频率缩短为0.5秒，同时治疗量提升至6000</color>\n\n她是植物帝国最优秀的战士之一，但她出名的地方不在于战力的强大，而是能做出一手极其美味的烧烤，对此流萤伞表示，这都要归功于她的装备，在最小功率下正好能将烧烤做的极其美味，当然，最大功率下也能把所有僵尸做成烧烤。");
				Buff1 = CustomCore.RegisterCustomBuff("点燃星海：每次攻击百分之百会触发全屏火爆辣椒效果", (BuffType)1, () =>
				{
					Board instance = Board.Instance;
					return (UnityEngine.Object)(object)instance != null && instance.ObjectExist<Umbrellaleaf>();
				}, 0, (PlantType)573, 1, 0);
				Buff2 = CustomCore.RegisterCustomBuff("向死而生：攻击频率缩短为0.5秒，同时治疗量提升至6000", (BuffType)1, () =>
				{
					Board instance = Board.Instance;
					return (UnityEngine.Object)(object)instance != null && instance.ObjectExist<Umbrellaleaf>();
				}, 0, (PlantType)573, 1, 0);
				Log.LogInfo("流萤伞(573)注册成功（已添加FireflyUmbrella组件，支持多次弹开和金钱技能）");
			}
			catch (Exception t8)
			{
				ManualLogSource log14 = Log;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler7 = new BepInExErrorLogInterpolatedStringHandler(7, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler7.AppendLiteral("注册植物失败：");
					bepInExErrorLogInterpolatedStringHandler7.AppendFormatted(t8);
				}
				log14.LogError(bepInExErrorLogInterpolatedStringHandler7);
			}
		}
		catch (Exception t9)
		{
			ManualLogSource log15 = Log;
			bool isEnabled2 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler8 = new BepInExErrorLogInterpolatedStringHandler(7, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler8.AppendLiteral("插件加载失败：");
				bepInExErrorLogInterpolatedStringHandler8.AppendFormatted(t9);
			}
			log15.LogError(bepInExErrorLogInterpolatedStringHandler8);
		}
	}

	public static void TryAttachRedLightBall(Transform plantRoot)
	{
		if (plantRoot == null || RedLightBallPrefab == null)
		{
			return;
		}
		try
		{
			int instanceID = plantRoot.GetInstanceID();
			if (BallAttachedPlants.Contains(instanceID))
			{
				if (FindChildExactName(plantRoot, "_RedLightBall_Runtime") != null)
				{
					return;
				}
				BallAttachedPlants.Remove(instanceID);
			}
			if (FindChildExactName(plantRoot, "_RedLightBall_Runtime") != null)
			{
				BallAttachedPlants.Add(instanceID);
				return;
			}
			Transform transform = FindChildContains(plantRoot, "head") ?? FindChildContains(plantRoot, "Head");
			if ((object)transform == null)
			{
				transform = plantRoot;
			}
			Transform parent = transform;
			GameObject gameObject = UnityEngine.Object.Instantiate(RedLightBallPrefab, parent);
			if (!(gameObject == null))
			{
				gameObject.name = "_RedLightBall_Runtime";
				gameObject.SetActive(value: true);
				gameObject.transform.localPosition = Vector3.zero;
				gameObject.transform.localRotation = Quaternion.identity;
				BallAttachedPlants.Add(instanceID);
			}
		}
		catch
		{
		}
	}

	public static void BindRedLineToTarget(Plant plant, Zombie target, int slot)
	{
		if ((UnityEngine.Object)(object)plant == null || (UnityEngine.Object)(object)target == null || slot < 0 || ((Component)(object)plant).transform == null || ((Component)(object)target).transform == null)
		{
			return;
		}
		TryAttachRedLightBall(((Component)(object)plant).transform);
		int instanceID = ((UnityEngine.Object)(object)plant).GetInstanceID();
		RedLineOwners[instanceID] = plant;
		if (!RedLinesByPlant.TryGetValue(instanceID, out var value) || value == null)
		{
			value = new List<TrackedRedLine>();
			RedLinesByPlant[instanceID] = value;
		}
		while (value.Count <= slot)
		{
			value.Add(null);
		}
		TrackedRedLine trackedRedLine = value[slot];
		if (trackedRedLine == null || trackedRedLine.Root == null || trackedRedLine.Line == null)
		{
			trackedRedLine = CreateTrackedRedLine();
			if (trackedRedLine == null)
			{
				return;
			}
			value[slot] = trackedRedLine;
		}
		bool num = (UnityEngine.Object)(object)trackedRedLine.LastTarget != null && (UnityEngine.Object)(object)trackedRedLine.LastTarget != (UnityEngine.Object)(object)target;
		trackedRedLine.Target = target;
		trackedRedLine.LastTarget = target;
		if (num)
		{
			trackedRedLine.RetargetBlendLeft = 0.18f;
		}
		UpdateTrackedRedLinePosition(plant, trackedRedLine, target);
	}

	public static void UpdateTrackedRedLines(Plant plant)
	{
		if ((UnityEngine.Object)(object)plant == null || ((Component)(object)plant).transform == null || (UnityEngine.Object)(object)Board.Instance == null)
		{
			return;
		}
		int instanceID = ((UnityEngine.Object)(object)plant).GetInstanceID();
		if (!RedLinesByPlant.TryGetValue(instanceID, out var value) || value == null || value.Count == 0)
		{
			return;
		}
		FillValidZombies(ValidZombieBuffer);
		UsedZombieIdsBuffer.Clear();
		FreeZombieBuffer.Clear();
		foreach (TrackedRedLine item in value)
		{
			if (item == null || item.Root == null || item.Line == null)
			{
				continue;
			}
			if (!IsZombieValid(item.Target))
			{
				item.Target = null;
				continue;
			}
			int instanceID2 = ((UnityEngine.Object)(object)item.Target).GetInstanceID();
			if (UsedZombieIdsBuffer.Contains(instanceID2))
			{
				item.Target = null;
			}
			else
			{
				UsedZombieIdsBuffer.Add(instanceID2);
			}
		}
		for (int i = 0; i < ValidZombieBuffer.Count; i++)
		{
			Zombie val = ValidZombieBuffer[i];
			if (!((UnityEngine.Object)(object)val == null) && !UsedZombieIdsBuffer.Contains(((UnityEngine.Object)(object)val).GetInstanceID()))
			{
				FreeZombieBuffer.Add(val);
			}
		}
		foreach (TrackedRedLine item2 in value)
		{
			if (item2 == null || item2.Root == null || item2.Line == null)
			{
				continue;
			}
			if (!IsZombieValid(item2.Target))
			{
				Zombie val2 = null;
				if (FreeZombieBuffer.Count > 0)
				{
					int index = UnityEngine.Random.Range(0, FreeZombieBuffer.Count);
					val2 = FreeZombieBuffer[index];
					FreeZombieBuffer.RemoveAt(index);
				}
				if ((UnityEngine.Object)(object)item2.Target != (UnityEngine.Object)(object)val2 && (UnityEngine.Object)(object)item2.Target != null && (UnityEngine.Object)(object)val2 != null)
				{
					item2.RetargetBlendLeft = 0.18f;
				}
				item2.Target = val2;
				item2.LastTarget = val2;
			}
			if ((UnityEngine.Object)(object)item2.Target == null)
			{
				try
				{
					item2.Root.SetActive(value: false);
				}
				catch
				{
				}
				continue;
			}
			try
			{
				if (!item2.Root.activeSelf)
				{
					item2.Root.SetActive(value: true);
				}
			}
			catch
			{
			}
			UpdateTrackedRedLinePosition(plant, item2, item2.Target);
		}
	}

	public static void TickTrackedLineHousekeeping()
	{
		if ((UnityEngine.Object)(object)Board.Instance == null)
		{
			if (RedLinesByPlant.Count != 0 && !(Time.time < nextNoBoardSweepAt))
			{
				nextNoBoardSweepAt = Time.time + 1.5f;
				ClearAllTrackedRedLines();
			}
		}
		else if (!(Time.time < nextHousekeepingAt))
		{
			nextHousekeepingAt = Time.time + 0.25f;
			SweepOrphanTrackedRedLines();
		}
	}

	public static void ClearTrackedRedLines(Plant plant)
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return;
		}
		int instanceID = ((UnityEngine.Object)(object)plant).GetInstanceID();
		if (!RedLinesByPlant.TryGetValue(instanceID, out var value) || value == null)
		{
			return;
		}
		foreach (TrackedRedLine item in value)
		{
			if (item != null && !(item.Root == null))
			{
				try
				{
					UnityEngine.Object.Destroy(item.Root);
				}
				catch
				{
				}
			}
		}
		RedLinesByPlant.Remove(instanceID);
		RedLineOwners.Remove(instanceID);
	}

	public static void ClearAllTrackedRedLines()
	{
		if (RedLinesByPlant.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<int, List<TrackedRedLine>> item in RedLinesByPlant)
		{
			List<TrackedRedLine> value = item.Value;
			if (value == null)
			{
				continue;
			}
			foreach (TrackedRedLine item2 in value)
			{
				if (item2 != null && !(item2.Root == null))
				{
					try
					{
						UnityEngine.Object.Destroy(item2.Root);
					}
					catch
					{
					}
				}
			}
		}
		RedLinesByPlant.Clear();
		RedLineOwners.Clear();
	}

	private static void SweepOrphanTrackedRedLines()
	{
		if (RedLinesByPlant.Count == 0)
		{
			return;
		}
		RemovePlantKeyBuffer.Clear();
		foreach (KeyValuePair<int, List<TrackedRedLine>> item in RedLinesByPlant)
		{
			int key = item.Key;
			Plant val = (RedLineOwners.TryGetValue(key, out var value) ? value : null);
			if (!((UnityEngine.Object)(object)val == null) && !(((Component)(object)val).gameObject == null) && ((Component)(object)val).gameObject.activeInHierarchy && val.thePlantHealth > 0)
			{
				continue;
			}
			List<TrackedRedLine> value2 = item.Value;
			if (value2 != null)
			{
				foreach (TrackedRedLine item2 in value2)
				{
					if (item2 != null && !(item2.Root == null))
					{
						try
						{
							UnityEngine.Object.Destroy(item2.Root);
						}
						catch
						{
						}
					}
				}
			}
			RemovePlantKeyBuffer.Add(key);
		}
		for (int i = 0; i < RemovePlantKeyBuffer.Count; i++)
		{
			int key2 = RemovePlantKeyBuffer[i];
			RedLinesByPlant.Remove(key2);
			RedLineOwners.Remove(key2);
		}
	}

	private static TrackedRedLine CreateTrackedRedLine()
	{
		GameObject gameObject = null;
		try
		{
			if (RedLightLinePrefab != null)
			{
				gameObject = UnityEngine.Object.Instantiate(RedLightLinePrefab);
			}
			if (gameObject == null)
			{
				gameObject = new GameObject("RedLineEffect");
			}
			SanitizeBrokenRenderers(gameObject);
			LineRenderer lineRenderer = gameObject.GetComponent<LineRenderer>();
			if (lineRenderer == null)
			{
				lineRenderer = gameObject.GetComponentInChildren<LineRenderer>(includeInactive: true);
			}
			if (lineRenderer == null)
			{
				lineRenderer = gameObject.AddComponent<LineRenderer>();
			}
			ConfigureRedLineRenderer(lineRenderer);
			foreach (LineRenderer componentsInChild in gameObject.GetComponentsInChildren<LineRenderer>(includeInactive: true))
			{
				if (componentsInChild != null && componentsInChild != lineRenderer)
				{
					ConfigureRedLineRenderer(componentsInChild);
				}
			}
			lineRenderer.positionCount = 2;
			lineRenderer.useWorldSpace = true;
			lineRenderer.sortingOrder = 1000;
			lineRenderer.sortingLayerName = "Default";
			Transform endFx = FindEndFxTransform(gameObject.transform);
			return new TrackedRedLine
			{
				Root = gameObject,
				Line = lineRenderer,
				EndFx = endFx,
				Target = null
			};
		}
		catch
		{
			try
			{
				if (gameObject != null)
				{
					UnityEngine.Object.Destroy(gameObject);
				}
			}
			catch
			{
			}
			return null;
		}
	}

	private static void SanitizeBrokenRenderers(GameObject root)
	{
		if (root == null)
		{
			return;
		}
		try
		{
			Renderer[] array = root.GetComponentsInChildren<Renderer>(includeInactive: true);
			foreach (Renderer renderer in array)
			{
				if (!(renderer == null) && !(renderer is LineRenderer))
				{
					Material sharedMaterial = renderer.sharedMaterial;
					if (sharedMaterial == null || sharedMaterial.shader == null || IsBrokenShader(sharedMaterial.shader))
					{
						renderer.enabled = false;
					}
				}
			}
		}
		catch
		{
		}
	}

	private static bool IsBrokenShader(Shader shader)
	{
		if (shader == null)
		{
			return true;
		}
		string name = shader.name;
		if (!string.IsNullOrEmpty(name))
		{
			return name.IndexOf("InternalError", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return true;
	}

	private static void ConfigureRedLineRenderer(LineRenderer lineRenderer)
	{
		if (lineRenderer == null)
		{
			return;
		}
		lineRenderer.useWorldSpace = true;
		lineRenderer.positionCount = 2;
		lineRenderer.shadowCastingMode = ShadowCastingMode.Off;
		lineRenderer.receiveShadows = false;
		lineRenderer.alignment = LineAlignment.View;
		lineRenderer.numCapVertices = 8;
		lineRenderer.numCornerVertices = 4;
		lineRenderer.startWidth = 0.06f;
		lineRenderer.endWidth = 0.04f;
		Color color = new Color(1f, 0.15f, 0.08f, 0.95f);
		Color endColor = new Color(1f, 0.35f, 0.12f, 0.75f);
		lineRenderer.startColor = color;
		lineRenderer.endColor = endColor;
		Material redLineMaterial = GetRedLineMaterial();
		if (redLineMaterial != null)
		{
			Material material = (lineRenderer.material = new Material(redLineMaterial));
			if (material.HasProperty("_Color"))
			{
				material.SetColor("_Color", color);
			}
			if (material.HasProperty("_TintColor"))
			{
				material.SetColor("_TintColor", color);
			}
		}
		lineRenderer.sortingOrder = 1000;
		lineRenderer.sortingLayerName = "Default";
	}

	private static Material GetRedLineMaterial()
	{
		if (RedLineMaterialTemplate != null)
		{
			return RedLineMaterialTemplate;
		}
		Material material = TryBorrowVanillaLaserLineMaterial();
		if (material == null)
		{
			material = CreateFallbackLineMaterial(new Color(1f, 0.15f, 0.08f, 0.95f));
		}
		RedLineMaterialTemplate = material;
		return RedLineMaterialTemplate;
	}

	private static Material TryBorrowVanillaLaserLineMaterial()
	{
		try
		{
			if ((UnityEngine.Object)(object)Board.Instance != null)
			{
				Il2CppArrayBase<LaserUmbrella> componentsInChildren = ((Component)(object)Board.Instance).GetComponentsInChildren<LaserUmbrella>(true);
				if (componentsInChildren != null)
				{
					foreach (LaserUmbrella item in componentsInChildren)
					{
						if ((UnityEngine.Object)(object)item == null || item.theLightPrefab == null)
						{
							continue;
						}
						GameObject gameObject = UnityEngine.Object.Instantiate(item.theLightPrefab);
						if (!(gameObject == null))
						{
							LineRenderer componentInChildren = gameObject.GetComponentInChildren<LineRenderer>(includeInactive: true);
							if (componentInChildren != null && componentInChildren.sharedMaterial != null && componentInChildren.sharedMaterial.shader != null && !IsBrokenShader(componentInChildren.sharedMaterial.shader))
							{
								Material result = new Material(componentInChildren.sharedMaterial);
								UnityEngine.Object.Destroy(gameObject);
								return result;
							}
							UnityEngine.Object.Destroy(gameObject);
						}
					}
				}
			}
		}
		catch
		{
		}
		return null;
	}

	private static Material CreateFallbackLineMaterial(Color color)
	{
		Shader shader = Shader.Find("Sprites/Default") ?? Shader.Find("Unlit/Color");
		if (shader == null)
		{
			return null;
		}
		Material material = new Material(shader)
		{
			renderQueue = 3000
		};
		material.SetInt("_SrcBlend", 5);
		material.SetInt("_DstBlend", 1);
		material.SetInt("_ZWrite", 0);
		if (material.HasProperty("_Color"))
		{
			material.SetColor("_Color", color);
		}
		material.color = color;
		return material;
	}

	private static void UpdateTrackedRedLinePosition(Plant plant, TrackedRedLine tracked, Zombie target)
	{
		if ((UnityEngine.Object)(object)plant == null || tracked == null || tracked.Line == null || (UnityEngine.Object)(object)target == null)
		{
			return;
		}
		Vector3 position = new Vector3(((Component)(object)plant).transform.position.x, ((Component)(object)plant).transform.position.y + 0.9f, -1f);
		Vector3 vector = new Vector3(((Component)(object)target).transform.position.x, ((Component)(object)target).transform.position.y + 0.9f, -1f);
		if (!tracked.HasEndPos)
		{
			tracked.CurrentEndPos = vector;
			tracked.HasEndPos = true;
			tracked.RetargetBlendLeft = 0f;
		}
		else if (tracked.RetargetBlendLeft > 0f)
		{
			float t = 1f - Mathf.Exp(-20f * Time.deltaTime);
			tracked.CurrentEndPos = Vector3.Lerp(tracked.CurrentEndPos, vector, t);
			tracked.RetargetBlendLeft -= Time.deltaTime;
			if (tracked.RetargetBlendLeft <= 0f)
			{
				tracked.CurrentEndPos = vector;
			}
		}
		else
		{
			tracked.CurrentEndPos = vector;
		}
		try
		{
			tracked.Line.SetPosition(0, position);
			tracked.Line.SetPosition(1, tracked.CurrentEndPos);
		}
		catch
		{
		}
		if (!(tracked.EndFx != null))
		{
			return;
		}
		try
		{
			tracked.EndFx.position = tracked.CurrentEndPos;
		}
		catch
		{
		}
	}

	private static Transform FindEndFxTransform(Transform root)
	{
		if (root == null)
		{
			return null;
		}
		try
		{
			ParticleSystem componentInChildren = root.GetComponentInChildren<ParticleSystem>(includeInactive: true);
			if (componentInChildren != null)
			{
				return componentInChildren.transform;
			}
		}
		catch
		{
		}
		return null;
	}

	private static void FillValidZombies(List<Zombie> result)
	{
		if (result == null)
		{
			return;
		}
		result.Clear();
		try
		{
			if ((UnityEngine.Object)(object)Board.Instance == null)
			{
				return;
			}
			Il2CppArrayBase<Zombie> componentsInChildren = ((Component)(object)Board.Instance).GetComponentsInChildren<Zombie>();
			if (componentsInChildren == null)
			{
				return;
			}
			foreach (Zombie item in componentsInChildren)
			{
				if (IsZombieValid(item))
				{
					result.Add(item);
				}
			}
		}
		catch
		{
		}
	}

	private static bool IsZombieValid(Zombie z)
	{
		if (!((UnityEngine.Object)(object)z == null) && !(((Component)(object)z).gameObject == null) && ((Component)(object)z).gameObject.activeInHierarchy && !z.isMindControlled)
		{
			return z.theHealth > 0;
		}
		return false;
	}

	private static Transform FindChildContains(Transform root, string keyword)
	{
		if (root == null || string.IsNullOrEmpty(keyword))
		{
			return null;
		}
		for (int i = 0; i < root.childCount; i++)
		{
			Transform child = root.GetChild(i);
			if (!(child == null))
			{
				if (child.name.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return child;
				}
				Transform transform = FindChildContains(child, keyword);
				if (transform != null)
				{
					return transform;
				}
			}
		}
		return null;
	}

	private static Transform FindChildExactName(Transform root, string exactName)
	{
		if (root == null || string.IsNullOrEmpty(exactName))
		{
			return null;
		}
		for (int i = 0; i < root.childCount; i++)
		{
			Transform child = root.GetChild(i);
			if (!(child == null))
			{
				if (string.Equals(child.name, exactName, StringComparison.Ordinal))
				{
					return child;
				}
				Transform transform = FindChildExactName(child, exactName);
				if (transform != null)
				{
					return transform;
				}
			}
		}
		return null;
	}
}
