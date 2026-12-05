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

namespace ObsidianCaltropFortress.BepInEx;

[BepInPlugin("inf75.obsidiancaltropfortress", "ObsidianCaltropFortress", "1.0.0")]
public class Core : BasePlugin
{
	internal const int PlantId = 1742;

	internal const int PlantToughness = 64000;

	private const float PlantCooldown = 20f;

	private const int PlantSunCost = 900;

	private const int FortressNutId = 1266;

	private const int ObsidianWallNutId = 931;

	public override void Load()
	{
		Log.LogInfo("[玄钢堡垒坚果] 开始加载插件...");
		Console.WriteLine("[玄钢堡垒坚果] 开始加载插件...");
		Debug.Log("[玄钢堡垒坚果] 开始加载插件...");
		HarmonyLib.Harmony harmony = HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ManualLogSource log = Log;
		bool isEnabled = true;
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(26, 1, ref isEnabled);
		if (isEnabled)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[玄钢堡垒坚果] Harmony补丁已注册，ID: ");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(harmony.Id);
		}
		log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		Console.WriteLine("[玄钢堡垒坚果] Harmony补丁已注册，ID: " + harmony.Id);
		Debug.Log("[玄钢堡垒坚果] Harmony补丁已注册，ID: " + harmony.Id);
		Patches patchInfo = HarmonyLib.Harmony.GetPatchInfo(typeof(Plant).GetMethod("Crashed"));
		if (patchInfo != null)
		{
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(49, 2, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[玄钢堡垒坚果] Plant.Crashed补丁信息: Prefixes=");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(patchInfo.Prefixes?.Count ?? 0);
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral(", Postfixes=");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(patchInfo.Postfixes?.Count ?? 0);
			}
			log2.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			Console.WriteLine($"[玄钢堡垒坚果] Plant.Crashed补丁信息: Prefixes={patchInfo.Prefixes?.Count ?? 0}, Postfixes={patchInfo.Postfixes?.Count ?? 0}");
		}
		else
		{
			Log.LogWarning("[玄钢堡垒坚果] 无法获取Plant.Crashed补丁信息！");
			Console.WriteLine("[玄钢堡垒坚果] 无法获取Plant.Crashed补丁信息！");
		}
		ClassInjector.RegisterTypeInIl2Cpp<ObsidianCaltropFortressComponent>();
		Log.LogInfo("[玄钢堡垒坚果] ObsidianCaltropFortressComponent已注册");
		Console.WriteLine("[玄钢堡垒坚果] ObsidianCaltropFortressComponent已注册");
		AssetBundle assetBundle;
		try
		{
			assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "obsidiancaltropfortress" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		}
		catch (Exception ex)
		{
			ManualLogSource log3 = Log;
			bool isEnabled3 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(17, 1, ref isEnabled3);
			if (isEnabled3)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[玄钢堡垒坚果] 资源包加载失败：");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log3.LogError(bepInExErrorLogInterpolatedStringHandler);
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("ObsidianCaltropFortressPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("ObsidianCaltropFortressPreview");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[玄钢堡垒坚果] 无法在 AssetBundle 中找到 ObsidianCaltropFortressPrefab/ObsidianCaltropFortressPreview，请确认资源名称。");
			return;
		}
		asset.tag = "Plant";
		asset2.tag = "Preview";
		asset.transform.localScale = new Vector3(0.45f, 0.45f, 0.45f);
		asset2.transform.localScale = new Vector3(0.45f, 0.45f, 0.45f);
		try
		{
			CustomCore.RegisterCustomPlant<Plant, ObsidianCaltropFortressComponent>(1742, asset, asset2, new List<(int, int)>
			{
				(1266, 931),
				(931, 1266)
			}, 0f, 0f, 0, 64000, 20f, 900);
		}
		catch (Exception ex2)
		{
			ManualLogSource log4 = Log;
			bool isEnabled4 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler2 = new BepInExErrorLogInterpolatedStringHandler(16, 1, ref isEnabled4);
			if (isEnabled4)
			{
				bepInExErrorLogInterpolatedStringHandler2.AppendLiteral("[玄钢堡垒坚果] 注册植物失败：");
				bepInExErrorLogInterpolatedStringHandler2.AppendFormatted(ex2.Message);
			}
			log4.LogError(bepInExErrorLogInterpolatedStringHandler2);
			return;
		}
		CustomCore.TypeMgrExtra.IsNut.Add((PlantType)1742);
		CustomCore.TypeMgrExtra.IsTallNut.Add((PlantType)1742);
		CustomCore.TypeMgrExtra.DoubleBoxPlants.Add((PlantType)1742);
		CustomCore.AddPlantAlmanacStrings(1742, "玄钢堡垒坚果（1742）", "疑似监狱外墙成精\n\n<color=#3D1400>作者：</color><color=#FF0000>梧萱梦汐X、一只读报帝果</color>\n<color=#3D1400>韧性：</color><color=#FF0000>64000</color>\n<color=#3D1400>融合配方：</color><color=#FF0000>堡垒坚果+玄钢坚果</color>\n<color=#3D1400>特点：</color><color=#FF0000>限伤1000，每15秒回血2560，拥有100%反伤，免疫碾压并击退，车辆碾压时直接扎爆车辆(不包括领袖与三级类车)，扎爆车辆时自身受伤500</color>\n\n<color=#3D1400>宝开语：</color>\n“嘿，毛头小子”堡垒坚果不喜欢他被这么叫，但其实他是刺头小子(来自：一个小植僵僵)");
		Log.LogInfo("[玄钢堡垒坚果] 注册完成。");
	}
}
