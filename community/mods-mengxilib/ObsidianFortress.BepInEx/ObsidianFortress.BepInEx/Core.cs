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

namespace ObsidianFortress.BepInEx;

[BepInPlugin("inf75.obsidianfortress", "ObsidianFortress", "1.0.0")]
public class Core : BasePlugin
{
	internal const int PlantId = 2029;

	internal const int PlantToughness = 256000;

	private const float PlantCooldown = 20f;

	private const int PlantSunCost = 900;

	private const int FortressNutId = 1266;

	private const int ObsidianTallNutId = 913;

	public override void Load()
	{
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<ObsidianFortressComponent>();
		AssetBundle assetBundle;
		try
		{
			assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "obsidianfortress" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		}
		catch (Exception ex)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(16, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[黑曜石堡垒] 资源包加载失败：");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log.LogError(bepInExErrorLogInterpolatedStringHandler);
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("ObsidianFortressPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("ObsidianFortressPreview");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[黑曜石堡垒] 无法在 AssetBundle 中找到 ObsidianFortressPrefab/ObsidianFortressPreview，请确认资源名称。");
			return;
		}
		asset.tag = "Plant";
		asset2.tag = "Preview";
		asset.transform.localScale = new Vector3(0.45f, 0.45f, 0.45f);
		asset2.transform.localScale = new Vector3(0.45f, 0.45f, 0.45f);
		try
		{
			CustomCore.RegisterCustomPlant<Plant, ObsidianFortressComponent>(2029, asset, asset2, new List<(int, int)>
			{
				(1266, 913),
				(913, 1266)
			}, 0f, 0f, 0, 256000, 20f, 900);
		}
		catch (Exception ex2)
		{
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler2 = new BepInExErrorLogInterpolatedStringHandler(15, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler2.AppendLiteral("[黑曜石堡垒] 注册植物失败：");
				bepInExErrorLogInterpolatedStringHandler2.AppendFormatted(ex2.Message);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler2);
			return;
		}
		CustomCore.TypeMgrExtra.IsNut.Add((PlantType)2029);
		CustomCore.TypeMgrExtra.IsTallNut.Add((PlantType)2029);
		CustomCore.TypeMgrExtra.DoubleBoxPlants.Add((PlantType)2029);
		CustomCore.AddPlantAlmanacStrings(2029, "黑曜石堡垒（2029）", "坚不可摧的城墙\n\n<color=#3D1400>作者：</color><color=#FF0000>梧萱梦汐X、一只读报帝果</color>\n<color=#3D1400>韧性：</color><color=#FF0000>256000</color>\n<color=#3D1400>配方：</color><color=#FF0000>堡垒坚果+黑曜石高坚果</color>\n<color=#3D1400>特点：</color><color=#FF0000>高大植物，免疫碾压，每15秒回血2560，限伤500，免疫沉默、矿镐、诅咒。为周围承伤并减伤90%，先减后限，为前后的植物提供防碾压功能，同时每10秒为前后大部分类型的植物赋予攻速提升，持续5秒。每秒对前后0.5格僵尸造成5000伤害。</color>\n<color=#3D1400>限制：</color><color=#FF0000>禁止种植于最右格。</color>\n\n这个身材高大的家伙从未移动过，大家都觉得他是个忠于保护其他植物的志士，但其实他是被黑曜石焊在了原地");
		Log.LogInfo("[黑曜石堡垒] 注册完成。");
	}
}
