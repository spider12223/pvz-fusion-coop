using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace PumpkinSquash.BepInEx;

[BepInPlugin("inf75.pumpkinsquash", "PumpkinSquash", "1.0.0")]
public class Core : BasePlugin
{
	internal const int PlantId = 5082;

	private const float PlantCooldown = 30f;

	private const int PlantSunCost = 50;

	public override void Load()
	{
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<PumpkinSquashComponent>();
		AssetBundle assetBundle;
		try
		{
			assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "pumpkinsquash" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		}
		catch (Exception ex)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(13, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[南瓜] 资源包加载失败：");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log.LogError(bepInExErrorLogInterpolatedStringHandler);
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("PumpkinSquashPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("PumpkinSquashPreview");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[南瓜] 无法在 AssetBundle 中找到 PumpkinSquashPrefab/PumpkinSquashPreview，请确认资源名称。");
			return;
		}
		asset.tag = "Plant";
		asset2.tag = "Preview";
		try
		{
			CustomCore.RegisterCustomPlant<Squash, PumpkinSquashComponent>(5082, asset, asset2, new List<(int, int)>(), 0f, 0f, 0, 1800, 30f, 50);
		}
		catch (Exception ex2)
		{
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler2 = new BepInExErrorLogInterpolatedStringHandler(12, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler2.AppendLiteral("[南瓜] 注册植物失败：");
				bepInExErrorLogInterpolatedStringHandler2.AppendFormatted(ex2.Message);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler2);
			return;
		}
		CustomCore.RegisterCustomCardToColorfulCards((PlantType)5082);
		CustomCore.AddPlantAlmanacStrings(5082, "南瓜", "<color=#3D1400>作者：</color><color=#FF0000>梧萱梦汐X、墨乌鸽</color>\r\n<color=#3D1400>特性：</color><color=#FF0000>低矮彩卡</color>\r\n<color=#3D1400>伤害：</color><color=#FF0000>3600</color>\r\n<color=#3D1400>锁敌范围：</color><color=#FF0000>右侧三格</color>\r\n<color=#3D1400>特点：</color>\r\n<color=#FF0000>①跳跃至瞄准目标位置，造成3×3范围的3600伤害，随后进行滚动，直至出地图右侧（对僵尸持续造成600伤害，击退0.75格）</color>\r\n<color=#FF0000>②如果僵尸血量<3600时，无视任何减伤限伤秒杀</color>\r\n\r\n<color=#3D1400>宝开语：</color><color=#FF0000>他与他的伙计南瓜壳不同，他天生就有脑壳，因此那些南瓜壳都很羡慕他。但他总对我说，有脑壳是为了隐藏住那个炸弹</color>");
		Log.LogInfo("[南瓜] 注册完成。");
	}
}
