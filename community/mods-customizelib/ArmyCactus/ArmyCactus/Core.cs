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

namespace ArmyCactus;

[BepInPlugin("ArmyCactus", "ArmyCactus", "1.0.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		Console.OutputEncoding = Encoding.UTF8;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly(), (string)null);
		ClassInjector.RegisterTypeInIl2Cpp<ArmyCactus>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "armycactus");
		CustomCore.RegisterCustomPlant<DoomCactus, ArmyCactus>(ArmyCactus.PlantID, Extensions.GetAsset<GameObject>(assetBundle, "ArmyCactusPrefab"), Extensions.GetAsset<GameObject>(assetBundle, "ArmyCactusPreview"), new List<(int, int)>
		{
			(21, 1040),
			(1040, 21)
		}, 1.5f, 0f, 1945, 1945, 20f, 1945);
		CustomCore.TypeMgrExtra.IsFirePlant.Add((PlantType)ArmyCactus.PlantID);
		CustomCore.AddPlantAlmanacStrings(ArmyCactus.PlantID, "空军仙人掌(" + ArmyCactus.PlantID + ")", "纪念中国人民抗日战争暨世界反法西斯战争胜利80周年特供植物。\n\n<color=#3D1400>作者:</color><color=red>慕容孤晴</color>\n<color=#3D1400>伤害:</color><color=red>1945/1.5秒</color>\n<color=#3D1400>特点:</color><color=red>发射概率冻结僵尸的子弹，可对空。</color>\n<color=#3D1400>融合配方:</color><color=red>仙人掌+寒冰毁灭菇</color>\n\n<color=#3D1400>仙人掌在看完九三阅兵之后，决心参军入伍，多年之后归来成为了一名尊敬的空军仙人掌。</color>\n");
	}
}
