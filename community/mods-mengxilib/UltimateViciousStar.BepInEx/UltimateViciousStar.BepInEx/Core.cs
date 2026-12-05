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
using Il2CppSystem.Collections.Generic;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace UltimateViciousStar.BepInEx;

[BepInPlugin("ultimateviciousstar.bepinex", "UltimateViciousStar", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantID = 5116;

	public const int BulletID = 51161;

	public const int BaseStarDamage = 120;

	public const float StarTrackRangeSearchInterval = 0.15f;

	public const float BombDropRadius = 2.5f;

	public const int SplitBulletTotal = 180;

	public const int SplitBulletRingCount = 3;

	public const int SplitBulletPerRing = 60;

	public const float BaseGlobalBombCooldown = 30f;

	public static float GlobalBombCooldown = 0f;

	public static int LastGlobalBombFrame = -1;

	public static int BuffSacrificeFuryLv1 = -1;

	public static int BuffSacrificeFuryLv2 = -1;

	public static int BuffFreneticFury = -1;

	public static int BuffBoneSynergy = -1;

	public static AssetBundle AssetBundle;

	public static GameObject PlantPrefab;

	public static GameObject PlantPreview;

	public static GameObject BulletPrefab;

	public static GameObject BombPrefab;

	public static GameObject BombCloudPrefab;

	public static GameObject ViciousBombParticlePrefab;

	public static BulletType GetBulletType()
	{
		return (BulletType)51161;
	}

	public static PlantType GetPlantType()
	{
		return (PlantType)5116;
	}

	public override void Load()
	{
		try
		{
			HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		}
		catch (Exception t)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(37, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[UltimateViciousStar] Harmony 初始化失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(t);
			}
			log.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
		try
		{
			ClassInjector.RegisterTypeInIl2Cpp<UltimateViciousStarComponent>();
			ClassInjector.RegisterTypeInIl2Cpp<ViciousStarBulletMover>();
			ClassInjector.RegisterTypeInIl2Cpp<ViciousStarBombBehaviour>();
		}
		catch (Exception t2)
		{
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler2 = new BepInExErrorLogInterpolatedStringHandler(36, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler2.AppendLiteral("[UltimateViciousStar] 注册Il2Cpp类型失败: ");
				bepInExErrorLogInterpolatedStringHandler2.AppendFormatted(t2);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler2);
		}
		try
		{
			LoadAssetsAndRegister();
		}
		catch (Exception t3)
		{
			ManualLogSource log3 = Log;
			bool isEnabled3 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler3 = new BepInExErrorLogInterpolatedStringHandler(47, 1, ref isEnabled3);
			if (isEnabled3)
			{
				bepInExErrorLogInterpolatedStringHandler3.AppendLiteral("[UltimateViciousStar] LoadAssetsAndRegister失败: ");
				bepInExErrorLogInterpolatedStringHandler3.AppendFormatted(t3);
			}
			log3.LogError(bepInExErrorLogInterpolatedStringHandler3);
		}
	}

	private void LoadAssetsAndRegister()
	{
		AssetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "ultimateviciousstar" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (AssetBundle == null)
		{
			Log.LogError("[UltimateViciousStar] AssetBundle 为 null，终止加载");
			return;
		}
		PlantPrefab = AssetBundle.GetAsset<GameObject>("UltimateViciousStarPrefab");
		PlantPreview = AssetBundle.GetAsset<GameObject>("UltimateViciousStarPreview");
		BulletPrefab = AssetBundle.GetAsset<GameObject>("Bullet_ultimateViciousStar");
		BombPrefab = AssetBundle.GetAsset<GameObject>("ViciousStarBomb");
		ViciousBombParticlePrefab = AssetBundle.GetAsset<GameObject>("ViciousBombParticle");
		if (PlantPrefab == null || PlantPreview == null || BulletPrefab == null || BombPrefab == null)
		{
			Log.LogError("[UltimateViciousStar] 读取AssetBundle关键prefab失败，请检查资源名是否匹配：UltimateViciousStarPrefab/UltimateViciousStarPreview/Bullet_ultimateViciousStar/ViciousStarBomb");
			return;
		}
		CustomCore.RegisterCustomPlant<UltimateStar, UltimateViciousStarComponent>(5116, PlantPrefab, PlantPreview, new System.Collections.Generic.List<(int, int)>
		{
			(1094, 1277),
			(1277, 1094)
		}, 1.5f, 0f, 120, 300, 30f, 500);
		try
		{
			if (!CustomCore.TypeMgrExtra.IsMagnetPlants.Contains((PlantType)5116))
			{
				CustomCore.TypeMgrExtra.IsMagnetPlants.Add((PlantType)5116);
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(39, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[UltimateViciousStar] 注册磁力植物类别失败（可忽略）: ");
				bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
		}
		CustomCore.RegisterCustomBullet<Bullet_ultimateStar>((BulletType)51161, BulletPrefab);
		RegisterBuffs();
		AddAlmanacStrings();
		Log.LogInfo("[UltimateViciousStar] 插件加载完成");
	}

	private void AddAlmanacStrings()
	{
		try
		{
			CustomCore.AddPlantAlmanacStrings(5116, "究极恶孽杨桃", "究极恶孽杨桃\n\n<color=#3D1400>作者：</color><color=red>梧萱梦汐X、铭师呀、肥坨饿弱</color>\n<color=#3D1400>融合配方：</color><color=red>小丑杨桃+毁灭杨桃</color>\n<color=#3D1400>伤害：</color><color=red>120</color>\n<color=#3D1400>特点：</color>\n<color=red>①每1.5秒发射5颗追踪的究极玩偶星星，子弹命中后造成随机范围无衰减的爆炸</color>\n\n<color=red>②每次攻击吸取场上血量最高的植物当前血量上限10%的血量（抽取量至少1），提高其50伤害，上限为200；到达上限后吸取植物血量的概率变为50%，且抽取的血量×50%，并暂时提高100伤害（仅本次攻击生效）</color>\n\n<color=red>③可以通过磁力链增伤：增伤上限为60（献祭狂怒1级变120，2级磁力无上限；抽血增伤上限固定400）</color>\n\n<color=red>④每30秒召唤天降陨星，对全场造成1800伤害，分裂出180颗伤害100的究极玩偶星星</color>\n\n\n<color=#3D1400>词条：</color>\n献祭狂怒：磁力系统增加上限与抽血增伤上限×2（1级：磁力上限120、抽血上限400；2级：磁力无上限、抽血上限固定400）\n\n极速狂乱：每次攻击速度随机（最低0.1秒每次，最高1秒每次），且抽取生命的植物会一次性发射3颗究极玩偶星星\n\n陨身糜骨：与究极杨桃大帝在同一磁力链时，流星坠落伤害互相提升（取双方子弹伤害最高者的伤害×10），双方数量会降低流星冷却（每有一对-1秒），同时还会附带同等伤害的流星\n");
		}
		catch (Exception t)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(33, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[UltimateViciousStar] 添加图鉴字符串失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(t);
			}
			log.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}

	private void RegisterBuffs()
	{
		try
		{
			BuffSacrificeFuryLv2 = CustomCore.RegisterCustomBuff("献祭狂怒：磁力系统增加上限与抽血增伤上限×2（1级：磁力上限120、抽血上限400；2级：磁力无上限、抽血上限固定400）", (BuffType)1, () => (UnityEngine.Object)(object)Board.Instance != null && Lawnf.GetPlantCount((PlantType)5116, Board.Instance) > 0, 0, (PlantType)5116, 2, 0);
			BuffFreneticFury = CustomCore.RegisterCustomBuff("极速狂乱：每次攻击速度随机（0.1~1秒）；被抽取生命的植物会一次性发射3颗究极玩偶星星", (BuffType)1, () => (UnityEngine.Object)(object)Board.Instance != null && Lawnf.GetPlantCount((PlantType)5116, Board.Instance) > 0, 0, (PlantType)5116, 1, 0);
			BuffBoneSynergy = CustomCore.RegisterCustomBuff("陨身糜骨：与究极杨桃大帝在同一磁力链时，流星坠落伤害互相提升（取双方子弹伤害最高者的伤害×10），双方数量会降低流星冷却（每有一对-1秒），同时还会附带同等伤害的流星", (BuffType)1, () => (UnityEngine.Object)(object)Board.Instance != null && Lawnf.GetPlantCount((PlantType)5116, Board.Instance) > 0, 0, (PlantType)5116, 1, 0);
		}
		catch (Exception t)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(30, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[UltimateViciousStar] 注册词条失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(t);
			}
			log.LogError(bepInExErrorLogInterpolatedStringHandler);
			BuffSacrificeFuryLv1 = (BuffSacrificeFuryLv2 = (BuffFreneticFury = (BuffBoneSynergy = -1)));
		}
	}

	public static int ComputeMagnetBonusCapDamage(bool sacrificeLv2)
	{
		if (sacrificeLv2)
		{
			return int.MaxValue;
		}
		if (!IsSacrificeUnlocked())
		{
			return 60;
		}
		return 120;
	}

	public static bool IsBoneSynergyUnlocked()
	{
		if (BuffBoneSynergy >= 0)
		{
			return Lawnf.TravelAdvanced((AdvBuff)BuffBoneSynergy);
		}
		return false;
	}

	private static int GetSacrificeFuryLevel()
	{
		try
		{
			if (BuffSacrificeFuryLv2 >= 0)
			{
				return MultiLevelBuff.TravelCustomBuffLevel((BuffType)1, BuffSacrificeFuryLv2);
			}
		}
		catch
		{
		}
		if (BuffSacrificeFuryLv2 >= 0 && Lawnf.TravelAdvanced((AdvBuff)BuffSacrificeFuryLv2))
		{
			return 1;
		}
		return 0;
	}

	public static bool IsSacrificeLv2Unlocked()
	{
		return GetSacrificeFuryLevel() == 2;
	}

	public static bool IsSacrificeUnlocked()
	{
		return GetSacrificeFuryLevel() >= 1;
	}

	public static bool IsSacrificeLv1Unlocked()
	{
		return GetSacrificeFuryLevel() >= 1;
	}

	public static int GetBlood50Cap()
	{
		if (!IsSacrificeLv1Unlocked())
		{
			return 200;
		}
		return 400;
	}

	public static System.Collections.Generic.List<Plant> GetMagnetChainPlants(Plant plant)
	{
		try
		{
			Il2CppSystem.Collections.Generic.List<Plant> plants = MagnetSystem.GetPlants(plant);
			System.Collections.Generic.List<Plant> list = new System.Collections.Generic.List<Plant>();
			if (plants == null)
			{
				return list;
			}
			for (int i = 0; i < plants.Count; i++)
			{
				list.Add(plants[i]);
			}
			return list;
		}
		catch
		{
			return new System.Collections.Generic.List<Plant>();
		}
	}

	public static (int, int) CountEvilAndEmperorInSameChain(Plant anyPlantInChain)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Invalid comparison between Unknown and I4
		System.Collections.Generic.List<Plant> magnetChainPlants = GetMagnetChainPlants(anyPlantInChain);
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < magnetChainPlants.Count; i++)
		{
			Plant val = magnetChainPlants[i];
			if (!((UnityEngine.Object)(object)val == null) && !val.isCrashed)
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
		return (num, num2);
	}

	public static int ComputeHighestBulletDamageInChain(Plant anyPlantInChain)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Invalid comparison between Unknown and I4
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Invalid comparison between Unknown and I4
		System.Collections.Generic.List<Plant> magnetChainPlants = GetMagnetChainPlants(anyPlantInChain);
		int a = 0;
		for (int i = 0; i < magnetChainPlants.Count; i++)
		{
			Plant val = magnetChainPlants[i];
			if ((UnityEngine.Object)(object)val == null || ((Component)(object)val).gameObject == null || val.isCrashed || val.dying)
			{
				continue;
			}
			if ((int)val.thePlantType == 5116)
			{
				try
				{
					UltimateViciousStarComponent component = ((Component)(object)val).gameObject.GetComponent<UltimateViciousStarComponent>();
					if (component != null)
					{
						a = Mathf.Max(a, component.GetCurrentBulletDamage());
					}
				}
				catch
				{
				}
			}
			else if ((int)val.thePlantType == 909)
			{
				try
				{
					float num = (float)val.magnetCount * 0.05f + 1f;
					float num2 = (float)val.currentLightLevel * 20f;
					float b = num * ((float)val.attackDamage + num2);
					int b2 = Mathf.RoundToInt(Mathf.Min(300f, b));
					a = Mathf.Max(a, b2);
				}
				catch
				{
				}
			}
		}
		return Mathf.Max(a, 120);
	}

	public static int GetBoneSynergyCooldownReductionSeconds(Plant anyPlantInChain)
	{
		var (val, val2) = CountEvilAndEmperorInSameChain(anyPlantInChain);
		return Math.Min(val, val2);
	}
}
