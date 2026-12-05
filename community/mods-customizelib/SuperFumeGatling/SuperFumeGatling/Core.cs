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

namespace SuperFumeGatling;

[BepInPlugin("SuperFumeGatling", "SuperFumeGatling", "1.0.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		Console.OutputEncoding = Encoding.UTF8;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly(), (string)null);
		ClassInjector.RegisterTypeInIl2Cpp<SuperFumeGatling>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "superfumegatling");
		CustomCore.RegisterCustomPlant<SuperGatling, SuperFumeGatling>(SuperFumeGatling.PlantID, Extensions.GetAsset<GameObject>(assetBundle, "SuperFumeGatlingPrefab"), Extensions.GetAsset<GameObject>(assetBundle, "SuperFumeGatlingPreview"), new List<(int, int)>
		{
			(1168, 933),
			(933, 1168)
		}, 1.5f, 0f, 300, 300, 15f, 1025);
		CustomCore.TypeMgrExtra.IsFirePlant.Add((PlantType)SuperFumeGatling.PlantID);
		CustomCore.AddPlantAlmanacStrings(SuperFumeGatling.PlantID, "超级究仙机枪射手(" + SuperFumeGatling.PlantID + ")", "一次发射六发无限穿透并寒冷且概率魅惑僵尸的冰锥，有概率一次发射大量冰锥。\n<color=purple>种植时概率变为星辉形态</color>\n\n<color=#3D1400>作者:</color><color=red>慕容孤晴</color>\n<color=#3D1400>画师:</color><color=red>一只野生の潮水/慕容孤晴</color>\n<color=#3D1400>伤害:</color><color=red>300×6/1.5秒</color>\n<color=#3D1400>特点1:</color><color=red>每次攻击有2%概率触发大招，5秒内，每0.02秒散射3发冰锥。</color>\n<color=#3D1400>特点2:</color><color=red>攻击无限穿透，赋予20点冻结值，对冻结的僵尸伤害×4。有概率魅惑僵尸并造成爆炸伤害，效果同究极仙人掌。</color>\n\n<color=purple>星辉·超级究仙机枪射手</color>\n<color=#3D1400>特点:</color><color=red>在场上时每隔15秒概率魅惑场上所有可被魅惑的僵尸，每次攻击对前方额外发射30枚缓慢的子弹</color>\n\n<color=#3D1400>融合配方:</color><color=red>超级机枪射手+究极仙人掌</color>\n\n<color=#3D1400>那一夜，究极仙人掌体验到了什么叫做疯狂，也知道了什么叫做渣植(说的是谁呢，好难猜啊~[/QAQ/])。</color>\n");
	}
}
