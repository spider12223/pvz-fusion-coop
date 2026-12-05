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

namespace WinterMelonPeaShooter;

[BepInPlugin("WinterMelonPeaShooter", "WinterMelonPeaShooter", "1.0.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		Log.LogInfo("WinterMelonPeaShooter: 开始加载插件...");
		new HarmonyLib.Harmony("WinterMelonPeaShooter").PatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		Log.LogInfo("WinterMelonPeaShooter: Harmony补丁已启用");
		ClassInjector.RegisterTypeInIl2Cpp<WinterMelonPeaShooter>();
		ClassInjector.RegisterTypeInIl2Cpp<Bullet_WinterMelon>();
		Log.LogInfo("WinterMelonPeaShooter: 类型已注册到Il2Cpp");
		LogResourceInfo();
		AssetBundle assetBundle = LoadAssetBundle();
		if (assetBundle == null)
		{
			Log.LogError("WinterMelonPeaShooter: AssetBundle 加载失败，插件初始化终止");
			return;
		}
		RegisterCustomPlant(assetBundle);
		AddPlantAlmanacStrings();
		Log.LogInfo("WinterMelonPeaShooter: 插件加载完成");
	}

	private void LogResourceInfo()
	{
		Log.LogInfo("WinterMelonPeaShooter: 检查程序集中包含的资源...");
		string[] manifestResourceNames = System.Reflection.Assembly.GetExecutingAssembly().GetManifestResourceNames();
		ManualLogSource log = Log;
		bool isEnabled = true;
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(33, 1, ref isEnabled);
		if (isEnabled)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("WinterMelonPeaShooter: 找到 ");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(manifestResourceNames.Length);
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral(" 个嵌入资源:");
		}
		log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		string[] array = manifestResourceNames;
		foreach (string t in array)
		{
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(4, 1, ref isEnabled2);
			if (isEnabled2)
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
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "wintermelonpeashooter" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle != null)
		{
			Log.LogInfo("WinterMelonPeaShooter: AssetBundle 加载成功");
		}
		return assetBundle;
	}

	private void RegisterCustomPlant(AssetBundle assetBundle)
	{
		try
		{
			Log.LogInfo("WinterMelonPeaShooter: 开始注册植物...");
			GameObject asset = assetBundle.GetAsset<GameObject>("WinterMelonPeashooterPrefab");
			GameObject asset2 = assetBundle.GetAsset<GameObject>("WinterMelonPeashooterPreview");
			if (asset == null)
			{
				Log.LogError("WinterMelonPeaShooter: 无法找到WinterMelonPeashooterPrefab");
				return;
			}
			if (asset2 == null)
			{
				Log.LogError("WinterMelonPeaShooter: 无法找到WinterMelonPeashooterPreview");
				return;
			}
			Log.LogInfo("WinterMelonPeaShooter: AssetBundle资源检查完成");
			CustomCore.RegisterCustomPlant<Shooter, WinterMelonPeaShooter>(2023, asset, asset2, new List<(int, int)>
			{
				(0, 1116),
				(1116, 0)
			}, 2.5f, 0f, 80, 300, 15f, 200);
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(42, 0, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("WinterMelonPeaShooter: 植物已注册，PlantID: 2023");
			}
			log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		}
		catch (Exception ex)
		{
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(31, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("WinterMelonPeaShooter: 植物注册失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler);
			ManualLogSource log3 = Log;
			bool isEnabled3 = true;
			bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(29, 1, ref isEnabled3);
			if (isEnabled3)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("WinterMelonPeaShooter: 异常堆栈: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.StackTrace);
			}
			log3.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}

	private void AddPlantAlmanacStrings()
	{
		try
		{
			CustomCore.AddPlantAlmanacStrings(2023, "冰西瓜射手(2023)", GetPlantDescription());
			Log.LogInfo("WinterMelonPeaShooter: 植物图鉴信息已添加");
		}
		catch (Exception ex)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(35, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("WinterMelonPeaShooter: 添加植物图鉴信息失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}

	private string GetPlantDescription()
	{
		return "冰西瓜射手发射冰瓜子弹来攻击僵尸，是你的第***道防线\n\n<color=#3D1400>作者：</color><color=red>梧萱梦汐X、灵镰-灭</color>\n<color=#3D1400>伤害：</color><color=red>80/2.5秒</color>\n<color=#3D1400>特点：</color><color=red>发射冰瓜子弹，血量300，可以持续攻击</color>\n<color=#3D1400>融合配方：</color><color=red>豌豆射手+冰西瓜投手</color>\n<color=#3D1400>\n</color><color=#3D1400>在寒冷的冬天，我依然保持着火热的战斗热情。我的冰瓜子弹不仅能造成伤害，还能让敌人感受到刺骨的寒意。我会持续不断地向敌人开火，直到战斗结束！</color>";
	}
}
