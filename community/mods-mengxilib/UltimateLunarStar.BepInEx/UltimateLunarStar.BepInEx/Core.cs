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
using MengxiLib.MelonLoader;
using UnityEngine;

namespace UltimateLunarStar.BepInEx;

[BepInPlugin("inf75.ultimatelunarstar", "UltimateLunarStar", "1.0")]
public class Core : BasePlugin
{
	public const int PlantID = 5083;

	public const int BulletID = 507;

	public const int RecipeA = 1104;

	public const int RecipeB = 955;

	public static AssetBundle AssetBundle;

	public static GameObject PlantPrefab;

	public static GameObject PlantPreview;

	public static GameObject BulletPrefab;

	public static GameObject LunarStarBombPrefab;

	public static GameObject BombCloudPrefab;

	public static GameObject IceDoomPrefab;

	public static int Buff1Id = -1;

	public static int Buff2Id = -1;

	public static float GlobalLunarStarBombCooldown = 0f;

	public const float LUNAR_STAR_BOMB_COOLDOWN = 15f;

	public const int LUNAR_STAR_BOMB_DAMAGE = 2700;

	public const int SPLIT_BULLET_COUNT = 60;

	public const int SPLIT_BULLET_DAMAGE = 300;

	public const int SMALL_METEOR_COUNT = 30;

	public static Core Instance { get; private set; }

	public static GameObject BulletPrefabPublic => BulletPrefab;

