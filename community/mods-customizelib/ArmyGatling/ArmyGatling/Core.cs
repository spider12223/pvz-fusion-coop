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

namespace ArmyGatling;

[BepInPlugin("ArmyGatling", "ArmyGatling", "1.0.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		Console.OutputEncoding = Encoding.UTF8;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly(), (string)null);
		ClassInjector.RegisterTypeInIl2Cpp<ArmyGatling>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "armygatling");
		CustomCore.RegisterCustomPlant<SnowPeaShooter, ArmyGatling>(ArmyGatling.PlantID, Extensions.GetAsset<GameObject>(assetBundle, "ArmyGatlingPrefab"), Extensions.GetAsset<GameObject>(assetBundle, "ArmyGatlingPeaPreview"), new List<(int, int)>
		{
			(1032, 1020),
			(1020, 1032)
		}, 1.5f, 0f, 1945, 1945, 20f, 1945);
		CustomCore.TypeMgrExtra.IsFirePlant.Add((PlantType)ArmyGatling.PlantID);
		CustomCore.AddPlantAlmanacStrings(ArmyGatling.PlantID, "陆军机枪射手(" + ArmyGatling.PlantID + ")", "纪念中国人民抗日战争暨世界反法西斯战争胜利80周年特供植物。\n\n<color=#3D1400>作者:</color><color=red>慕容孤晴</color>\n<color=#3D1400>伤害:</color><color=red>1945×4/1.5秒</color>\n<color=#3D1400>特点:</color><color=red>一次发射四颗击退僵尸的子弹。</color>\n<color=#3D1400>融合配方:</color><color=red>机枪射手+铁桶豌豆射手</color>\n\n<color=#3D1400>机枪射手在看完九三阅兵之后，决心参军入伍，多年之后归来成为了一名尊敬的陆军机枪射手。</color>\n");
	}
}
