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

namespace CherryPepperSuperHypnoDoom.BepInEx;

[BepInPlugin("inf75.cherrypeppersuperhypnodoom", "CherryPepperSuperHypnoDoom", "1.0")]
public class Core : BasePlugin
{
	public static AssetBundle assetBundle;

	public override void Load()
	{
		assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "cherrypeppersuperhypnodoom" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<CherryPepperSuperHypnoDoomMono>();
		CustomCore.RegisterCustomPlant<Plant, CherryPepperSuperHypnoDoomMono>(5188, assetBundle.GetAsset<GameObject>("CherryPepperSuperHypnoDoomPrefab"), assetBundle.GetAsset<GameObject>("CherryPepperSuperHypnoDoomPreview"), new List<(int, int)>
		{
			(928, 1179),
			(1179, 928)
		}, 3f, 0f, 0, 300, 60f, 1800);
		CustomCore.AddFusion(5188, 928, 1179);
		CustomCore.AddFusion(5188, 1179, 928);
		CustomCore.AddPlantAlmanacStrings(5188, "湮灭菇", "将全场所有僵尸转化为魅惑的樱桃机枪硕士僵尸\n<color=#3D1400>作者：</color><color=red>梧萱梦汐X、天边的未知数</color>\n<color=#3D1400>特点：</color><color=red>湮灭菇的终极能力，将全场所有僵尸转化为魅惑的樱桃机枪硕士僵尸。转化的同时在本格生成一个樱桃辣椒。魅惑僵尸死亡后造成毁灭菇爆炸。</color>\n<color=#3D1400>融合配方：</color><color=red>幻灭菇+樱桃辣椒</color>\n<color=#3D1400>湮灭菇结合了幻灭菇和樱桃辣椒的力量，拥有将敌人转化为盟友的能力。</color>");
	}
}
