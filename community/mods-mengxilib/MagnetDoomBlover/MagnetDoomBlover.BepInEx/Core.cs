using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace MagnetDoomBlover.BepInEx;

[BepInPlugin("hengming.magnetdoomblover", "毁灭三叶草系列", "1.0.0")]
public class Core : BasePlugin
{
	public const int MagnetID = 5248;

	public const int BucketID = 5249;

	public const int JackboxID = 5250;

	public const int PortalID = 5251;

	public const int RecipeMagnetDoom = 1213;

	public const int RecipeDoomBlover = 1275;

	public const int ItemBucket = 4;

	public const int ItemJackbox = 7;

	internal new static ManualLogSource Log;

	public static readonly bool VerboseLog;

	internal static void LogV(string msg)
	{
		if (VerboseLog)
		{
			Log?.LogInfo(msg);
		}
	}

	public override void Load()
	{
		Log = base.Log;
		Log.LogInfo("[毁灭三叶草] 插件加载中...");
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<DoomBloverFamilyComponentBase>();
		ClassInjector.RegisterTypeInIl2Cpp<MagnetDoomBloverComponent>();
		ClassInjector.RegisterTypeInIl2Cpp<BucketDoomBloverComponent>();
		ClassInjector.RegisterTypeInIl2Cpp<JackboxDoomBloverComponent>();
		ClassInjector.RegisterTypeInIl2Cpp<PortalDoomBloverComponent>();
		ClassInjector.RegisterTypeInIl2Cpp<JackboxOrbitDriver>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "magnetdoomblover" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			Log.LogError("[毁灭三叶草] 资源包 magnetdoomblover 加载失败");
			return;
		}
		Register(assetBundle, "MagnetDoomBloverPrefab", "MagnetDoomBloverPreview", 5248, typeof(MagnetDoomBloverComponent), 300, 175f, new List<(int, int)>
		{
			(1213, 1275),
			(1275, 1213)
		});
		Register(assetBundle, "BucketDoomBloverPrefab", "BucketDoomBloverPreview", 5249, typeof(BucketDoomBloverComponent), 2000, 250f, new List<(int, int)>());
		Register(assetBundle, "JackboxDoomBloverPrefab", "JackboxDoomBloverPreview", 5250, typeof(JackboxDoomBloverComponent), 300, 250f, new List<(int, int)>());
		Register(assetBundle, "PortalDoomBloverPrefab", "PortalDoomBloverPreview", 5251, typeof(PortalDoomBloverComponent), 300, 250f, new List<(int, int)>());
		RegisterItemUpgrades();
		RegisterAlmanac();
		Log.LogInfo("[毁灭三叶草] 插件加载完成 —— ID 5248/5249/5250/5251");
	}

	private static void Register(AssetBundle ab, string prefabName, string previewName, int id, Type componentType, int health, float cost, List<(int, int)> fusions)
	{
		GameObject asset = ab.GetAsset<GameObject>(prefabName);
		GameObject asset2 = ab.GetAsset<GameObject>(previewName);
		if (asset == null || asset2 == null)
		{
			Log?.LogError("[毁灭三叶草] 资源缺失: " + prefabName + " / " + previewName);
			return;
		}
		MethodInfo methodInfo = typeof(CustomCore).GetMethods().FirstOrDefault((MethodInfo m) => m.Name == "RegisterCustomPlant" && m.IsGenericMethodDefinition && m.GetParameters().Length == 10);
		if (methodInfo == null)
		{
			Log?.LogError("[毁灭三叶草] 找不到 RegisterCustomPlant 泛型方法");
			return;
		}
		methodInfo.MakeGenericMethod(typeof(DoomBlover), componentType).Invoke(null, new object[10]
		{
			id,
			asset,
			asset2,
			fusions,
			0f,
			0f,
			180,
			health,
			30f,
			(int)cost
		});
		Log?.LogInfo("[毁灭三叶草] 已注册 " + prefabName + " → ID " + id);
	}

	private static void RegisterItemUpgrades()
	{
		try
		{
			CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)5248, (BucketType)0, (PlantType)5249);
			CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)5248, (BucketType)2, (PlantType)5250);
			CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)5248, (BucketType)11, (PlantType)5251);
			Log?.LogInfo("[毁灭三叶草] 掉落物升级配方已注册（铁桶/玩偶盒/时空碎片）");
		}
		catch (Exception ex)
		{
			Log?.LogWarning("[毁灭三叶草] 掉落物升级注册失败: " + ex.Message);
		}
	}

	private static void RegisterAlmanac()
	{
		AddAlmanac(5248, "磁力毁灭三叶草", "磁力毁灭菇 + 毁灭三叶草", "300", "175", "自身无任何特性，入场后不会消失。", "磁力毁灭三叶草什么也不做，只是站着。它管这叫「战略定力」。旁边的三叶草问它在等什么，它说：「等一个铁器。」");
		AddAlmanac(5249, "铁桶毁灭三叶草", "磁力毁灭三叶草 + 铁桶", "2000", "250", "入场后持续旋转10秒，共对全场僵尸造成1800点灰烬伤害（处于余烬状态时伤害翻倍），随后变回磁力毁灭三叶草。在其期间死亡的僵尸都有30%的概率掉落一个铁桶，没有死亡的僵尸获得铁桶标记，此时的僵尸血量增加1100，死亡时掉落一个铁桶。", "铁桶毁灭三叶草转起圈来像一台失控的洗衣机。它坚称这是「离心分离技术」——「你看，转得够快，铁桶自己就掉出来了。」物理学家对此表示沉默。");
		AddAlmanac(5250, "玩偶毁灭三叶草", "磁力毁灭三叶草 + 玩偶盒", "300", "250", "入场后持续旋转10秒，共对全场僵尸造成1800点灰烬伤害（处于余烬状态时伤害翻倍），随后变回磁力毁灭三叶草。在其期间死亡的僵尸都有20%的概率产生一次伤害为1800点，范围3×3的爆炸，没有死亡的僵尸获得玩偶标记，此时僵尸每5秒都有30%的概率产生一次敌方玩偶盒爆炸，死亡时产生一次我方玩偶盒爆炸\n<color=#3D1400>星辉：</color><color=red>种植时有" + 10 + "%的概率进入星辉状态。星辉状态下不会再变回磁力毁灭三叶草，并持续旋转不停下（基础形态的效果一直在生效）。此外每隔" + 10f + "秒产出一个环绕自己飞行的小丑盒子，随后将其掷向场上最靠左的僵尸，命中后在其位置引发一次" + 1800 + "点的小丑盒子范围爆炸（只对僵尸造成伤害）。", "玩偶毁灭三叶草认为爆炸是一门艺术，而它最引以为傲的，是每一声巨响之后，自己的队友一个都没少。");
		AddAlmanac(5251, "超时空毁灭三叶草", "磁力毁灭三叶草 + 时空碎片", "300", "250", "入场后持续旋转10秒，共对全场僵尸造成1800点灰烬伤害（处于余烬状态时伤害翻倍），随后变回磁力毁灭三叶草。并且在这期间，所有血量过半的僵尸将会死亡，没有死亡的僵尸获得300点传送状态，此时僵尸半血的时候将会直接死亡。", "超时空毁灭三叶草不承认自己杀死了僵尸，它说它们只是「被送到了另一个地方」。至于那个地方在哪里，它礼貌地拒绝透露。");
	}

	private static void AddAlmanac(int id, string name, string recipe, string toughness, string cost, string feature, string popcap)
	{
		try
		{
			string description = name + "\n\n<color=#3D1400>作者：</color><color=red>梧萱梦汐X、锤子</color>\n<color=#3D1400>配方：</color><color=red>" + recipe + "</color>\n<color=#3D1400>韧性：</color><color=red>" + toughness + "</color>\n<color=#3D1400>消耗：</color><color=red>" + cost + "</color>\n<color=#3D1400>冷却：</color><color=red>30秒</color>\n<color=#3D1400>特点：</color><color=red>" + feature + "</color>\n\n<color=#3D1400>" + popcap + "</color>\n";
			CustomCore.AddPlantAlmanacStrings(id, name + "(" + id + ")", description);
		}
		catch (Exception ex)
		{
			Log?.LogWarning("[毁灭三叶草] 图鉴注册失败(" + name + "): " + ex.Message);
		}
	}
}
