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

namespace BigPortalGatling;

[BepInPlugin("Ttpersik", "BigPortalGatling", "1.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<BigPortalGatling>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "bigportalgatling" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		CustomCore.RegisterCustomPlant<BigGatling, BigPortalGatling>(1999, assetBundle.GetAsset<GameObject>("BigPortalGatlingPrefab"), assetBundle.GetAsset<GameObject>("BigPortalGatlingPreview"), new List<(int, int)>(), 0.3f, 0f, 80, 1000, 15f, 900);
		CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)1161, (BucketType)11, (PlantType)1999);
		CustomCore.TypeMgrExtra.DoubleBoxPlants.Add((PlantType)1999);
		CustomCore.AddPlantAlmanacStrings(1999, "超时空机枪炮台(1999)", "持续发射大量超时空豌豆,攻速会逐渐加快.\n\n<color=#3D1400>伤害：</color><color=red>0/120</color>\n<color=#3D1400>特点：</color><color=red>同豌豆机枪炮台，子弹特点同超时空豌豆射手，对领袖僵尸只造成120点伤害。</color>\n<color=#3D1400>融合配方：</color><color=red>机枪豌豆炮台（底座）+时空碎片</color>\n<color=#3D1400>\n我与宇宙有联系。我是宇宙的重要组成部分。我能够阻止任何僵尸，这只是我的一种爱好。</color>");
	}
}
