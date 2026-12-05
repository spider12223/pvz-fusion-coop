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

namespace UltimateCornPlus;

[BepInPlugin("likefengzi.UltimateCornPlus", "UltimateCornPlus", "1.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<UltimateCornPlus>();
		ClassInjector.RegisterTypeInIl2Cpp<Bullet_UltimateButter>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "ultimatecornplus" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		CustomCore.RegisterCustomPlant<Cornpult, UltimateCornPlus>(UltimateCornPlus.PlantID, assetBundle.GetAsset<GameObject>("UltimateCornPlusPrefab"), assetBundle.GetAsset<GameObject>("UltimateCornPlusPreview"), new List<(int, int)>
		{
			(915, 28),
			(28, 915)
		}, 3f, 0f, 180, 500, 20f, 800);
		CustomCore.RegisterCustomBullet<Bullet_ultimateKernal>((BulletType)UltimateCornPlus.Bullet1ID, assetBundle.GetAsset<GameObject>("Bullet_UltimateKernal"));
		CustomCore.RegisterCustomBullet<Bullet_UltimateButter>((BulletType)UltimateCornPlus.Bullet2ID, assetBundle.GetAsset<GameObject>("Bullet_UltimateButter"));
		UltimateCornPlus.UltimateButterSplatSprite = assetBundle.GetAsset<Sprite>("UltimateButterSplat");
		UltimateCornPlus.Buff1 = CustomCore.RegisterCustomBuff("求生玉：本身血量低于300时，投掷出黄油的概率提升到1/2，僚机伤害360*2/s", (BuffType)1, () => Board.Instance.ObjectExist<UltimateCornPlus>(), 0, (PlantType)UltimateCornPlus.PlantID, 1, 0);
		CustomCore.AddPlantAlmanacStrings(UltimateCornPlus.PlantID, $"究极玉米投手({UltimateCornPlus.PlantID})", "<color=#0000FF>究极玉米投手每次攻击有70%概率投出究极玉米粒，究极玉米粒180伤害，30冰冻值，25%投出究极黄油，5%投出究极加农炮</color>\n<color=#0000FF>副炮现在每次攻击有20%射出究极黄油，究极黄油可以定身僵尸3s，累计15冰冻值，250伤害</color>\n\n<color=#3D1400>作者：梧萱梦汐X（适配）、理科疯子</color>\n<color=#3D1400>贴图作者：@事磁瓜吧</color>\n\n<color=#905000>韧性：</color><color=#FF0000>500</color>\n<color=#905000>伤害：</color><color=#FF0000>70%投出究极玉米粒，100伤害，30冰冻值；25%投出究极黄油，200伤害，15冰冻值；5%投出究极加农炮，1800伤害</color>\n<color=#905000>融合配方：</color><color=#FF0000>究极加农炮+玉米投手</color>\n<color=#905000>词条1：</color><color=#FF0000>求生玉：本身血量低于300时，投掷出黄油的概率提升到1/2，僚机伤害360*2/s</color>\n");
	}
}
