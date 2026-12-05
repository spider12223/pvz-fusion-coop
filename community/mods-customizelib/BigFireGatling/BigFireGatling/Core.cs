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

namespace BigFireGatling;

[BepInPlugin("BigFireGatling", "BigFireGatling", "1.0.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		Console.OutputEncoding = Encoding.UTF8;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly(), (string)null);
		ClassInjector.RegisterTypeInIl2Cpp<BigFireGatling>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "bigfiregatling");
		CustomCore.RegisterCustomPlant<BigGatling, BigFireGatling>(-2002, Extensions.GetAsset<GameObject>(assetBundle, "BigFireGatlingPrefab"), Extensions.GetAsset<GameObject>(assetBundle, "BigFireGatlingPreview"), new List<(int, int)>
		{
			(1161, 1052),
			(1052, 1161)
		}, 0.5f, 0f, 250, 3000, 20f, 1000);
		CustomCore.TypeMgrExtra.IsFirePlant.Add((PlantType)(-2002));
		CustomCore.TypeMgrExtra.DoubleBoxPlants.Add((PlantType)(-2002));
		CustomCore.AddPlantAlmanacStrings(-2002, "烈焰机枪炮台[复刻](" + -2002 + ")", "持续发射大量三色烈焰豌豆。\n\n<color=#3D1400>复刻作者:</color><color=red>慕容孤晴(因原作者不维护所以做复刻，顺带进行一波强化改造)</color>\n<color=#3D1400>伤害:</color><color=red>250×3/0.1秒</color>\n<color=#3D1400>特点:</color><color=red>发射三排不同颜色的烈焰豌豆，最下面一排可过火爆树桩(+30)及超级火炬树桩(+40)，中间一排仅可过超级火炬树桩(+40)（超级火炬树桩可用究极火爆窝炬或究极火爆星炬替换，过火效果相同，还可触发对应生成火爆窝瓜/火爆杨桃的效果）。</color>\n<color=#3D1400>融合配方:</color><color=red>机枪豌豆炮台+超级火炬树桩</color>\n\n<color=#3D1400>听！枪膛里三色烈焰在低语——火焰是燎原的序曲，赤焰是爆裂的副歌，辉焰是永恒的余烬，当机枪的节奏与辣椒的炽热共鸣时，炮台每一发豌豆都是写给僵尸的火焰诗篇。</color>\n");
	}
}
