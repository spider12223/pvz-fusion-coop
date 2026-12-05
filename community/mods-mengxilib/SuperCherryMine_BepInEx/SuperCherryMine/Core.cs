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
using MengxiLib.MelonLoader;
using UnityEngine;

namespace SuperCherryMine;

[BepInPlugin("custom.supercherrymine", "SuperCherryMine", "1.0")]
public class Core : BasePlugin
{
	public static ManualLogSource? Logger;

	public const int PlantID = 278;

	public override void Load()
	{
		Logger = Log;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		AssetBundle assetBundle = null;
		bool isEnabled = true;
		try
		{
			Assembly executingAssembly = System.Reflection.Assembly.GetExecutingAssembly();
			string[] array = new string[3] { "supercherrymine", "SuperCherryMine_BepInEx.supercherrymine", "SuperCherryMine.supercherrymine" };
			string[] manifestResourceNames = executingAssembly.GetManifestResourceNames();
			ManualLogSource log = Log;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(18, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[超级樱桃炸弹] 嵌入的资源列表: ");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(string.Join(", ", manifestResourceNames));
			}
			log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			string[] array2 = array;
			foreach (string text in array2)
			{
				string text2 = null;
				string[] array3 = manifestResourceNames;
				foreach (string text3 in array3)
				{
					if (text3.Equals(text, StringComparison.OrdinalIgnoreCase) || text3.EndsWith("." + text, StringComparison.OrdinalIgnoreCase))
					{
						text2 = text3;
						break;
					}
				}
				if (text2 == null)
				{
					continue;
				}
				try
				{
					assetBundle = CustomCore.GetAssetBundle(executingAssembly, AndroidAbName.Resolve(text2));
					if (assetBundle != null)
					{
						ManualLogSource log2 = Log;
						bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(19, 1, ref isEnabled);
						if (isEnabled)
						{
							bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[超级樱桃炸弹] 成功使用资源名称: ");
							bepInExInfoLogInterpolatedStringHandler.AppendFormatted(text2);
						}
						log2.LogInfo(bepInExInfoLogInterpolatedStringHandler);
						break;
					}
				}
				catch (Exception ex)
				{
					ManualLogSource log3 = Log;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(21, 2, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[超级樱桃炸弹] 尝试资源名称 ");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(text);
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral(" 失败: ");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					log3.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
		}
		catch (Exception ex2)
		{
			ManualLogSource log4 = Log;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(26, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[超级樱桃炸弹] 加载AssetBundle失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex2.Message);
			}
			log4.LogError(bepInExErrorLogInterpolatedStringHandler);
			return;
		}
		if (assetBundle == null)
		{
			Log.LogError("[超级樱桃炸弹] AssetBundle加载失败");
			return;
		}
		try
		{
			GameObject asset = assetBundle.GetAsset<GameObject>("SuperCherryMinePrefab");
			GameObject asset2 = assetBundle.GetAsset<GameObject>("SuperCherryMinePreview");
			if (asset == null || asset2 == null)
			{
				Log.LogError("[超级樱桃炸弹] 预制体或预览加载失败");
				return;
			}
			CustomCore.RegisterCustomPlant<CherryMine>(278, asset, asset2, new List<(int, int)>
			{
				(2, 1162),
				(1162, 2)
			}, 0f, 0f, 0, 1800, 7.5f, 400);
			Log.LogInfo("[超级樱桃炸弹] 植物注册成功");
		}
		catch (Exception ex3)
		{
			ManualLogSource log5 = Log;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(17, 2, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[超级樱桃炸弹] 注册植物失败：");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex3.Message);
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("\n");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex3.StackTrace);
			}
			log5.LogError(bepInExErrorLogInterpolatedStringHandler);
			return;
		}
		CustomCore.AddPlantAlmanacStrings(278, $"超级樱桃炸弹({278})", "超级樱桃炸弹\n\n<color=#3D1400>作者：</color><color=red>梧萱梦汐X、挥刀不是刀</color>\n<color=#3D1400>配方：</color><color=red>樱桃土豆雷+樱桃炸弹</color>\n<color=#3D1400>伤害：</color><color=red>1800（半径1.5）</color>\n<color=#3D1400>特点：</color><color=red>爆炸后在3×3范围内产生樱桃炸弹效果（九个）</color>\n\n<color=#808080>当土豆雷遇上樱桃炸弹，会碰撞出怎样的火花？答案是：九倍的火花！</color>\n");
		Log.LogInfo("[超级樱桃炸弹] 插件加载完成!");
	}
}
