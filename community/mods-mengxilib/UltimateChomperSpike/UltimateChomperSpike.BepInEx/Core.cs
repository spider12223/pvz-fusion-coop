using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace UltimateChomperSpike.BepInEx;

[BepInPlugin("wuxuanmengxi.ultimatechomperspike", "战神刺", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantID = 5246;

	public const int FusionA = 903;

	public const int FusionB = 17;

	public const int MaxHealth = 8000;

	public const int SunCost = 550;

	public const float Cooldown = 50f;

	public const float AttackInterval = 1.5f;

	public const int ExplodeDamage = 1800;

	public const int HealPerNearbyExplosion = 200;

	public const int MaxHealthMultiplier = 4;

	public const float OverhealthDrainRatePerSecond = 0.1f;

	public const int SwallowHitsRequired = 10;

	public const int SwallowHitsRequiredFast = 3;

	public const bool SwallowCarZombies = false;

	public const int BloodThirstyExplodeTimes = 3;

	public const int ShovelDropCard = 903;

	internal new static ManualLogSource Log;

	internal static GameObject PreviewGO;

	public override void Load()
	{
		Log = base.Log;
		Log.LogInfo("[战神刺] 插件加载中...");
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<UltimateChomperSpikeComponent>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "ultimatechomperspike" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			Log.LogError("[战神刺] 资源包 ultimatechomperspike 加载失败");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("UltimateChomperSpikePrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("UltimateChomperSpikePreview");
		if (asset == null)
		{
			Log.LogError("[战神刺] 预制体 UltimateChomperSpikePrefab 缺失");
			return;
		}
		PreviewGO = asset2;
		List<(int, int)> fusions = new List<(int, int)>
		{
			(903, 17),
			(17, 903)
		};
		CustomCore.RegisterCustomPlant<SpikeRock, UltimateChomperSpikeComponent>(5246, asset, asset2, fusions, 1.5f, 0f, 1800, 8000, 50f, 550);
		try
		{
			if (CustomCore.TypeMgrExtra.IsCaltrop != null && !CustomCore.TypeMgrExtra.IsCaltrop.Contains((PlantType)5246))
			{
				CustomCore.TypeMgrExtra.IsCaltrop.Add((PlantType)5246);
			}
		}
		catch (Exception ex)
		{
			Log.LogWarning("[战神刺] 注册地刺类型标记失败（可忽略）: " + ex.Message);
		}
		try
		{
			if (CustomCore.TypeMgrExtra.IsSpickRock != null && !CustomCore.TypeMgrExtra.IsSpickRock.Contains((PlantType)5246))
			{
				CustomCore.TypeMgrExtra.IsSpickRock.Add((PlantType)5246);
			}
		}
		catch (Exception ex2)
		{
			Log.LogWarning("[战神刺] 注册尖刺岩石标记失败（可忽略）: " + ex2.Message);
		}
		try
		{
			if (CustomCore.TypeMgrExtra.UncrashablePlants != null && !CustomCore.TypeMgrExtra.UncrashablePlants.Contains((PlantType)5246))
			{
				CustomCore.TypeMgrExtra.UncrashablePlants.Add((PlantType)5246);
			}
		}
		catch (Exception ex3)
		{
			Log.LogWarning("[战神刺] 注册防碾压标记失败（可忽略）: " + ex3.Message);
		}
		CustomCore.AddPlantAlmanacStrings(5246, "战神刺", "<color=#3D1400>作者：</color>梧萱梦汐X、橙源不是咸鱼\n<color=#3D1400>配方：</color><color=red>地刺←→铲子</color>\n<color=#3D1400>韧性：</color><color=red>8000</color>\n<color=#3D1400>阳光：</color><color=red>550</color>\n<color=#3D1400>冷却：</color><color=red>50秒</color>\n<color=#3D1400>特点：</color><color=red>\n①攻击造成一次樱桃爆炸\n②命中车类、血量低于50%的敌人10次后，触发与植物大嘴狙击相同的吞噬效果\n③自身受到附近樱桃爆炸回血200\n④免疫碾压\n⑤血量最高为4倍韧性；超过韧性的血量以每秒10%韧性的速率流失</color>\n<color=#3D1400>词条：</color><color=red>\n极速吞噬：命中吞噬的次数降低至三次\n嗜血如命：命中造成三次樱桃爆炸\n我是传奇：可吞噬的敌人类别内包括领袖，下一次造成的樱桃爆炸附加等于上次吞噬的敌人生命值的攻击力</color>\n\n<color=#3D1400>“冷知识，这不是区，也不是拖鞋……”</color>");
		Log.LogInfo("[战神刺] 插件加载完成，植物 ID: " + 5246);
	}
}
