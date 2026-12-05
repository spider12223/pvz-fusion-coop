using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace UltimateCherryStar.BepInEx;

[BepInPlugin("UltimateCherryStar.BepInEx", "UltimateCherryStar", "1.0.0")]
public class Core : BasePlugin
{
	public static float UltimateCherryStartMeteoriteCountDown = 3f;

	public static float UltimateCherryStartMeteoriteInterval = 3f;

	public override void Load()
	{
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<UltimateCherryStar>();
		ClassInjector.RegisterTypeInIl2Cpp<Bullet_UltimateCherryStar>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "ultimatecherrystar" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		CustomCore.RegisterCustomPlant<UltimateStar, UltimateCherryStar>(UltimateCherryStar.PlantID, assetBundle.GetAsset<GameObject>("UltimateCherryStarPrefab"), assetBundle.GetAsset<GameObject>("UltimateCherryStarPreview"), new List<(int, int)>
		{
			(909, 2),
			(2, 909)
		}, 1f, 0f, 150, 300, 20f, 700);
		CustomCore.TypeMgrExtra.IsMagnetPlants.Add((PlantType)UltimateCherryStar.PlantID);
		UltimateCherryStar.Meteorite = assetBundle.GetAsset<GameObject>("BigUltimateCherryStar");
		int plantID = UltimateCherryStar.PlantID;
		string text = "究极爆破大帝[重制](";
		CustomCore.AddPlantAlmanacStrings(plantID, text + ((object)(PlantType)UltimateCherryStar.PlantID/*cast due to constrained. prefix*/).ToString() + ")", "掌握爆破的力量，定期召唤爆破流星砸向地面。[攻击时概率在场上留下无法消除的爆破流星(仅贴图无伤害)]</color>\n\n<color=#3D1400>作者：</color><color=#FF0000>梧萱梦汐X（复刻）、慕容孤晴</color>\n<color=#3D1400>伤害: </color><color=#FF0000>150×5/1秒</color>\n<color=#3D1400>融合配方: </color><color=#FF0000>究极杨桃大帝+樱桃炸弹</color>\n<color=#3D1400>特点: </color><color=#FF0000>发射全屏索敌的爆破星星，命中后对整行僵尸造成爆炸伤害</color>\n<color=#3D1400>爆破流星: </color><color=#FF0000>冷却3秒，对全体僵尸造成1800伤害，分裂出180个伤害20的追踪爆破星星</color>\n\n<color=#3D1400>当樱桃的甜腻香气混着磁光的幽蓝在茎秆上晕染开，你准能一眼认出它——究极爆破大帝正抖落肩头的星屑，准备给僵尸们上一堂\"不精准但够劲\"的爆炸课!</color>");
	}
}
