using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using BepInEx;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace ExplodoNut_BepInEx;

[BepInPlugin("com.explodonut.bepinex", "超级樱桃坚果 ExplodoNut (BepInEx)", "1.0.0")]
public class Core : BasePlugin
{
	public static Core Instance { get; private set; }

	public override void Load()
	{
		Instance = this;
		Log.LogInfo("ExplodoNut_BepInEx: 开始加载插件...");
		try
		{
			HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
			LoadAndRegisterPlant();
			Log.LogInfo("ExplodoNut_BepInEx: 插件加载完成");
		}
		catch (Exception ex)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(27, 2, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("ExplodoNut_BepInEx: 加载失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("\n");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.StackTrace);
			}
			log.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}

	private void LoadAndRegisterPlant()
	{
		AssetBundle assetBundle = null;
		bool isEnabled = true;
		try
		{
			List<string> list = new List<string>
			{
				Application.streamingAssetsPath + "/Mods/explodonut",
				Application.streamingAssetsPath + "/Mods/explodonut.unity3d",
				Application.streamingAssetsPath + "/Mods/explodonut.bundle",
				Application.dataPath + "/StreamingAssets/Mods/explodonut",
				Application.dataPath + "/StreamingAssets/Mods/explodonut.unity3d",
				Application.dataPath + "/StreamingAssets/Mods/explodonut.bundle"
			};
			try
			{
				string directoryName = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
				if (!string.IsNullOrEmpty(directoryName))
				{
					list.Add(Path.Combine(directoryName, "explodonut"));
					list.Add(Path.Combine(directoryName, "explodonut.unity3d"));
					list.Add(Path.Combine(directoryName, "explodonut.bundle"));
				}
			}
			catch
			{
			}
			foreach (string item in list.Distinct())
			{
				try
				{
					if (File.Exists(item))
					{
						ManualLogSource log = Log;
						BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(32, 1, ref isEnabled);
						if (isEnabled)
						{
							bepInExInfoLogInterpolatedStringHandler.AppendLiteral("ExplodoNut_BepInEx: 尝试从文件加载资源包: ");
							bepInExInfoLogInterpolatedStringHandler.AppendFormatted(item);
						}
						log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
						assetBundle = AssetBundle.LoadFromFile(item);
						if (assetBundle != null)
						{
							break;
						}
					}
				}
				catch (Exception ex)
				{
					ManualLogSource log2 = Log;
					BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler2 = new BepInExInfoLogInterpolatedStringHandler(30, 2, ref isEnabled);
					if (isEnabled)
					{
						bepInExInfoLogInterpolatedStringHandler2.AppendLiteral("ExplodoNut_BepInEx: 资源包加载失败 ");
						bepInExInfoLogInterpolatedStringHandler2.AppendFormatted(item);
						bepInExInfoLogInterpolatedStringHandler2.AppendLiteral(": ");
						bepInExInfoLogInterpolatedStringHandler2.AppendFormatted(ex.Message);
					}
					log2.LogInfo(bepInExInfoLogInterpolatedStringHandler2);
				}
			}
		}
		catch (Exception ex2)
		{
			ManualLogSource log3 = Log;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler3 = new BepInExInfoLogInterpolatedStringHandler(30, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler3.AppendLiteral("ExplodoNut_BepInEx: 文件加载过程异常: ");
				bepInExInfoLogInterpolatedStringHandler3.AppendFormatted(ex2.Message);
			}
			log3.LogInfo(bepInExInfoLogInterpolatedStringHandler3);
		}
		if (assetBundle == null)
		{
			Log.LogInfo("ExplodoNut_BepInEx: 尝试从嵌入资源加载资源包 explodonut");
			try
			{
				assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "explodonut" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
			}
			catch (Exception ex3)
			{
				ManualLogSource log4 = Log;
				BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler4 = new BepInExInfoLogInterpolatedStringHandler(30, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExInfoLogInterpolatedStringHandler4.AppendLiteral("ExplodoNut_BepInEx: 嵌入资源加载异常: ");
					bepInExInfoLogInterpolatedStringHandler4.AppendFormatted(ex3.Message);
				}
				log4.LogInfo(bepInExInfoLogInterpolatedStringHandler4);
			}
		}
		if (assetBundle == null)
		{
			Log.LogError("ExplodoNut_BepInEx: 无法加载资源包 explodonut。请确认：\n1) 文件放置于 游戏目录/PlantsVsZombiesRH_Data/StreamingAssets/Mods/ 下；\n2) 文件名为 explodonut（无扩展名）或 .unity3d/.bundle；\n3) 若使用内嵌，请将文件作为 EmbeddedResource；");
			return;
		}
		GameObject gameObject = null;
		GameObject gameObject2 = null;
		try
		{
			foreach (string allAssetName in assetBundle.GetAllAssetNames())
			{
				ManualLogSource log5 = Log;
				BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler5 = new BepInExInfoLogInterpolatedStringHandler(27, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExInfoLogInterpolatedStringHandler5.AppendLiteral("ExplodoNut_BepInEx: 资源包包含: ");
					bepInExInfoLogInterpolatedStringHandler5.AppendFormatted(allAssetName);
				}
				log5.LogInfo(bepInExInfoLogInterpolatedStringHandler5);
			}
			string[] array = new string[3] { "SuperSunNutPrefab", "supersunnutprefab", "assets/explodonut/supersunnutprefab.prefab" };
			string[] array2 = new string[3] { "SuperSunNutPreview", "supersunnutpreview", "assets/explodonut/supersunnutpreview.prefab" };
			string[] array3 = array;
			foreach (string name in array3)
			{
				try
				{
					gameObject = assetBundle.GetAsset<GameObject>(name);
					if (gameObject != null)
					{
						break;
					}
				}
				catch
				{
				}
			}
			array3 = array2;
			foreach (string name2 in array3)
			{
				try
				{
					gameObject2 = assetBundle.GetAsset<GameObject>(name2);
					if (gameObject2 != null)
					{
						break;
					}
				}
				catch
				{
				}
			}
		}
		catch (Exception ex4)
		{
			ManualLogSource log6 = Log;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler6 = new BepInExInfoLogInterpolatedStringHandler(32, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler6.AppendLiteral("ExplodoNut_BepInEx: 列举/加载资源时异常: ");
				bepInExInfoLogInterpolatedStringHandler6.AppendFormatted(ex4.Message);
			}
			log6.LogInfo(bepInExInfoLogInterpolatedStringHandler6);
		}
		if (gameObject == null || gameObject2 == null)
		{
			Log.LogError("ExplodoNut_BepInEx: 预制体或预览加载失败（SuperSunNutPrefab / SuperSunNutPreview）");
			return;
		}
		List<(int, int)> fusions = new List<(int, int)>
		{
			(3, 1005),
			(1005, 3)
		};
		CustomCore.RegisterCustomPlant<WallNut>(808, gameObject, gameObject2, fusions, 0f, 0f, 120, 4000, 50f, 400);
		try
		{
			CustomCore.AddFusion(1005, 808, 0);
			CustomCore.AddFusion(1005, 0, 808);
			CustomCore.TypeMgrExtra.IsNut.Add((PlantType)808);
		}
		catch (Exception ex5)
		{
			ManualLogSource log7 = Log;
			BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(33, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("ExplodoNut_BepInEx: 添加融合支持时出现异常: ");
				bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex5.Message);
			}
			log7.LogWarning(bepInExWarningLogInterpolatedStringHandler);
		}
		CustomCore.AddPlantAlmanacStrings(808, "超级樱桃坚果(808)", "受到伤害时产生爆炸\n\n作者：梧萱梦汐X（重制）\n\n<color=#3D1400>伤害：</color><color=red>受到伤害时，释放一次1000伤害的爆炸</color>\n\n<color=#3D1400>特点：</color>\n<color=red>免疫樱桃爆炸，减伤50%，受到伤害时释放一次1000伤害的爆炸</color>\n\n<color=#3D1400>融合配方：</color><color=red>坚果+超级樱桃射手</color>\n\n<color=#3D1400> 樱桃坚果的孪生兄弟，咦？他们之间怎么混进去了一个豌豆射手？</color>\n");
	}
}