	public override void Load()
	{
		Instance = this;
		try
		{
			Log.LogInfo("UltimateLunarStar: 开始加载...");
			HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
			Log.LogInfo("UltimateLunarStar: Harmony补丁已应用");
			ClassInjector.RegisterTypeInIl2Cpp<UltimateLunarStarComponent>();
			Log.LogInfo("UltimateLunarStar: 植物组件已注册到Il2Cpp类型系统");
			ClassInjector.RegisterTypeInIl2Cpp<Bullet_UltimateLunarStar>();
			Log.LogInfo("UltimateLunarStar: 子弹组件已注册到Il2Cpp类型系统");
			ClassInjector.RegisterTypeInIl2Cpp<LunarStarBombBehaviour>();
			ClassInjector.RegisterTypeInIl2Cpp<SmallMeteorBehaviour>();
			ClassInjector.RegisterTypeInIl2Cpp<SmallMeteorCoroutineRunner>();
			ClassInjector.RegisterTypeInIl2Cpp<SplitBulletCoroutineRunner>();
			Log.LogInfo("UltimateLunarStar: 流星行为组件已注册到Il2Cpp类型系统");
			ClassInjector.RegisterTypeInIl2Cpp<LunarStarBulletMover>();
			Log.LogInfo("UltimateLunarStar: 子弹移动组件已注册到Il2Cpp类型系统");
			LoadPlant();
			Log.LogInfo("UltimateLunarStar: 插件加载完成");
		}
		catch (Exception ex)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(27, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("UltimateLunarStar: 插件加载失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log.LogError(bepInExErrorLogInterpolatedStringHandler);
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(25, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("UltimateLunarStar: 错误详情: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}

	private void LoadPlant()
	{
		try
		{
			Log.LogInfo("UltimateLunarStar: 开始加载植物资源...");
			AssetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "ultimatelunarstar" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
			if (AssetBundle == null)
			{
				Log.LogError("UltimateLunarStar: 无法加载AssetBundle");
				return;
			}
			Log.LogInfo("UltimateLunarStar: AssetBundle加载成功");
			PlantPrefab = AssetBundle.GetAsset<GameObject>("UltimateLunarStarPrefab");
			PlantPreview = AssetBundle.GetAsset<GameObject>("UltimateLunarStarPreview");
			BulletPrefab = AssetBundle.GetAsset<GameObject>("Bullet_ultimateLunarStar");
			LunarStarBombPrefab = AssetBundle.GetAsset<GameObject>("LunarStarBomb");
			BombCloudPrefab = AssetBundle.GetAsset<GameObject>("BombCloud");
			IceDoomPrefab = AssetBundle.GetAsset<GameObject>("IceDoom");
			if (PlantPrefab == null || PlantPreview == null)
			{
				Log.LogError("UltimateLunarStar: 无法从AssetBundle中读取预制体或预览图");
				return;
			}
			CustomCore.RegisterCustomPlant<UltimateStar, UltimateLunarStarComponent>(5083, PlantPrefab, PlantPreview, new List<(int, int)>
			{
				(1104, 955),
				(955, 1104)
			}, 1.5f, 0f, 200, 300, 20f, 500);
			Log.LogInfo("UltimateLunarStar: 植物注册成功");
			try
			{
				if (!CustomCore.TypeMgrExtra.IsMagnetPlants.Contains((PlantType)5083))
				{
					CustomCore.TypeMgrExtra.IsMagnetPlants.Add((PlantType)5083);
				}
				Log.LogInfo("UltimateLunarStar: 磁力植物类别注册成功");
			}
			catch (Exception ex)
			{
				ManualLogSource log = Log;
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(31, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("UltimateLunarStar: 注册磁力植物类别失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
			if (BulletPrefab != null)
			{
				CustomCore.RegisterCustomBullet<Bullet_ultimateStar>((BulletType)507, BulletPrefab);
				Log.LogInfo("UltimateLunarStar: 自定义子弹注册成功（使用 Bullet_ultimateStar）");
			}
			else
			{
				Log.LogWarning("UltimateLunarStar: 子弹预制体为空，无法注册自定义子弹");
			}
			CustomCore.RegisterSuperSkill(5083, (Plant plant) => 1000, (Plant plant) =>
			{
				UltimateLunarStarComponent component = ((Component)(object)plant).GetComponent<UltimateLunarStarComponent>();
				if (component != null)
				{
					component.UseUltimateSkill();
				}
			});
			RegisterBuffs();
			AddAlmanacStrings();
		}
		catch (Exception ex2)
		{
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler2 = new BepInExErrorLogInterpolatedStringHandler(27, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler2.AppendLiteral("UltimateLunarStar: 加载植物失败: ");
				bepInExErrorLogInterpolatedStringHandler2.AppendFormatted(ex2.Message);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler2);
			ManualLogSource log3 = Log;
			bool isEnabled3 = true;
			bepInExErrorLogInterpolatedStringHandler2 = new BepInExErrorLogInterpolatedStringHandler(25, 1, ref isEnabled3);
			if (isEnabled3)
			{
				bepInExErrorLogInterpolatedStringHandler2.AppendLiteral("UltimateLunarStar: 错误详情: ");
				bepInExErrorLogInterpolatedStringHandler2.AppendFormatted(ex2);
			}
			log3.LogError(bepInExErrorLogInterpolatedStringHandler2);
		}
	}

	private void RegisterBuffs()
	{
		try
		{
			Buff1Id = BuffCompat.RegisterCustomBuff("星月满天，月华星光：子弹数量增加至15颗；大招可以召唤4光照等级时的月神流星", (BuffType)1, () => Lawnf.GetPlantCount((PlantType)5083, Board.Instance) > 0, 0, (PlantType)5083, 1, BuffBgType.Day, (ZombieType)(-1), 421001, (PlantType)(-1), addProbability: false);
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(42, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("UltimateLunarStar: 词条1（星月满天，月华星光）注册成功，ID: ");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(Buff1Id);
			}
			log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			Buff2Id = BuffCompat.RegisterCustomBuff("射月者：子弹造成伤害时，额外对场上的随机2个僵尸造成50%的伤害；攻击间隔减少至0.5秒", (BuffType)1, () => Lawnf.GetPlantCount((PlantType)5083, Board.Instance) > 0, 0, (PlantType)5083, 1, BuffBgType.Day, (ZombieType)(-1), 421002, (PlantType)(-1), addProbability: false);
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(36, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("UltimateLunarStar: 词条2（射月者）注册成功，ID: ");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(Buff2Id);
			}
			log2.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		}
		catch (Exception ex)
		{
			ManualLogSource log3 = Log;
			bool isEnabled3 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(27, 1, ref isEnabled3);
			if (isEnabled3)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("UltimateLunarStar: 注册词条失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log3.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}

	private void AddAlmanacStrings()
	{
		try
		{
			string description = "\n<color=#3D1400>作者：</color><color=red>梧萱梦汐X、Dawgness_MF、NVAT、残破-樱流伞</color>\n<color=#3D1400>融合配方：</color><color=red>超级杨桃 + 究极月神卷心菜</color>\n<color=#3D1400>韧性：</color><color=red>300</color>\n<color=#3D1400>伤害：</color><color=red>200×5/1.5秒</color>\n<color=#3D1400>特点：</color>\n<color=red>①发射月神星星造成伤害，全场索敌（可对空）。对持有金属防具的僵尸造成的伤害翻倍</color>\n<color=red>②磁力系统内每一个植物提供8%增伤</color>\n<color=red>③光照等级每一级提供50点增伤</color>\n<color=red>④根据光照等级获得特殊增益</color>\n<color=red>⑤可以召唤月神流星，召唤月神流星时同时召唤月亮</color>\n\n<color=#3D1400>月神流星：</color>\n<color=red>冷却15秒，基础伤害2700，范围全图，落地时分裂出60个基础伤害300的月神星星，并为全场植物回复等同于其韧性上限10%的韧性（一次治疗的上限为10000），溢出部分转化为护盾（一次给予护盾的上限为10000）。如果植物当前血量大于韧性上限，则不会修改血量，治疗量全部转化为护盾。大小流星伤害 = 基础伤害 × 场上该植物数量。分裂出的星星可正常享受光照和磁力系统的增伤</color>\n\n<color=#3D1400>光照等级增益：</color>\n<color=red>1级：场上没有僵尸时也会攻击</color>\n<color=red>2级：治疗量翻倍，且无论是否溢出都会将治疗量的50%转化为护盾</color>\n<color=red>3级：月神流星及其分裂的子弹伤害增加100%</color>\n<color=red>4级：召唤月神流星时，额外在全场范围随机召唤30颗小流星，小流星落地会对3×3范围造成等同于5倍月亮星星的伤害（伤害同样受场上该植物数量影响）</color>\n\n<color=#3D1400>大招：</color>\n<color=red>消耗3000钱币，召唤两颗3光照等级时的月神流星并召唤月亮（词条①时召唤4光照等级）</color>\n\n<color=#3D1400>词条：</color>\n<color=red>①星月满天，月华星光：子弹数量增加至15颗；大招可以召唤4光照等级时的月神流星</color>\n<color=red>②射月者：子弹造成伤害时，额外对场上的随机2个僵尸造成50%的伤害；攻击间隔减少至0.5秒</color>\n\n<color=#3D1400>宝开语：</color>\n<color=red>就像超级杨桃和流光杨桃一样，终极星萤月桃同样向往着那高悬着明星与皓月的深空。为此她甚至找到了究极月神卷心菜，询问是否能送给她一颗月亮。对于这种如此天真的问题，究极月神卷心菜只是笑了笑——“孩子，何必向往明月？你已足够闪耀，无需去仰望那些比你还黯淡的东西。”</color>";
			CustomCore.AddPlantAlmanacStrings(5083, "终极星萤月桃", description);
			Log.LogInfo("UltimateLunarStar: 图鉴字符串添加成功");
		}
		catch (Exception ex)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(30, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("UltimateLunarStar: 添加图鉴字符串失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}
}
