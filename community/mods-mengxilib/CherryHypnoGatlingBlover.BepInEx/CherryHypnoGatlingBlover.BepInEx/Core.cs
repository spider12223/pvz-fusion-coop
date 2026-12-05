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

namespace CherryHypnoGatlingBlover.BepInEx;

[BepInPlugin("likefengzi.CherryHypnoGatlingBlover", "CherryHypnoGatlingBlover", "1.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<CherryHypnoGatlingBlover>();
		ClassInjector.RegisterTypeInIl2Cpp<Bullet_HypnoCherry>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "cherryhypnogatlingblover" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		CustomCore.RegisterCustomPlant<Shooter, CherryHypnoGatlingBlover>(CherryHypnoGatlingBlover.PlantID, assetBundle.GetAsset<GameObject>("CherryHypnoGatlingBloverPrefab"), assetBundle.GetAsset<GameObject>("CherryHypnoGatlingBloverPreview"), new List<(int, int)>
		{
			(1176, 901),
			(901, 1176)
		}, 1.5f, 0f, 300, 300, 20f, 1200);
		CustomCore.TypeMgrExtra.FlyingPlants.Add((PlantType)CherryHypnoGatlingBlover.PlantID);
		CustomCore.RegisterCustomBullet<Bullet_superCherry, Bullet_HypnoCherry>((BulletType)CherryHypnoGatlingBlover.BulletID, assetBundle.GetAsset<GameObject>("Bullet_HypnoCherry"));
		int plantID = CherryHypnoGatlingBlover.PlantID;
		string text = "飞天樱魅射手(";
		CustomCore.AddPlantAlmanacStrings(plantID, text + ((object)(PlantType)CherryHypnoGatlingBlover.PlantID/*cast due to constrained. prefix*/).ToString() + ")", "<color=#0000FF>拥有魅惑的飞樱，子弹概率会把僵尸魅惑并转化为究极机枪读报</color>\n\n<color=#3D1400>作者：梧萱梦汐X、理科疯子、白羽丶最爱究喷了</color>\n\n<color=#905000>韧性：</color><color=#FF0000>300</color>\n<color=#905000>伤害：</color><color=#FF0000>300</color>\n<color=#905000>融合配方：</color><color=#FF0000>究极樱桃射手+魅惑三叶草</color>\n\n<color=#905000>特点：</color><color=#FF0000>对低于1.5s攻速的植物，攻速会同步下方植物</color>\n<color=#FF0000>对40%以下血量的僵尸有概率魅惑，魅惑后有10%的概率将僵尸转化为魅惑樱机二爷</color>\n<color=#FF0000>铲除后将会同时掉落究极樱桃射手和魅惑三叶草两颗卡片</color>\n\n<color=#905000>\"装b，我让你飞起来，听到没小b崽子\"飞天樱魅射手每天都在其他植物面前说这句话，但是其他植物一直都没有降低让她飞到自己头上的渴望</color>");
	}
}
