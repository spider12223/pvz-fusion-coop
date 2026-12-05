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

namespace FireSuperGatling_BepInEx;

[BepInPlugin("salmon.firesupergatling", "FireSuperGatling", "1.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		Console.OutputEncoding = Encoding.UTF8;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly(), (string)null);
		ClassInjector.RegisterTypeInIl2Cpp<FireSuperGatling>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "firesupergatling");
		CustomCore.RegisterCustomPlant<SuperGatling, FireSuperGatling>(FireSuperGatling.PlantID, Extensions.GetAsset<GameObject>(assetBundle, "FireSuperGatlingPrefab"), Extensions.GetAsset<GameObject>(assetBundle, "FireSuperGatlingPreview"), new List<(int, int)>
		{
			(1168, 16),
			(16, 1168),
			(1167, 0),
			(0, 1167)
		}, 1.5f, 0f, 30, 300, 0f, 725);
		AssetBundle assetBundle2 = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "skin2");
		CustomCore.RegisterCustomPlantSkin<SuperGatling, FireSuperGatling>(FireSuperGatling.PlantID, Extensions.GetAsset<GameObject>(assetBundle2, "Prefab"), Extensions.GetAsset<GameObject>(assetBundle2, "Preview"), new List<(int, int)>
		{
			(1168, 16),
			(16, 1168),
			(1167, 0),
			(0, 1167)
		}, 1.5f, 0f, 30, 300, 0f, 725, new List<(BulletType, List<GameObject>)>
		{
			((BulletType)175, new List<GameObject> { Extensions.GetAsset<GameObject>(assetBundle2, "Bullet_pea_jala") }),
			((BulletType)87, new List<GameObject> { Extensions.GetAsset<GameObject>(assetBundle2, "Bullet_firePea_super") }),
			((BulletType)107, new List<GameObject>
			{
				Extensions.GetAsset<GameObject>(assetBundle2, "Bullet_firePea_ultimate"),
				Extensions.GetAsset<GameObject>(assetBundle2, "Bullet_firePea_ultimate2")
			})
		});
		CustomCore.AddPlantAlmanacStrings(FireSuperGatling.PlantID, $"火焰超级机枪射手({FireSuperGatling.PlantID})", "一次发生六颗火辣豌豆，并有概率如烈焰风暴般降临火雨。\n\n<color=#3D1400>使用条件：</color><color=red>旅行模式</color>\n<color=#3D1400>贴图作者：@林秋-AutumnLin、@白鱼余余丶</color>\n<color=#3D1400>伤害：</color><color=red>30x6/1.5秒</color>\n<color=#3D1400>特点：</color><color=#3D1400>①</color><color=red>每次攻击有2%概率触发大招，5秒内，每0.02秒散射3发火辣豌豆</color>\n<color=#3D1400>②</color><color=red>可以和火焰狙击射手互相转化</color>\n<color=#3D1400>词条1:</color><color=red>五阶升级：火焰超级机枪射手的攻击力x10，子弹的伤害额外x2</color>\n<color=#3D1400>融合配方：</color><color=red>超级机枪射手+火爆辣椒</color>\n<color=#3D1400>转化配方：</color><color=red>豌豆射手←→豌豆射手</color>\n\n<color=#3D1400>宝开鱼</color>");
		CustomCore.AddFusion(1167, FireSuperGatling.PlantID, 0);
		CustomCore.AddFusion(1167, 0, FireSuperGatling.PlantID);
		CustomCore.TypeMgrExtra.IsFirePlant.Add((PlantType)FireSuperGatling.PlantID);
		CustomCore.AddUltimatePlant((PlantType)FireSuperGatling.PlantID);
	}
}
