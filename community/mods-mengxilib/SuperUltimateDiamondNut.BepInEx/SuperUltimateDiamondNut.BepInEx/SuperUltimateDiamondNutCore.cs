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

namespace SuperUltimateDiamondNut.BepInEx;

[BepInPlugin("inf75.superultimatediamondnut", "SuperUltimateDiamondNut", "1.0")]
public class SuperUltimateDiamondNutCore : BasePlugin
{
	public const int DiamondNutId = 5126;

	public const int BigBowlingId = 5127;

	public const int UltimateDiamondNutId = 5128;

	public const int BigDiamondNutId = 5129;

	public const int BigSunNutType = 251;

	internal static GameObject s_bigNutPrefab1;

	internal static GameObject s_bigNutPrefab2;

	public override void Load()
	{
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<DiamondNutComponent>();
		ClassInjector.RegisterTypeInIl2Cpp<UltimateDiamondNutComponent>();
		ClassInjector.RegisterTypeInIl2Cpp<DiamondBallRollComponent>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "superultimatediamondnut" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		try
		{
			s_bigNutPrefab1 = assetBundle.GetAsset<GameObject>("BigDiamondNutPrefab1");
		}
		catch
		{
			s_bigNutPrefab1 = null;
		}
		try
		{
			s_bigNutPrefab2 = assetBundle.GetAsset<GameObject>("BigDiamondNutPrefab2");
		}
		catch
		{
			s_bigNutPrefab2 = null;
		}
		CustomCore.RegisterCustomPlant<SuperSunNut, DiamondNutComponent>(5126, assetBundle.GetAsset<GameObject>("SuperDiamondNutPrefab1"), assetBundle.GetAsset<GameObject>("SuperDiamondNutPreview1"), new List<(int, int)>(2)
		{
			(905, 31),
			(31, 905)
		}, 3f, 0f, 20, 4000, 7.5f, 800);
		CustomCore.AddFusion(5126, 905, 31);
		CustomCore.AddFusion(5126, 31, 905);
		CustomCore.AddFusion(905, 5126, 1);
		CustomCore.AddFusion(905, 1, 5126);
		CustomCore.CustomPlantClicks[(PlantType)5126] = DiamondNutComponent.OnClick;
		CustomCore.RegisterCustomPlant<UltimateSunNut, UltimateDiamondNutComponent>(5128, assetBundle.GetAsset<GameObject>("UltimateDiamondNutPrefab"), assetBundle.GetAsset<GameObject>("UltimateDiamondNutPreview"), new List<(int, int)>(4)
		{
			(5126, 3),
			(3, 5126),
			(963, 31),
			(31, 963)
		}, 3f, 0f, 20, 4000, 7.5f, 800);
		CustomCore.AddFusion(5128, 5126, 3);
		CustomCore.AddFusion(5128, 3, 5126);
		CustomCore.AddFusion(5128, 963, 31);
		CustomCore.AddFusion(5128, 31, 963);
		CustomCore.AddFusion(963, 5128, 1);
		CustomCore.AddFusion(963, 1, 5128);
		CustomCore.CustomPlantClicks[(PlantType)5128] = UltimateDiamondNutComponent.OnClick;
		CustomCore.RegisterCustomPlant<BigSunNut>(5127, assetBundle.GetAsset<GameObject>("BigDiamondNutPrefab1"), assetBundle.GetAsset<GameObject>("BigDiamondNutPreview1"), new List<(int, int)>(), 3f, 0f, 1200, 4000, 5f, 0);
		CustomCore.RegisterCustomPlant<BigSunNut>(5129, assetBundle.GetAsset<GameObject>("BigDiamondNutPrefab2"), assetBundle.GetAsset<GameObject>("BigDiamondNutPreview2"), new List<(int, int)>(), 3f, 0f, 1200, 4000, 7.5f, 150);
		try
		{
			GameObject asset = assetBundle.GetAsset<GameObject>("BigDiamondNutPreview2");
			if (asset != null)
			{
				SpriteRenderer componentInChildren = asset.GetComponentInChildren<SpriteRenderer>();
				if (componentInChildren != null && componentInChildren.sprite != null)
				{
					CustomCore.RegisterCustomSprite(5129, componentInChildren.sprite);
				}
			}
		}
		catch
		{
		}
		CustomCore.TypeMgrExtra.IsNut.Add((PlantType)5126);
		CustomCore.TypeMgrExtra.IsNut.Add((PlantType)5128);
		CustomCore.TypeMgrExtra.IsNut.Add((PlantType)5127);
		CustomCore.TypeMgrExtra.IsNut.Add((PlantType)5129);
		CustomCore.TypeMgrExtra.BigNut.Add((PlantType)5129);
		CustomCore.TypeMgrExtra.BigNut.Add((PlantType)5127);
		CustomCore.AddPlantAlmanacStrings(5126, "钻石帝果", "受击会获得金钱。消耗金钱来生成可被增幅的巨型保龄球并回血。\n<color=#0000ff>阳光帝果同人亚种</color>\n\n<color=#3D1400>贴图作者：@林秋-AutumnLin</color>\n<color=#3D1400>转化配方：</color><color=red>向日葵←→金盏花</color>\n<color=#3D1400>韧性：</color><color=red>4000</color>\n<color=#3D1400>特点：</color><color=red>\n①受伤后，免疫该伤害，固定受伤50并掉落100钱币\n②点击会消耗3000金钱，然后：\n·回复1倍韧性的血量\n·生成1个巨型钻石坚果，在停止点击的1秒后开始滚动。滚动前，点击不会生成新的巨型钻石坚果，而是改为增幅其体型和伤害\n<color=#3D1400>巨型钻石坚果</color>：直线滚动，伤害为1200/0.02秒\n<color=#3D1400>词条1</color>:无关痛痒：钻石帝果（以其进阶）的固定受伤减至10点\n<color=#3D1400>词条2</color>:妙手回春：钻石帝果（以其进阶）点击消耗金钱降至40%</color>\n\n<color=#3D1400>钻石帝果每次和阳光帝果一起出场时，僵尸们总是四散而逃，每当记者采访他时，他总说：“阳光帝果生产阳光时，我反射的光照就会闪瞎他们的眼睛。”这时记者都会一口同声说一句：“天怎么黑了？”</color>");
		CustomCore.AddPlantAlmanacStrings(5128, "究极钻石帝果", "从金钱中积蓄能量，以王国财宝展现实力，实现利上滚利。\n<color=#0000ff>钻石帝果进阶形态</color>\n\n<color=#3D1400>贴图作者：@林秋-AutumnLin</color>\n<color=#3D1400>融合配方：</color><color=red>究极阳光帝果底座+金盏花</color>\n<color=#3D1400>转化配方：</color><color=red>向日葵←→金盏花</color>\n<color=#3D1400>韧性：</color><color=red>4000</color>\n<color=#3D1400>特点：</color><color=red>\n①受伤后，免疫该伤害，固定受伤50并掉落100钱币\n②点击会消耗3000金钱，然后：\n·回复1倍韧性的血量\n·获得10点能量\n·生成1个巨型钻石坚果，在停止点击的1秒后开始滚动。滚动前，点击不会生成新的巨型钻石坚果，而是改为增幅其体型，伤害，和击退能力\n<color=#3D1400>巨型钻石坚果</color>：直线滚动，造成击退，伤害为1200/0.02秒。每当攻击到新的目标，掉落一次100金钱\n③每当金钱数增加时，获得1点能量\n④能量超过100时，自动消耗100点能量，召唤一个以被增幅5次的巨型钻石坚果</color>\n\n<color=#3D1400>“实验结束。”究极钻石帝果在炼金领域又一次突破，实验室收拾收尾时，此时火焰帝果带着绿叶体的研究来热情请教，究极钻石帝果无奈道，“我最多陪你玩7分钟。”</color>");
	}
}
