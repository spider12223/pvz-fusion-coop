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

namespace ThunderCreeper;

[BepInPlugin("ThunderCreeper", "ThunderCreeper", "1.0.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		Console.OutputEncoding = Encoding.UTF8;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly(), (string)null);
		ClassInjector.RegisterTypeInIl2Cpp<ThunderCreeper>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "thundercreeper");
		CustomCore.RegisterCustomPlant<SuperGatling, ThunderCreeper>(ThunderCreeper.PlantID, Extensions.GetAsset<GameObject>(assetBundle, "ThunderCreeperPrefab"), Extensions.GetAsset<GameObject>(assetBundle, "ThunderCreeperPreview"), new List<(int, int)>(), 1.5f, 0f, 99999999, 15000, 15f, 250);
		CustomCore.TypeMgrExtra.IsFirePlant.Add((PlantType)ThunderCreeper.PlantID);
		CustomCore.TypeMgrExtra.FlyingPlants.Add((PlantType)ThunderCreeper.PlantID);
		CustomCore.RegisterCustomCardToColorfulCards((PlantType)ThunderCreeper.PlantID, 1);
		CustomCore.AddPlantAlmanacStrings(ThunderCreeper.PlantID, "闪电苦力怕(" + ThunderCreeper.PlantID + ")", "上场后清除场上所有的弹坑及罐子，随后退场\n\n<color=#3D1400>作者:</color><color=red>慕容孤晴</color>\n<color=#3D1400>特点:</color><color=red>免疫碾压，可直接种植在弹坑上。</color>\n<color=#3D1400>亡语:</color><color=red>清除场上所有的弹坑及罐子，使阳光变为250</color>\n<color=#3D1400>融合配方:</color><color=red>用来清坑的植物还需要什么配方</color>\n\n<color=#3D1400>闪电苦力怕对于苦力怕娘造成的破坏深感歉意，于是特地赶过来出手抚平了苦力怕娘造成的弹坑，顺手带走了罐子和阳光作为路费。不用担心，给你留了250阳光应急用~</color>\n");
	}
}
