using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using Il2CppInterop.Runtime.Injection;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace LifeFlower.BepInEx;

public static class Core
{
	public const int LifeFlowerId = 5114;

	public const int LifeFlowerFruitId = 5115;

	public static AssetBundle AssetBundle;

	public static GameObject LifeFlowerPrefab;

	public static GameObject LifeFlowerPreview;

	public static GameObject LifeFlowerFruitPrefab;

	public static GameObject LifeFlowerFruitPreview;

	public static BasePlugin Instance { get; private set; }

	public static void Register(BasePlugin host)
	{
		ManualLogSource log = host.Log;
		Instance = host;
		ClassInjector.RegisterTypeInIl2Cpp<LifeFlowerComponent>();
		ClassInjector.RegisterTypeInIl2Cpp<LifeFlowerFruitComponent>();
		try
		{
			AssetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "lifeflower" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		}
		catch (Exception ex)
		{
			log.LogError("[生命花] 加载 AssetBundle 失败: " + ex.Message);
			return;
		}
		if (AssetBundle == null)
		{
			log.LogError("[生命花] AssetBundle 为 null，终止加载");
			return;
		}
		try
		{
			LifeFlowerPrefab = AssetBundle.GetAsset<GameObject>("LifeflowerPrefab");
			LifeFlowerPreview = AssetBundle.GetAsset<GameObject>("LifeflowerPreview");
			LifeFlowerFruitPrefab = AssetBundle.GetAsset<GameObject>("LifeflowerFruitPrefab");
			LifeFlowerFruitPreview = AssetBundle.GetAsset<GameObject>("LifeflowerFruitPreview");
		}
		catch (Exception ex2)
		{
			log.LogError("[生命花] 从 AssetBundle 读取预制体失败: " + ex2.Message);
			return;
		}
		if (LifeFlowerPrefab == null || LifeFlowerPreview == null || LifeFlowerFruitPrefab == null || LifeFlowerFruitPreview == null)
		{
			log.LogError("[生命花] 一个或多个预制体加载失败");
		}
		else
		{
			RegisterPlants(log);
		}
	}

	private static void RegisterPlants(ManualLogSource log)
	{
		try
		{
			CustomCore.RegisterCustomPlant<GoldSunflower, LifeFlowerComponent>(5114, LifeFlowerPrefab, LifeFlowerPreview, new List<(int, int)>(), 0f, 0f, 0, 300, 30f, 275);
			CustomCore.AddPlantAlmanacStrings(5114, $"生命花({5114})", "生命花\n\n<color=#3D1400>作者：</color><color=red>梧萱梦汐X、橙源是咸鱼</color>\n<color=#3D1400>价格：</color><color=red>275</color>\n<color=#3D1400>韧性：</color><color=red>300</color>\n<color=#3D1400>冷却：</color><color=red>30秒</color>\n<color=#3D1400>特点：</color>\n<color=red>①每30秒在自身位置掉落一张生命果植物卡片。</color>\n");
			CustomCore.RegisterCustomCardToColorfulCards((PlantType)5114);
			CustomCore.RegisterCustomPlant<GoldSunflower, LifeFlowerFruitComponent>(5115, LifeFlowerFruitPrefab, LifeFlowerFruitPreview, new List<(int, int)>(), 0f, 0f, 0, 300, 10f, 50);
			CustomCore.AddPlantAlmanacStrings(5115, $"生命果({5115})", "生命果\n\n<color=#3D1400>价格：</color><color=red>50</color>\n<color=#3D1400>韧性：</color><color=red>300</color>\n<color=#3D1400>冷却：</color><color=red>10秒</color>\n<color=#3D1400>特点：</color>\n<color=red>①可以种在其它植物上。</color>\n<color=red>②种下2秒后自身消失，使所在格子的植物提高50%韧性的生命上限，单株最多额外增加2000点上限。</color>\n");
			bool isEnabled = true;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(19, 2, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[生命花] 已注册，生命花=");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(5114);
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("，生命果=");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(5115);
			}
			log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		}
		catch (Exception ex)
		{
			log.LogError("[生命花] 注册植物失败: " + ex.Message);
		}
	}
}
