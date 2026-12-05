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

namespace ButterShooter;

[BepInPlugin("ButterShooter", "ButterShooter", "1.0.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		Log.LogInfo("ButterShooter: 开始加载插件...");
		new HarmonyLib.Harmony("ButterShooter").PatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		Log.LogInfo("ButterShooter: Harmony补丁已注册");
		ClassInjector.RegisterTypeInIl2Cpp<ButterShooter>();
		Log.LogInfo("ButterShooter: 类型已注册到Il2Cpp");
		LogResourceInfo();
		AssetBundle assetBundle = LoadAssetBundle();
		if (assetBundle == null)
		{
			Log.LogError("ButterShooter: AssetBundle 加载失败，插件初始化终止");
			return;
		}
		RegisterCustomPlant(assetBundle);
		AddPlantAlmanacStrings();
		Log.LogInfo("ButterShooter: 插件加载完成");
	}

	private void LogResourceInfo()
	{
		Log.LogInfo("ButterShooter: 检查程序集中包含的资源...");
		string[] manifestResourceNames = System.Reflection.Assembly.GetExecutingAssembly().GetManifestResourceNames();
		ManualLogSource log = Log;
		bool isEnabled = true;
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(25, 1, ref isEnabled);
		if (isEnabled)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("ButterShooter: 找到 ");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(manifestResourceNames.Length);
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral(" 个嵌入资源:");
		}
		log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		string[] array = manifestResourceNames;
		foreach (string t in array)
		{
			ManualLogSource log2 = Log;
			bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(4, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("  - ");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(t);
			}
			log2.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		}
	}

	private AssetBundle LoadAssetBundle()
	{
		AssetBundle.UnloadAllAssetBundles(unloadAllObjects: false);
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "kernelshooter" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle != null)
		{
			Log.LogInfo("ButterShooter: AssetBundle 加载成功");
		}
		return assetBundle;
	}

	private void RegisterCustomPlant(AssetBundle assetBundle)
	{
		bool isEnabled = true;
		try
		{
			CustomCore.RegisterCustomPlant<Shooter, ButterShooter>(ButterShooter.PlantID, assetBundle.GetAsset<GameObject>("KernelShooterPrefab"), assetBundle.GetAsset<GameObject>("KernelShooterPreview"), new List<(int, int)>
			{
				(0, 28),
				(28, 0)
			}, 2.5f, 0f, 80, 300, 15f, 200);
			ManualLogSource log = Log;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(30, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("ButterShooter: 植物已注册，PlantID: ");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(ButterShooter.PlantID);
			}
			log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		}
		catch (Exception ex)
		{
			ManualLogSource log2 = Log;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(23, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("ButterShooter: 植物注册失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler);
			throw;
		}
	}

	private void AddPlantAlmanacStrings()
	{
		try
		{
			CustomCore.AddPlantAlmanacStrings(ButterShooter.PlantID, $"黄油射手({ButterShooter.PlantID})", GetPlantDescription());
			Log.LogInfo("ButterShooter: 植物图鉴信息已添加");
		}
		catch (Exception ex)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(27, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("ButterShooter: 添加植物图鉴信息失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}

	private string GetPlantDescription()
	{
		return "黄油射手发射混合子弹来攻击僵尸，是你的第***道防线\n\n<color=#3D1400>作者：梧萱梦汐X（复刻）</color>\n<color=#3D1400>伤害：</color><color=red>80/2.5秒</color>\n<color=#3D1400>特点：</color><color=red>50%概率发射豌豆子弹，50%概率发射黄油子弹，双倍射速</color>\n<color=#3D1400>融合配方：</color><color=red>豌豆射手+玉米投手</color>\n<color=#3D1400>\n</color><color=#3D1400>在大家看来，我可能与众不同，我的外形让许多植物感到惊讶，许多人经常说「至少给我一小块你的黄油吧！」。</color>";
	}
}
