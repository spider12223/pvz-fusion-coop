using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using Il2CppInterop.Runtime.Injection;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace HatsuneAndShiori.BepInEx;

[BepInPlugin("HatsuneAndShiori.BepInEx", "HatsuneAndShiori.BepInEx", "1.0.0")]
public class Core : BasePlugin
{
	public static int PlantID = 2010;

	public static bool skinFlag = false;

	public static GameObject newPrefab;

	public static GameObject oldPrefab;

	public static GameObject newPreview;

	public static GameObject oldPreview;

	public static object newPlantData;

	public static object oldPlantData;

	public override void Load()
	{
		Log.LogInfo("HatsuneAndShiori.BepInEx: 开始加载插件...");
		try
		{
			ClassInjector.RegisterTypeInIl2Cpp<HatsuneAndShiori>();
			Log.LogInfo("HatsuneAndShiori.BepInEx: Il2Cpp类型已注册");
			AssetBundle assetBundle = LoadAssetBundle();
			if (assetBundle == null)
			{
				Log.LogError("HatsuneAndShiori.BepInEx: AssetBundle加载失败");
				return;
			}
			CustomCore.RegisterCustomPlant<MelonCannon, HatsuneAndShiori>(PlantID, assetBundle.GetAsset<GameObject>("Prefab"), assetBundle.GetAsset<GameObject>("Preview"), new List<(int, int)>(2)
			{
				(1104, 909),
				(909, 1104)
			}, 10f, 0f, 300, 300, 20f, 2000);
			Log.LogInfo("HatsuneAndShiori.BepInEx: 自定义植物已注册");
			HatsuneAndShiori.MeteoriteList.Add(assetBundle.GetAsset<GameObject>("BigStar"));
			HatsuneAndShiori.MeteoriteList.Add(assetBundle.GetAsset<GameObject>("BigSuperStar"));
			HatsuneAndShiori.MeteoriteList.Add(assetBundle.GetAsset<GameObject>("BigUltimateStar"));
			Log.LogInfo("HatsuneAndShiori.BepInEx: 流星预制体已添加");
			CustomCore.AddPlantAlmanacStrings(PlantID, "初音双子星(" + PlantID + ")", "发射的流星蕴含三位不同时期大帝的力量。\n\n<color=#3D1400>作者：梧萱梦汐X（复刻）</color>\n<color=#3D1400>伤害：</color><color=red>流星:1800+20×180，超级流星:1800+40×180，究极流星:1800+100×180</color>\n<color=#3D1400>特点：</color><color=red>装填完成后，手动点击，同时发射流星、超级流星和究极流星</color>\n<color=#3D1400>融合配方：</color><color=red>超级杨桃(1104)+究极杨桃大帝(909)</color>\n\n<color=#3D1400>来自异世界的旅者。</color>\n");
			Log.LogInfo("HatsuneAndShiori.BepInEx: 植物图鉴字符串已添加");
			Log.LogInfo("HatsuneAndShiori.BepInEx: 插件加载完成");
		}
		catch (Exception ex)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(34, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("HatsuneAndShiori.BepInEx: 插件加载失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}

	private AssetBundle LoadAssetBundle()
	{
		try
		{
			return CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "hatsuneandshiori" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		}
		catch (Exception ex)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(43, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("HatsuneAndShiori.BepInEx: AssetBundle加载异常: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log.LogError(bepInExErrorLogInterpolatedStringHandler);
			return null;
		}
	}
}
