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

namespace PuffSuperSnowGatlingBepInEx;

[BepInPlugin("salmon.puffsupersnowgatling", "PuffSuperSnowGatling", "1.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly(), (string)null);
		ClassInjector.RegisterTypeInIl2Cpp<PuffSuperGatling>();
		Console.OutputEncoding = Encoding.UTF8;
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "puffsupersnowgatling");
		CustomCore.RegisterCustomPlant<SuperGatling, PuffSuperGatling>(PuffSuperGatling.PlantID, Extensions.GetAsset<GameObject>(assetBundle, "PuffSuperSnowGatlingPrefab"), Extensions.GetAsset<GameObject>(assetBundle, "PuffSuperSnowGatlingPreview"), new List<(int, int)>
		{
			(6, 1165),
			(1907, 10),
			(1036, 1168)
		}, 1.5f, 0f, 20, 300, 0f, 675);
		CustomCore.AddPlantAlmanacStrings(PuffSuperGatling.PlantID, $"超级寒冰小喷菇射手({PuffSuperGatling.PlantID})", "一次发射六颗小冰锥，有概率一次性发射大量小冰锥。\n\n<color=#3D1400>贴图作者：@林秋-AutumnLin</color>\n<color=#3D1400>伤害：</color><color=red>20*6/1.5秒;\n20×3/0.02秒（大招）</color>\n<color=#3D1400>特点：</color><color=red>攻击有3%概率散射大量小冰锥，持续5秒。</color>\n<color=#3D1400>融合配方：</color><color=red>小喷菇（底座）+超级寒冰机枪射手</color>\n\n<color=#3D1400>曾经参军的小喷菇们，现在被磨练得冷峻而坚毅——当然，没到“冷酷无情”的地步。如果你好奇询问他们在冰原的见闻，他们总会回答“最近在巡逻时总会看见有只戴帽子的怪窝瓜...”</color>");
		CustomCore.TypeMgrExtra.IsPuff.Add((PlantType)PuffSuperGatling.PlantID);
		CustomCore.TypeMgrExtra.IsIcePlant.Add((PlantType)PuffSuperGatling.PlantID);
		CustomCore.AddFusion(PuffSuperGatling.PlantID, 1035, 1168);
	}
}
