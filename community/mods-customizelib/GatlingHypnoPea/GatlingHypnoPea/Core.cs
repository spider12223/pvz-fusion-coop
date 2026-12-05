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

namespace GatlingHypnoPea;

[BepInPlugin("GatlingHypnoPea", "GatlingHypnoPea", "1.0.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		Console.OutputEncoding = Encoding.UTF8;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly(), (string)null);
		ClassInjector.RegisterTypeInIl2Cpp<GatlingHypnoPea>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "hypnogatlingpea");
		CustomCore.RegisterCustomPlant<BigGatling, GatlingHypnoPea>(-2007, Extensions.GetAsset<GameObject>(assetBundle, "HypnoGatlingPeaPrefab"), Extensions.GetAsset<GameObject>(assetBundle, "HypnoGatlingPeaPreview"), new List<(int, int)>
		{
			(1161, 924),
			(924, 1161)
		}, 0f, 0f, 250, 4000, 20f, 2500);
		CustomCore.TypeMgrExtra.DoubleBoxPlants.Add((PlantType)(-2007));
		CustomCore.TypeMgrExtra.IsFirePlant.Add((PlantType)(-2007));
		CustomCore.AddPlantAlmanacStrings(-2007, "究极魅惑机枪炮台(" + -2007 + ")", "持续发射大量魅惑孢子。\n\n<color=#3D1400>作者:</color><color=red>慕容孤晴</color>\n<color=#3D1400>伤害:</color><color=red>300×9/0.1秒</color>\n<color=#3D1400>特点:</color><color=red>发射九排概率魅惑僵尸(领袖除外)的魅惑孢子，魅惑概率可达到惊人的99%，拥有磁力系统且免疫沉默。</color>\n<color=#3D1400>融合配方:</color><color=red>机枪豌豆炮台+究极魅惑菇</color>\n\n<color=#3D1400>“哦~我们为什么不能坐下来和平相处呢~”究极魅惑机枪炮台这么说，“当然，你要是不愿意，我也略懂武艺~领袖之下我无敌，领袖之上一换一~”</color>\n");
	}
}
