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

namespace NullNut.BepInEx;

[BepInPlugin("inf75.nullnut", "NullNut", "1.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		Console.OutputEncoding = Encoding.UTF8;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly(), (string)null);
		Console.OutputEncoding = Encoding.UTF8;
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "nullnut");
		ClassInjector.RegisterTypeInIl2Cpp<NullNut>();
		CustomCore.RegisterCustomPlant<WallNut, NullNut>(NullNut.PlantID, Extensions.GetAsset<GameObject>(assetBundle, "NullNutPrefab"), Extensions.GetAsset<GameObject>(assetBundle, "NullNutPreview"), new List<(int, int)>(), 0f, 0f, 0, 4000, 60f, 750);
		CustomCore.AddPlantAlmanacStrings(NullNut.PlantID, "&$%?坚果", "#$%^&@!@#$%?>*&^$#^!#$%@\n\n<color=#3D1400>贴图作者：@林秋-AutumnLin</color>\n<color=#3D1400>韧性：</color><color=red>4000</color>\n<color=#3D1400>特点：</color><color=red>防碾压，每次受伤使啃咬自己的僵尸随机获得以下状态：红温状态、减速10秒、中毒10秒、不留坑的毁灭菇效果、余烬状态、金色状态，并且有20%的概率使该僵尸立刻死亡，每次受伤随机在0~50点范围</color>\n花费：<color=red>750</color>\n冷却时间：<color=red>60秒</color>\n<color=red>内。</color>\n\n<color=#3D1400>传说在融合版的初期，有个叫什么什么75的人制作了修改器和二创前置库，为后世的开发者们留下了一笔宝贵的财富，在融合1周年之际，他选择离开这片自己曾倾注心血的大地，而修改器和二创前置库则被后来的新生力量接力，延续着他的精神，这些新生力量们也同样相信，终有一天，待到他们也不得不离开自己亲手创造</color>\n花费：<color=red>750</color>\n冷却时间：<color=red>60秒</color>\n<color=#3D1400>的天地时，必有下一个盘古，延续这份力量……</color>\n\n\n\n\n\n\n\n\n\n花费：<color=red>750</color>\n冷却时间：<color=red>60秒</color>");
		CustomCore.RegisterCustomCardToColorfulCards((PlantType)NullNut.PlantID, 1);
		CustomCore.TypeMgrExtra.IsNut.Add((PlantType)NullNut.PlantID);
	}
}
