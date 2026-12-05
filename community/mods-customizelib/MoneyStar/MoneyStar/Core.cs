using Object = UnityEngine.Object;
using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using CustomizeLib.MelonLoader;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace MoneyStar;

[BepInPlugin("MoneyStar", "MoneyStar", "1.0.0")]
public class Core : BasePlugin
{
	public static int Buff1 { get; set; }

	public static int Buff2 { get; set; }

	public override void Load()
	{
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		Console.OutputEncoding = Encoding.UTF8;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly(), (string)null);
		ClassInjector.RegisterTypeInIl2Cpp<GoldStar>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "goldstar");
		CustomCore.RegisterCustomPlant<StarFruit, GoldStar>(GoldStar.PlantID, Extensions.GetAsset<GameObject>(assetBundle, "GoldStarPrefab"), Extensions.GetAsset<GameObject>(assetBundle, "GoldStarPreview"), new System.Collections.Generic.List<(int, int)>
		{
			(23, 1140),
			(1140, 23)
		}, 1.5f, 0f, 60, 1000, 20f, 175);
		CustomCore.AddPlantAlmanacStrings(GoldStar.PlantID, "金币杨桃(" + GoldStar.PlantID + ")", "金币杨桃向5个方向发射追踪金币。\n<color=blue>杨桃版联动植物</color>\n\n<color=#3D1400>作者:</color><color=red>慕容孤晴</color>\n<color=#3D1400>杨桃版作者:</color><color=red>光明小桃</color>\n<color=#3D1400>伤害:</color><color=red>60×5/1.5秒</color>\n<color=#3D1400>特点:</color><color=red>发射的金币全场索敌最近的僵尸，击中僵尸可获得30金钱，被啃咬时对啃咬者造成真伤反伤</color>\n<color=#3D1400>大招:</color><color=red>消耗3000金钱，冷却2秒。回复1倍韧性血量，对全场僵尸永久赋予1层中毒状态(铜臭，可叠加)</color>\n<color=#3D1400>升级消耗:</color><color=red>3000金钱，附赠一次大招</color>\n<color=#3D1400>融合配方:</color><color=red>杨桃+双子金盏花</color>\n\n<color=#3D1400>老登，爆点金币！！！</color>\n");
		CustomCore.RegisterSuperSkill(-2015, (Func<Plant, int>)((Plant plant) => 3000), (Action<Plant>)((Plant plant) =>
		{
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			plant.Die((Plant.DieReason)0);
			CreatePlant.Instance.SetPlant(plant.thePlantColumn, plant.thePlantRow, (PlantType)(-2016), (Plant)null, default(Vector2), false, true, (Plant)null);
			var enumerator = Board.Instance.zombieArray.GetEnumerator();
			while (enumerator.MoveNext())
			{
				Zombie current = enumerator.Current;
				if ((Object)(object)current != (Object)null)
				{
					current.SetPoison(1E+19f);
				}
			}
		}), 1000);
		CustomCore.RegisterSuperSkill(-2016, (Func<Plant, int>)((Plant plant) => 3000), (Action<Plant>)((Plant plant) =>
		{
			var enumerator = Board.Instance.zombieArray.GetEnumerator();
			while (enumerator.MoveNext())
			{
				Zombie current = enumerator.Current;
				if ((Object)(object)current != (Object)null)
				{
					current.SetPoison(1E+19f);
				}
			}
		}), 1000);
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly(), (string)null);
		ClassInjector.RegisterTypeInIl2Cpp<SilverStar>();
		AssetBundle assetBundle2 = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "silverstar");
		CustomCore.RegisterCustomPlant<StarFruit, SilverStar>(SilverStar.PlantID, Extensions.GetAsset<GameObject>(assetBundle2, "SilverStarPrefab"), Extensions.GetAsset<GameObject>(assetBundle2, "SilverStarPreview"), new System.Collections.Generic.List<(int, int)>
		{
			(23, 31),
			(31, 23)
		}, 1.5f, 0f, 30, 300, 20f, 150);
		CustomCore.AddPlantAlmanacStrings(SilverStar.PlantID, "银币杨桃(" + SilverStar.PlantID + ")", "银币杨桃向5个方向发射追踪银币。\n<color=blue>杨桃版联动植物</color>\n\n<color=#3D1400>作者:</color><color=red>慕容孤晴</color>\n<color=#3D1400>杨桃版作者:</color><color=red>光明小桃</color>\n<color=#3D1400>伤害:</color><color=red>30×5/1.5秒</color>\n<color=#3D1400>特点:</color><color=red>发射的银币全场索敌最近的僵尸，击中僵尸可获得10金钱，被啃咬时对啃咬者造成真伤反伤</color>\n<color=#3D1400>融合配方:</color><color=red>杨桃+金盏花</color>\n\n<color=#3D1400>撒币撒的多了自然就强大了！！！</color>\n");
		ClassInjector.RegisterTypeInIl2Cpp<DiamondStar>();
		AssetBundle assetBundle3 = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "diamondstar");
		CustomCore.RegisterCustomBullet<Bullet_silverCoin>((BulletType)(-2017), Extensions.GetAsset<GameObject>(assetBundle3, "Bullet_Diamond"));
		CustomCore.RegisterCustomPlant<StarFruit, DiamondStar>(DiamondStar.PlantID, Extensions.GetAsset<GameObject>(assetBundle3, "DiamondStarPrefab"), Extensions.GetAsset<GameObject>(assetBundle3, "DiamondStarPreview"), new System.Collections.Generic.List<(int, int)>(4)
		{
			(-2015, -2016),
			(-2016, -2015),
			(932, 23),
			(23, 932)
		}, 1.5f, 0f, 150, 1000, 20f, 325);
		Buff1 = CustomCore.RegisterCustomBuff("究极星空：钻石杨桃召唤的超级流星变为究极流星", (BuffType)1, (Func<bool>)(() => true), 5000, (PlantType)(-2017), 1, default(BuffBgType));
		Buff2 = CustomCore.RegisterCustomBuff("卖命之钱：被啃咬时额外生成(掉落)2钻石,并有千分之四的概率掉落钻石模仿者卡片", (BuffType)1, (Func<bool>)(() => true), 5000, (PlantType)(-2017), 1, default(BuffBgType));
		CustomCore.AddPlantAlmanacStrings(DiamondStar.PlantID, "钻石杨桃(" + DiamondStar.PlantID + ")", "钻石杨桃向5个方向发射追踪钻石。\n<color=blue>摇钱三线树桩亚种</color>\n\n<color=#3D1400>作者:</color><color=red>慕容孤晴</color>\n<color=#3D1400>贴图:</color><color=red>光明小桃</color>\n<color=#3D1400>融合配方:</color><color=red>金币杨桃+银币杨桃</color>\n<color=#3D1400>转换配方:</color><color=red>火炬树桩←→杨桃</color>\n<color=#3D1400>伤害:</color><color=red>150×5/1.5秒</color>\n<color=#3D1400>特点:</color><color=red>发射的钻石全场索敌最近的僵尸，击中僵尸可获得60金钱，被啃咬时对啃咬者造成1437点真伤反伤。每20秒召唤超级流星(每个钻石杨桃单独计算时间，不共享，所以千万不要种太多)</color>\n<color=#3D1400>词条1:</color><color=red>究极星空：钻石杨桃召唤的超级流星变为究极流星</color>\n<color=#3D1400>词条2:</color><color=red>卖命之钱：被啃咬时额外生成(掉落)2钻石,并有千分之四的概率掉落钻石模仿者卡片</color>\n\n<color=#3D1400>氪金？不够！家产全部投入才能更加强大！(梭哈是一种智慧)</color>\n");
		CustomCore.AddFusion(932, -2017, 18);
		CustomCore.AddFusion(932, 18, -2017);
	}
}
