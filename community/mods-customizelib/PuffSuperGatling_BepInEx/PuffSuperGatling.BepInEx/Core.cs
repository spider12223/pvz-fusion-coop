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

namespace PuffSuperGatling.BepInEx;

[BepInPlugin("salmon.puffsupergatling", "PuffSuperGatling", "1.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly(), (string)null);
		ClassInjector.RegisterTypeInIl2Cpp<PuffSuperGatling>();
		Console.OutputEncoding = Encoding.UTF8;
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "puffsupergatling");
		CustomCore.RegisterCustomPlant<SuperGatling, PuffSuperGatling>(PuffSuperGatling.PlantID, Extensions.GetAsset<GameObject>(assetBundle, "PuffSuperGatlingPrefab"), Extensions.GetAsset<GameObject>(assetBundle, "PuffSuperGatlingPreview"), new List<(int, int)> { (6, 1168) }, 1.5f, 0f, 20, 300, 0f, 600);
		CustomCore.AddPlantAlmanacStrings(PuffSuperGatling.PlantID, $"超级小喷菇机枪射手({PuffSuperGatling.PlantID})", "一次发射六颗小豌豆，有概率一次性发射大量小豌豆\n\n<color=#3D1400>贴图作者：@林秋-AutumnLin</color>\n<color=#3D1400>伤害：</color><color=red>20*6/1.5秒;\n20×3/0.02秒（大招）</color>\n<color=#3D1400>特点：</color><color=red>攻击有3%概率散射大量小豌豆，持续5秒。</color>\n<color=#3D1400>融合配方：</color><color=red>小喷菇（底座）+超级机枪射手</color>\n\n<color=#3D1400>“聚是一团火，散是满天星”超级小喷菇机枪射手作为喷菇家族和豌豆家族的优秀后裔，小小的身材里藏了大大的能量。戴着低调的头盔，既可单兵作战，也可“团伙作战”，他们最喜欢的一首歌是“豌豆伞，绿杆杆，僵尸碰了躺板板”。</color>");
		CustomCore.TypeMgrExtra.IsPuff.Add((PlantType)PuffSuperGatling.PlantID);
		CustomCore.AddFusion(PuffSuperGatling.PlantID, 1908, 0);
	}
}
