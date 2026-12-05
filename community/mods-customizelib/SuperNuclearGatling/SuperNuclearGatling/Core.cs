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

namespace SuperNuclearGatling;

[BepInPlugin("SuperNuclearGatling", "SuperNuclearGatling", "1.0.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		Console.OutputEncoding = Encoding.UTF8;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly(), (string)null);
		ClassInjector.RegisterTypeInIl2Cpp<SuperNuclearGatling>();
		AssetBundle.UnloadAllAssetBundles(false);
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "superexplodegatling");
		CustomCore.RegisterCustomPlant<SuperGatling, SuperNuclearGatling>(SuperNuclearGatling.PlantID, Extensions.GetAsset<GameObject>(assetBundle, "SuperExplodeGatlingPrefab"), Extensions.GetAsset<GameObject>(assetBundle, "SuperExplodeGatlingPreview"), new List<(int, int)>
		{
			(1168, 959),
			(959, 1168),
			(965, 1168),
			(1168, 965)
		}, 1.5f, 0f, 1800, 300, 20f, 1300);
		CustomCore.TypeMgrExtra.IsFirePlant.Add((PlantType)SuperNuclearGatling.PlantID);
		CustomCore.AddPlantAlmanacStrings(SuperNuclearGatling.PlantID, "超级核能机枪射手(" + SuperNuclearGatling.PlantID + ")", "一次发射六发核能爆破子弹(换肤后为五发)，有概率一次发射大量核能爆破子弹。\n<color=purple>种植时概率变为星辉形态</color>\n\n<color=#3D1400>作者:</color><color=red>慕容孤晴&梧萱梦汐X</color>\n<color=#3D1400>伤害:</color><color=red>1800×6/1.5秒</color>\n<color=#3D1400>特点1:</color><color=red>每次攻击有2%概率触发大招，5秒内，每0.02秒散射3发核能爆破子弹。</color>\n<color=#3D1400>特点2:</color><color=red>每次攻击有3%概率发射一枚究极爆破加农炮弹，特点1释放大招时不计入概率。</color>\n<color=#3D1400>亡语:</color><color=red>释放伤害3600的毁灭菇效果，爆出一圈(36个)同等伤害的核能爆破子弹，生成一片持续7秒的辐射区域。</color>\n<color=#3D1400>词条1:</color><color=red>核能射线：辐射区域的持续时间增加3秒</color>\n<color=#3D1400>词条2:</color><color=red>可控核聚变：所有毁灭菇效果不留坑洞</color>\n\n<color=purple>星辉·超级爆破机枪射手</color>\n<color=#3D1400>特点:</color><color=red>在场上时对场上所有僵尸赋予红温状态，每次攻击对前方额外发射30枚缓慢的双倍伤害子弹</color>\n\n<color=#3D1400>融合配方:</color><color=red>超级机枪射手+核爆樱桃/核爆窝瓜</color>\n\n<color=#3D1400>旧神逝去,新神上位!!!</color>\n");
		AssetBundle.UnloadAllAssetBundles(false);
		AssetBundle assetBundle2 = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "skin_2026");
		CustomCore.RegisterCustomPlantSkin<SuperGatling, SuperNuclearGatling>(SuperNuclearGatling.PlantID, Extensions.GetAsset<GameObject>(assetBundle2, "Prefab"), Extensions.GetAsset<GameObject>(assetBundle2, "Preview"), new List<(int, int)>
		{
			(1168, 959),
			(959, 1168),
			(965, 1168),
			(1168, 965)
		}, 1.5f, 0f, 1800, 300, 20f, 1300, (List<(BulletType, List<GameObject>)>)null);
	}
}
