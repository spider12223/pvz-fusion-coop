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

namespace ZombieGatlingPea;

[BepInPlugin("ZombieGatlingPea", "ZombieGatlingPea", "1.0.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		Console.OutputEncoding = Encoding.UTF8;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly(), (string)null);
		ClassInjector.RegisterTypeInIl2Cpp<ZombieGatlingPea>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "zombiegatlingpea");
		CustomCore.RegisterCustomPlant<SnowPeaShooter, ZombieGatlingPea>(ZombieGatlingPea.PlantID, Extensions.GetAsset<GameObject>(assetBundle, "ZombieGatlingPeaPrefab"), Extensions.GetAsset<GameObject>(assetBundle, "ZombieGatlingPeaPreview"), new List<(int, int)>
		{
			(1032, 250),
			(250, 1032)
		}, 1.5f, 0f, 1000, 300, 20f, 250);
		CustomCore.TypeMgrExtra.IsFirePlant.Add((PlantType)ZombieGatlingPea.PlantID);
		CustomCore.AddPlantAlmanacStrings(ZombieGatlingPea.PlantID, "僵尸机枪射手(" + ZombieGatlingPea.PlantID + ")", "一次发射四颗僵尸头颅。\n<color=purple>种植时概率变为星辉形态</color>\n\n<color=#3D1400>作者:</color><color=red>慕容孤晴</color>\n<color=#3D1400>伤害:</color><color=red>1000×4/1.5秒</color>\n<color=#3D1400>特点:</color><color=red>免疫沉默，发射的僵尸头颅可以击退僵尸并无限穿透。</color>\n\n<color=purple>星辉·僵尸机枪射手</color>\n<color=#3D1400>特点:</color><color=red>每隔15秒召唤一只魅惑机枪射手僵尸</color>\n\n<color=#3D1400>融合配方:</color><color=red>机枪射手+僵尸盲盒</color>\n\n<color=#3D1400>“谁说植物不能和僵尸合作的”僵尸机枪射手说道，如果可以忽略它嘴里还在咀嚼的僵尸的话……</color>\n");
	}
}
