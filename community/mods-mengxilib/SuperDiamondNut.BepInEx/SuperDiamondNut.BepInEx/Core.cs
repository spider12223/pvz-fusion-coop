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

namespace SuperDiamondNut.BepInEx;

[BepInPlugin("inf75.superdiamondnut", "SuperDiamondNut", "1.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<SuperDiamondNut>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "superdiamondnut" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		CustomCore.RegisterCustomPlant<SuperSunNut, SuperDiamondNut>(161, assetBundle.GetAsset<GameObject>("SuperDiamondNutPrefab"), assetBundle.GetAsset<GameObject>("SuperDiamondNutPreview"), new List<(int, int)> { (905, 31) }, 3f, 0f, 20, 4000, 7.5f, 800);
		CustomCore.CustomPlantClicks[(PlantType)161] = SuperDiamondNut.SummonAndRecover;
		CustomCore.AddFusion(905, 161, 1);
		CustomCore.RegisterCustomPlant<BigWallNut>(162, assetBundle.GetAsset<GameObject>("BigDiamondNutPrefab"), assetBundle.GetAsset<GameObject>("BigDiamondNutPreview"), new List<(int, int)>(), 3f, 0f, 1800, 4000, 7.5f, 150);
		CustomCore.TypeMgrExtra.IsNut.Add((PlantType)161);
		CustomCore.TypeMgrExtra.BigNut.Add((PlantType)162);
		CustomCore.TypeMgrExtra.IsIcePlant.Add((PlantType)162);
		CustomCore.AddPlantAlmanacStrings(161, "钻石帝果(161)", "点击生成钻石保龄球\n<color=#3D1400>贴图作者：@林秋AutumnLin</color>\n<color=#3D1400>特点：</color><color=red>阳光帝果亚种，使用金盏花、向日葵切换，花费3000钱币生成1800/帧伤的钻石保龄球</color>\n<color=#3D1400>融合配方：</color><color=red>阳光帝果+金盏花</color>\n<color=#3D1400>钻石帝果每次和阳光帝果一起出场时，僵尸们总是四散而逃，每当记者采访他时，他总说：“阳光帝果生产阳光时，我反射的光照就会闪瞎他们的眼睛。”这时记者都会一口同声说一句：“天怎么黑了？”</color>");
		CustomCore.AddPlantAlmanacStrings(162, "钻石保龄球(162)", "就是个换皮大保龄球...吗？\n<color=#3D1400>贴图作者：@林秋AutumnLin</color>\n<color=#3D1400>伤害：</color><color=red>1800/帧伤</color>\n<color=#3D1400>！</color>");
	}
}
