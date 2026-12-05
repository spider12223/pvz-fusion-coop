using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using BepInEx;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace WildSuperCaltrop.BepInEx;

[BepInPlugin("inf75.wildsupercaltrop", "WildSuperCaltrop", "1.0")]
public class Core : BasePlugin
{
	public const int PlantID = 5109;

	internal static ManualLogSource Logger;

	internal static AssetBundle CachedBundle;

	public override void Load()
	{
		Logger = Log;
		Logger.LogInfo("[WildSuperCaltrop] 插件加载中……");
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<WildSuperCaltropComponent>();
		ClassInjector.RegisterTypeInIl2Cpp<WildSuperCaltropCornSquashButter>();
		AssetBundle assetBundle = null;
		try
		{
			assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "wildsupercaltrop" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		}
		catch (Exception ex)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(38, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[WildSuperCaltrop] 加载 AssetBundle 失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log.LogError(bepInExErrorLogInterpolatedStringHandler);
			return;
		}
		if (assetBundle == null)
		{
			Log.LogError("[WildSuperCaltrop] AssetBundle 为空，终止加载。");
			return;
		}
		CachedBundle = assetBundle;
		GameObject asset = assetBundle.GetAsset<GameObject>("WildSuperCaltropPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("WildSuperCaltropPreview");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[WildSuperCaltrop] 预制体或预览图加载失败，请检查资源名称。");
			return;
		}
		try
		{
			CustomCore.RegisterCustomPlant<SuperCaltrop, WildSuperCaltropComponent>(5109, asset, asset2, new List<(int, int)>(), 1.5f, 0f, 100, 1000, 25f, 400);
		}
		catch (Exception ex2)
		{
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler2 = new BepInExErrorLogInterpolatedStringHandler(28, 2, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler2.AppendLiteral("[WildSuperCaltrop] 注册植物失败: ");
				bepInExErrorLogInterpolatedStringHandler2.AppendFormatted(ex2.Message);
				bepInExErrorLogInterpolatedStringHandler2.AppendLiteral("\n");
				bepInExErrorLogInterpolatedStringHandler2.AppendFormatted(ex2.StackTrace);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler2);
			throw;
		}
		try
		{
			CustomCore.RegisterCustomMixBombFusion((PlantType)1063, (PlantType)970, (PlantType)1063, (PlantType)5109, "融合配方无效：请按 窝瓜地刺-窝油帝刺-窝瓜地刺 顺序融合");
		}
		catch (Exception ex3)
		{
			ManualLogSource log3 = Log;
			bool isEnabled3 = true;
			BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(37, 1, ref isEnabled3);
			if (isEnabled3)
			{
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[WildSuperCaltrop] 注册三合一融合配方失败（可忽略）: ");
				bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex3.Message);
			}
			log3.LogWarning(bepInExWarningLogInterpolatedStringHandler);
		}
		try
		{
			CustomCore.TypeMgrExtra.DoubleBoxPlants.Add((PlantType)5109);
		}
		catch (Exception ex4)
		{
			ManualLogSource log4 = Log;
			bool isEnabled4 = true;
			BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler2 = new BepInExWarningLogInterpolatedStringHandler(36, 1, ref isEnabled4);
			if (isEnabled4)
			{
				bepInExWarningLogInterpolatedStringHandler2.AppendLiteral("[WildSuperCaltrop] 注册巨型植物标记失败（可忽略）: ");
				bepInExWarningLogInterpolatedStringHandler2.AppendFormatted(ex4.Message);
			}
			log4.LogWarning(bepInExWarningLogInterpolatedStringHandler2);
		}
		try
		{
			if (CustomCore.TypeMgrExtra.IsCaltrop != null && !CustomCore.TypeMgrExtra.IsCaltrop.Contains((PlantType)5109))
			{
				CustomCore.TypeMgrExtra.IsCaltrop.Add((PlantType)5109);
			}
		}
		catch (Exception ex5)
		{
			ManualLogSource log5 = Log;
			bool isEnabled5 = true;
			BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler3 = new BepInExWarningLogInterpolatedStringHandler(36, 1, ref isEnabled5);
			if (isEnabled5)
			{
				bepInExWarningLogInterpolatedStringHandler3.AppendLiteral("[WildSuperCaltrop] 注册地刺类型标记失败（可忽略）: ");
				bepInExWarningLogInterpolatedStringHandler3.AppendFormatted(ex5.Message);
			}
			log5.LogWarning(bepInExWarningLogInterpolatedStringHandler3);
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("作者：梧萱梦汐X、一只读报帝果、吉吉国文雅道理");
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("<color=#3D1400>融合配方：</color><color=red>窝瓜地刺∞窝油帝刺∞窝瓜地刺（融合洋芋三合一）</color>");
		stringBuilder.AppendLine("<color=#3D1400>韧性：</color><color=red>1000</color>");
		stringBuilder.AppendLine("<color=#3D1400>伤害：</color><color=red>100 / 1.5s</color>");
		stringBuilder.AppendLine("<color=#3D1400>特点：</color>");
		stringBuilder.AppendLine("<color=red>① 巨型低矮植物，占地两格，免疫碾压（改为受到10点伤害）。</color>");
		stringBuilder.AppendLine("<color=red>② 攻击造成击退，并施加扎胎效果。</color>");
		stringBuilder.AppendLine("<color=red>③ 攻击召唤玉米小窝。</color>");
		stringBuilder.AppendLine("<color=red>④ 累计攻击 3 人次后，对上方所有僵尸施加 2 秒黄油定身。</color>");
		stringBuilder.AppendLine("<color=red>⑤ 享有窝油帝刺的所有词条效果。</color>");
		CustomCore.AddPlantAlmanacStrings(5109, "窝油皇棘", stringBuilder.ToString());
	}
}
