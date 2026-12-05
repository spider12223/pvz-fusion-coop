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

namespace WaterDrop.BepInEx;

[BepInPlugin("inf75.waterdrop", "WaterDrop", "1.0")]
public class Core : BasePlugin
{
	public const int PlantID = 1743;

	public static AssetBundle assetBundle;

	public static GameObject bombParticlePrefab;

	public override void Load()
	{
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<WaterDropComponent>();
		assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "waterdrop" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		try
		{
			bombParticlePrefab = assetBundle.GetAsset<GameObject>("WaterDropBombParticle");
			if (bombParticlePrefab != null)
			{
				Console.WriteLine("[WaterDrop] 粒子特效预制体加载成功");
			}
			else
			{
				Console.WriteLine("[WaterDrop] 警告：未找到粒子特效预制体 WaterDropBombParticle");
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("[WaterDrop] 加载粒子特效预制体失败: " + ex.Message);
		}
		CustomCore.RegisterCustomPlant<CherryJalapeno, WaterDropComponent>(1743, assetBundle.GetAsset<GameObject>("WaterDropPrefab"), assetBundle.GetAsset<GameObject>("WaterDropPreview"), new List<(int, int)>(), 0f, 0f, 300, 300, 60f, 3000);
		string text = "水滴\n\n";
		text += "<color=#3D1400>作者：</color><color=red>梧萱梦汐X</color>\n";
		text += "<color=#3D1400>伤害：</color><color=red>300（小范围帧伤）</color>\n";
		text += "<color=#3D1400>阳光：</color><color=red>3000</color>\n";
		text += "<color=#3D1400>冷却：</color><color=red>60秒</color>\n";
		text += "<color=#3D1400>类型：</color><color=red>彩卡</color>\n\n";
		text += "<color=#3D1400>特点：</color>\n";
		text += "<color=red>①种植后等待1秒向前飞去</color>\n";
		text += "<color=red>②击退碰到的僵尸并造成300的范围伤害</color>\n";
		text += "<color=red>③命中一个僵尸后，调转方向追踪瞄准场上下一个随机僵尸</color>\n";
		text += "<color=red>④重复击退碰撞造成伤害，直到场上不再存在僵尸则飞出场外</color>\n";
		CustomCore.AddPlantAlmanacStrings(1743, $"水滴({1743})", text);
		CustomCore.RegisterCustomCardToColorfulCards((PlantType)1743);
		Console.WriteLine($"[WaterDrop] 插件加载完成，植物 ID: {1743}");
	}
}
