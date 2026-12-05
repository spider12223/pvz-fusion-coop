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

namespace MikamiTeru.BepInEx;

[BepInPlugin("mikamiteru.bepinex", "MikamiTeru", "1.0.0")]
public class Core : BasePlugin
{
	public const int PLANT_ID = 5101;

	internal static ManualLogSource Logger;

	public static AssetBundle MikamiAssetBundle;

	public static GameObject MikamiTeruPrefab;

	public static GameObject MikamiTeruPreview;

	public static GameObject DeathnoteTargetFirePrefab;

	public override void Load()
	{
		Logger = Log;
		Log.LogInfo("[MikamiTeru] 插件加载中...");
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<MikamiTeruComponent>();
		try
		{
			MikamiAssetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "mikamiteru" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		}
		catch (Exception ex)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(32, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[MikamiTeru] 加载 AssetBundle 失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log.LogError(bepInExErrorLogInterpolatedStringHandler);
			Log.LogError(ex.StackTrace);
			return;
		}
		if (MikamiAssetBundle == null)
		{
			Log.LogError("[MikamiTeru] AssetBundle 为 null，终止加载");
			return;
		}
		try
		{
			MikamiTeruPrefab = MikamiAssetBundle.GetAsset<GameObject>("MikamiTeruPrefab");
			MikamiTeruPreview = MikamiAssetBundle.GetAsset<GameObject>("MikamiTeruPreview");
			DeathnoteTargetFirePrefab = MikamiAssetBundle.GetAsset<GameObject>("Deathnote_target_fire");
		}
		catch (Exception ex2)
		{
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler2 = new BepInExErrorLogInterpolatedStringHandler(36, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler2.AppendLiteral("[MikamiTeru] 从 AssetBundle 读取预制体失败: ");
				bepInExErrorLogInterpolatedStringHandler2.AppendFormatted(ex2.Message);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler2);
			Log.LogError(ex2.StackTrace);
			return;
		}
		if (MikamiTeruPrefab == null || MikamiTeruPreview == null)
		{
			Log.LogError("[MikamiTeru] 预制体 MikamiTeruPrefab / MikamiTeruPreview 加载失败");
			return;
		}
		try
		{
			MikamiTeruPrefab.transform.localScale = new Vector3(0.2475f, 0.2475f, 1f);
			MikamiTeruPreview.transform.localScale = new Vector3(0.165f, 0.165f, 1f);
		}
		catch (Exception ex3)
		{
			ManualLogSource log3 = Log;
			bool isEnabled3 = true;
			BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(24, 1, ref isEnabled3);
			if (isEnabled3)
			{
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[MikamiTeru] 设置预制体缩放失败: ");
				bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex3.Message);
			}
			log3.LogWarning(bepInExWarningLogInterpolatedStringHandler);
		}
		try
		{
			CustomCore.RegisterCustomPlant<GoldSunflower, MikamiTeruComponent>(5101, MikamiTeruPrefab, MikamiTeruPreview, new List<(int, int)>(), 0f, 0f, 0, 300, 25f, 0);
			CustomCore.AddPlantAlmanacStrings(5101, "魅上照", "作者：梧萱梦汐X\n<color=#3D1400>韧性：</color><color=red>300</color>\n\n<color=#3D1400>特点：</color>\n① 左键点击魅上照进入选取状态，出现死亡笔记\n② 在场上点击目标格子，秒杀该格子上的僵尸\n③ 释放后全场所有植物损失当前生命值的一半\n");
			CustomCore.RegisterCustomCardToColorfulCards((PlantType)5101);
		}
		catch (Exception ex4)
		{
			ManualLogSource log4 = Log;
			bool isEnabled4 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler3 = new BepInExErrorLogInterpolatedStringHandler(21, 1, ref isEnabled4);
			if (isEnabled4)
			{
				bepInExErrorLogInterpolatedStringHandler3.AppendLiteral("[MikamiTeru] 注册植物失败: ");
				bepInExErrorLogInterpolatedStringHandler3.AppendFormatted(ex4.Message);
			}
			log4.LogError(bepInExErrorLogInterpolatedStringHandler3);
			Log.LogError(ex4.StackTrace);
		}
		Log.LogInfo("[MikamiTeru] 插件加载完成");
	}
}
