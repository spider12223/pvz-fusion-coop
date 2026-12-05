using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace GarlicChomper.BepInEx;

[BepInPlugin("inf75.garlicchomper", "GarlicChomper", "1.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<GarlicChomperComponent>();
		Console.WriteLine("[大蒜大嘴花] GarlicChomperComponent 已注册到 IL2CPP");
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "garlicchomper" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		GameObject asset = assetBundle.GetAsset<GameObject>("GarlicChomperPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("GarlicChomperPreview");
		asset.tag = "Plant";
		asset2.tag = "Preview";
		if (asset.GetComponent<Collider2D>() == null)
		{
			BoxCollider2D boxCollider2D = asset.AddComponent<BoxCollider2D>();
			boxCollider2D.size = new Vector2(1f, 1f);
			boxCollider2D.isTrigger = true;
		}
		if (asset.GetComponent<GarlicChomperComponent>() == null)
		{
			asset.AddComponent<GarlicChomperComponent>();
			Console.WriteLine("[大蒜大嘴花] 已为预制体添加GarlicChomperComponent");
		}
		CustomCore.RegisterCustomPlant<Chomper, GarlicChomperComponent>(2028, asset, asset2, new List<(int, int)>
		{
			(29, 5),
			(5, 29)
		}, 3f, 0f, 100, 300, 60f, 150);
		Console.WriteLine("[大蒜大嘴花] 植物 2028 已注册，预制体: " + asset.name);
		CustomCore.AddPlantAlmanacStrings(2028, "大蒜大嘴花(2028)", "大蒜大嘴花能够吞噬僵尸，并根据僵尸的蒜值调整消化时间。\n<color=#3D1400>作者：梧萱梦汐X</color>\n<color=#3D1400>特点：</color><color=red>食人花类植物，伤害为秒杀（吞噬），基础消化时间30秒。被吞下的僵尸如果有蒜值，则消化时间为30秒/蒜值，蒜值无上限</color>\n<color=#3D1400>融合配方：</color><color=red>大蒜+大嘴花</color>\n<color=#3D1400>花费：</color><color=red>150</color>\n<color=#3D1400>冷却时间：</color><color=red>60s</color>\n<color=#3D1400>大蒜大嘴花结合了大嘴花的吞噬能力和大蒜的蒜值机制，能够根据僵尸身上的蒜值调整消化时间，蒜值越高消化越快。蒜值1级消化30秒，2级消化15秒，3级消化10秒，4级消化7.5秒，5级消化6秒，蒜值无上限。</color>");
	}
}
