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

namespace HypnoCat;

[BepInPlugin("HypnoCat", "HypnoCat", "1.0.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		Console.OutputEncoding = Encoding.UTF8;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly(), (string)null);
		ClassInjector.RegisterTypeInIl2Cpp<HypnoCat>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "hypnocat");
		CustomCore.RegisterCustomBullet<Bullet_puffLove>((BulletType)(-2012), Extensions.GetAsset<GameObject>(assetBundle, "Bullet_HypnoCat"));
		CustomCore.RegisterCustomPlant<CattailPlant, HypnoCat>(HypnoCat.PlantID, Extensions.GetAsset<GameObject>(assetBundle, "HypnoCatPrefab"), Extensions.GetAsset<GameObject>(assetBundle, "HypnoCatPreview"), new List<(int, int)>
		{
			(1067, 8),
			(8, 1067)
		}, 1.5f, 0f, 20, 300, 20f, 200);
		CustomCore.TypeMgrExtra.IsWaterPlant.Add((PlantType)HypnoCat.PlantID);
		CustomCore.AddPlantAlmanacStrings(HypnoCat.PlantID, "魅惑猫尾草(" + HypnoCat.PlantID + ")", "发射可以全场索敌并扎破气球的追踪魅惑尖刺。\n\n<color=#3D1400>代码:</color><color=red>慕容孤晴</color>\n<color=#3D1400>指导:</color><color=red>高数带我飞</color>\n<color=#3D1400>画师&特性:</color><color=red>橙源是咸鱼</color>\n<color=#3D1400>伤害:</color><color=red>20×2/1.5秒</color>\n<color=#3D1400>特点:</color><color=red>①攻击造成半径1格无衰减溅射伤害。</color>\n<color=red>②场上每有一只魅惑僵尸都会为自身增加10%的攻击力，最高300%。</color>\n<color=red>③攻击命中有15%的概率魅惑血量低于50%的僵尸。</color>\n<color=red>④被啃咬后魅惑僵尸并变回猫尾草。</color>\n<color=#3D1400>融合配方:</color><color=red>猫尾草+魅惑菇</color>\n\n<color=#3D1400>魅惑猫尾草不仅是植物方的舞台新星，在僵尸方也颇有名气，可观众看了一期又一期的实况直播，也从没听过她“喵”一声……</color>\n");
	}
}
