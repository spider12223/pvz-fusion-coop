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

namespace SuperUltimateCannonGatling;

[BepInPlugin("SuperUltimateCannonGatling", "SuperUltimateCannonGatling", "1.0.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		Console.OutputEncoding = Encoding.UTF8;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly(), (string)null);
		ClassInjector.RegisterTypeInIl2Cpp<SuperUltimateCannonGatling>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "superultimatecannongatling");
		CustomCore.RegisterCustomPlant<SuperGatling, SuperUltimateCannonGatling>(SuperUltimateCannonGatling.PlantID, Extensions.GetAsset<GameObject>(assetBundle, "SuperUltimateCannonGatlingPrefab"), Extensions.GetAsset<GameObject>(assetBundle, "SuperUltimateCannonGatlingPreview"), new List<(int, int)>
		{
			(1168, 915),
			(915, 1168)
		}, 1.5f, 0f, 1800, 300, 20f, 1175);
		CustomCore.TypeMgrExtra.IsFirePlant.Add((PlantType)SuperUltimateCannonGatling.PlantID);
		CustomCore.AddPlantAlmanacStrings(SuperUltimateCannonGatling.PlantID, "超级究炮机枪射手(" + SuperUltimateCannonGatling.PlantID + ")", "一次发射六发究极加农副炮(换肤后为五发)，有概率一次发射大量究极加农副炮。\n<color=purple>种植时概率变为星辉形态</color>\n\n<color=#3D1400>作者:</color><color=red>慕容孤晴</color>\n<color=#3D1400>伤害:</color><color=red>1800×6/1.5秒</color>\n<color=#3D1400>特点1:</color><color=red>每次攻击有2%概率触发大招，5秒内，每0.02秒散射3发究极加农副炮。</color>\n<color=#3D1400>特点2:</color><color=red>每次攻击有3%概率发射一枚究极冷寂加农炮弹，特点1释放大招时不计入概率。</color>\n\n<color=purple>星辉·超级究炮机枪射手</color>\n<color=#3D1400>特点:</color><color=red>在场上时每隔0.5秒对场上所有僵尸造成低伤害(300)的不冻结冰毁爆炸，每次攻击对前方额外发射30枚缓慢的子弹</color>\n\n<color=#3D1400>融合配方:</color><color=red>超级机枪射手+究极冷寂加农炮</color>\n\n<color=#3D1400>如果说究极冷寂加农炮是伤害的代表，超级机枪射手是攻速和运气的代表，那么他们的孩子岂不是……事实证明，天道会降下枷锁。不过，这枷锁未免也太low了（小声蛐蛐~）。</color>\n");
		AssetBundle.UnloadAllAssetBundles(false);
		AssetBundle assetBundle2 = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "skin_2025");
		CustomCore.RegisterCustomPlantSkin<SuperGatling, SuperUltimateCannonGatling>(SuperUltimateCannonGatling.PlantID, Extensions.GetAsset<GameObject>(assetBundle2, "Prefab"), Extensions.GetAsset<GameObject>(assetBundle2, "Preview"), new List<(int, int)>
		{
			(1168, 915),
			(915, 1168)
		}, 1.5f, 0f, 500, 300, 20f, 3000, (List<(BulletType, List<GameObject>)>)null);
	}
}
