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

namespace SplitSuperGatling.BepInEx;

[BepInPlugin("salmon.splitsupergatling", "SplitSuperGatling", "1.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly(), (string)null);
		ClassInjector.RegisterTypeInIl2Cpp<SplitSuperGatling>();
		Console.OutputEncoding = Encoding.UTF8;
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "splitsupergatling");
		CustomCore.RegisterCustomPlant<SuperGatling, SplitSuperGatling>(SplitSuperGatling.PlantID, Extensions.GetAsset<GameObject>(assetBundle, "SplitSuperGatlingPrefab"), Extensions.GetAsset<GameObject>(assetBundle, "SplitSuperGatlingPreview"), new List<(int, int)> { (1168, 1168) }, 1.5f, 0f, 20, 300, 7.5f, 1200);
		CustomCore.AddUltimatePlant((PlantType)SplitSuperGatling.PlantID);
		CustomCore.AddPlantAlmanacStrings(SplitSuperGatling.PlantID, "超级裂荚机枪射手", "发射豌豆的裂荚超级机枪，有概率旋转发射大量豌豆\n\n<color=#3D1400>贴图作者：@林秋-AutumnLin</color>\n<color=#3D1400>融合配方：</color><color=red>超级机枪射手+超级机枪射手</color>\n<color=#3D1400>伤害：</color><color=red>20x18/1.5秒</color>\n<color=#3D1400>特点：</color><color=red>每次发射有2%概率开大，5秒内，每0.02秒向周围发射12颗伤害60的豌豆\n\n<color=#3D1400>“嘿，我要热狗！双份～”超级裂荚机枪射手最喜欢的就是双份早餐，他家里每一样东西都是双份，双份电视，双份桌子，还有双份的床。“嘿，我们喜欢成对的，就像我们自己！”</color>");
	}
}
