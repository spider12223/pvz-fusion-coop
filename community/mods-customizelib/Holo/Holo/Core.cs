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
using UnityEngine;

namespace Holo;

[BepInPlugin("HoloGatling", "HoloGatling", "1.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		Console.OutputEncoding = Encoding.UTF8;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly(), (string)null);
		ClassInjector.RegisterTypeInIl2Cpp<HoloGatling>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "hologatling");
		CustomCore.RegisterCustomBullet<Bullet_pea>((BulletType)(-2011), Extensions.GetAsset<GameObject>(assetBundle, "Bullet_Holo"));
		CustomCore.RegisterCustomPlant<SnowPeaShooter, HoloGatling>(HoloGatling.PlantID, Extensions.GetAsset<GameObject>(assetBundle, "HoloGatlingPrefab"), Extensions.GetAsset<GameObject>(assetBundle, "HoloGatlingPreview"), new List<(int, int)>
		{
			(1032, 238),
			(238, 1032)
		}, 1.5f, 0f, 100, 300, 20f, 500);
		CustomCore.TypeMgrExtra.IsFirePlant.Add((PlantType)HoloGatling.PlantID);
		CustomCore.TypeMgrExtra.IsCaltrop.Add((PlantType)HoloGatling.PlantID);
		CustomCore.AddPlantAlmanacStrings(HoloGatling.PlantID, "伪·全息机枪射手(" + HoloGatling.PlantID + ")", "发射全息豌豆的机枪射手。\n\n<color=#3D1400>作者:</color><color=red>慕容孤晴</color>\n<color=#3D1400>伤害:</color><color=red>100×4/1.5秒</color>\n<color=#3D1400>特点:</color><color=red>免疫沉默，不会被大多数僵尸攻击及碾压，不免疫蹦极类僵尸的偷取、巨人类僵尸的碾压/砸击、空中单位的轰炸。</color>\n<color=#3D1400>融合配方:</color><color=red>豌豆射手×4+清蕊秋菊</color>\n\n<color=#3D1400>机枪射手在戴夫的催促下也参与了融合实验，有着四个枪管的它又有什么理由不成功呢~</color>\n");
		CustomCore.AddFusion(-2011, -2010, 0);
		CustomCore.AddFusion(-2011, 0, -2010);
		CustomCore.AddFusion(-2011, -2009, 1030);
		CustomCore.AddFusion(-2011, 1030, -2009);
		CustomCore.AddFusion(-2011, -2008, 1090);
		CustomCore.AddFusion(-2011, 1090, -2008);
		ClassInjector.RegisterTypeInIl2Cpp<HoloDouble>();
		AssetBundle assetBundle2 = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "holodouble");
		CustomCore.RegisterCustomBullet<Bullet_pea>((BulletType)(-2009), Extensions.GetAsset<GameObject>(assetBundle2, "Bullet_Holo"));
		CustomCore.RegisterCustomPlant<DoubleSnowPeaShooter, HoloDouble>(HoloDouble.PlantID, Extensions.GetAsset<GameObject>(assetBundle2, "HoloDoublePrefab"), Extensions.GetAsset<GameObject>(assetBundle2, "HoloDoublePreview"), new List<(int, int)>
		{
			(1030, 238),
			(238, 1030)
		}, 1.5f, 0f, 100, 300, 20f, 300);
		CustomCore.TypeMgrExtra.IsFirePlant.Add((PlantType)HoloDouble.PlantID);
		CustomCore.TypeMgrExtra.IsCaltrop.Add((PlantType)HoloDouble.PlantID);
		CustomCore.AddPlantAlmanacStrings(HoloDouble.PlantID, "伪·全息双发射手(" + HoloDouble.PlantID + ")", "发射全息豌豆的双发射手。\n\n<color=#3D1400>作者:</color><color=red>慕容孤晴</color>\n<color=#3D1400>伤害:</color><color=red>100×2/1.5秒</color>\n<color=#3D1400>特点:</color><color=red>免疫沉默，不会被大多数僵尸攻击及碾压，不免疫蹦极类僵尸的偷取、巨人类僵尸的碾压/砸击、空中单位的轰炸。</color>\n<color=#3D1400>融合配方:</color><color=red>豌豆射手×2+清蕊秋菊</color>\n\n<color=#3D1400>当双发射手也在戴夫的忽悠下进行了融合，结果心急的戴夫还是没等完全融合就把它拿了出来……</color>\n");
		CustomCore.AddFusion(-2009, -2008, 0);
		CustomCore.AddFusion(-2009, 0, -2008);
		ClassInjector.RegisterTypeInIl2Cpp<HoloPeashooter>();
		AssetBundle assetBundle3 = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "holopeashooter");
		CustomCore.RegisterCustomBullet<Bullet_pea>((BulletType)(-2008), Extensions.GetAsset<GameObject>(assetBundle3, "Bullet_Holo"));
		CustomCore.RegisterCustomPlant<SnowPeaShooter, HoloPeashooter>(HoloPeashooter.PlantID, Extensions.GetAsset<GameObject>(assetBundle3, "HoloPeashooterPrefab"), Extensions.GetAsset<GameObject>(assetBundle3, "HoloPeashooterPreview"), new List<(int, int)>
		{
			(0, 238),
			(238, 0)
		}, 1.5f, 0f, 100, 300, 20f, 200);
		CustomCore.TypeMgrExtra.IsFirePlant.Add((PlantType)HoloPeashooter.PlantID);
		CustomCore.TypeMgrExtra.IsCaltrop.Add((PlantType)HoloPeashooter.PlantID);
		CustomCore.AddPlantAlmanacStrings(HoloPeashooter.PlantID, "伪·全息豌豆射手(" + HoloPeashooter.PlantID + ")", "发射全息豌豆的豌豆射手。\n\n<color=#3D1400>作者:</color><color=red>慕容孤晴</color>\n<color=#3D1400>伤害:</color><color=red>100/1.5秒</color>\n<color=#3D1400>特点:</color><color=red>免疫沉默，不会被大多数僵尸攻击及碾压，不免疫蹦极类僵尸的偷取、巨人类僵尸的碾压/砸击、空中单位的轰炸。</color>\n<color=#3D1400>融合配方:</color><color=red>豌豆射手+清蕊秋菊</color>\n\n<color=#3D1400>当豌豆射手在戴夫的忽悠下进行了融合，结果心急的戴夫没等完全融合就把它拿了出来……</color>\n");
		ClassInjector.RegisterTypeInIl2Cpp<HoloSplit>();
		AssetBundle assetBundle4 = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "holosplit");
		CustomCore.RegisterCustomBullet<Bullet_pea>((BulletType)(-2010), Extensions.GetAsset<GameObject>(assetBundle4, "Bullet_Holo"));
		CustomCore.RegisterCustomPlant<SnowSplit, HoloSplit>(HoloSplit.PlantID, Extensions.GetAsset<GameObject>(assetBundle4, "HoloSplitPrefab"), Extensions.GetAsset<GameObject>(assetBundle4, "HoloSplitPreview"), new List<(int, int)>
		{
			(1090, 238),
			(238, 1090)
		}, 1.5f, 0f, 100, 300, 20f, 400);
		CustomCore.TypeMgrExtra.IsFirePlant.Add((PlantType)HoloSplit.PlantID);
		CustomCore.TypeMgrExtra.IsCaltrop.Add((PlantType)HoloSplit.PlantID);
		CustomCore.AddPlantAlmanacStrings(HoloSplit.PlantID, "伪·全息裂荚射手(" + HoloSplit.PlantID + ")", "发射全息豌豆的裂荚射手。\n\n<color=#3D1400>作者:</color><color=red>慕容孤晴</color>\n<color=#3D1400>伤害:</color><color=red>100×3/1.5秒</color>\n<color=#3D1400>特点:</color><color=red>免疫沉默，不会被大多数僵尸攻击及碾压，不免疫蹦极类僵尸的偷取、巨人类僵尸的碾压/砸击、空中单位的轰炸。</color>\n<color=#3D1400>融合配方:</color><color=red>豌豆射手×3+清蕊秋菊</color>\n\n<color=#3D1400>裂荚射手在戴夫的催促下也参与了融合实验，不过很明显，它成功了。“为什么呢，可能因为我有两张嘴吧”伪·全息裂荚射手想了想之后肯定的回答道。</color>\n");
		CustomCore.AddFusion(-2010, -2009, 0);
		CustomCore.AddFusion(-2010, 0, -2009);
		CustomCore.AddFusion(-2010, -2008, 1030);
		CustomCore.AddFusion(-2010, 1030, -2008);
	}
}
