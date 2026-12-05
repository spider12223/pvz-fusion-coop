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

namespace PresentImitater.BepInEx;

[BepInPlugin("presentimitater.plugin", "PresentImitater", "1.0")]
public class Core : BasePlugin
{
	public static Core Instance { get; private set; }

	public override void Load()
	{
		Instance = this;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<PresentImitater>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "presentimitater" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		List<(int, int)> fusions = new List<(int, int)>
		{
			(256, 245),
			(245, 256)
		};
		CustomCore.RegisterCustomPlant<DiamondImitater, PresentImitater>(PresentImitater.PlantID, assetBundle.GetAsset<GameObject>("PresentImitaterPrefab"), assetBundle.GetAsset<GameObject>("PresentImitaterPreview"), fusions, 0f, 0f, 0, 300, 60f, 125);
		CustomCore.AddPlantAlmanacStrings(PresentImitater.PlantID, $"礼盒模仿者({PresentImitater.PlantID})", "礼盒模仿者\n\n<color=#3D1400>作者：梧萱梦汐X、橙源是咸鱼</color>\n\n<color=#3D1400>特点：</color>\n<color=red>①模仿植物后消失，掉落融合过程中带有该植物的上位植物的卡片</color>\n<color=red>②若该植物没有上位植物，则掉落该植物自身，并使下一次种植该植物返还75阳光</color>\n\n<color=#3D1400>星辉：</color>\n<color=red>种植时有" + 10 + "%概率进入星辉状态。星辉状态下模仿时会弹出窗口，可自行指定要模仿的融合植物；模仿出的植物卡牌种植后直接处于星辉状态</color>\n\n花费：<color=red>125</color>\n韧性：<color=red>300</color>\n冷却：<color=red>60秒</color>\n融合配方：惊喜礼盒+模仿者（底座）");
		CustomCore.RegisterCustomCardToColorfulCards((PlantType)PresentImitater.PlantID);
		Log.LogInfo("礼盒模仿者插件加载完成");
	}
}
