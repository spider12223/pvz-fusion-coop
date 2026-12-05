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
using Il2CppInterop.Runtime.Injection;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace OverloadCherryShooter_BepInEx;

[BepInPlugin("com.overloadcherryshooter.bepinex", "过载樱桃射手 OverloadCherryShooter (BepInEx)", "1.0.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		Log.LogInfo("OverloadCherryShooter_BepInEx: 开始加载插件...");
		try
		{
			HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
			ClassInjector.RegisterTypeInIl2Cpp<OverloadCherryShooter>();
			ClassInjector.RegisterTypeInIl2Cpp<OverloadCherryBullet>();
			LoadAndRegisterPlant();
			Log.LogInfo("OverloadCherryShooter_BepInEx: 插件加载完成");
		}
		catch (Exception ex)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(38, 2, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("OverloadCherryShooter_BepInEx: 加载失败: ");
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
		try
		{
			List<string> list = new List<string>
			{
				Application.streamingAssetsPath + "/Mods/overloadcherryshooter",
				Application.streamingAssetsPath + "/Mods/overloadcherryshooter.unity3d",
				Application.streamingAssetsPath + "/Mods/overloadcherryshooter.bundle",
				Application.dataPath + "/StreamingAssets/Mods/overloadcherryshooter",
				Application.dataPath + "/StreamingAssets/Mods/overloadcherryshooter.unity3d",
				Application.dataPath + "/StreamingAssets/Mods/overloadcherryshooter.bundle"
			};
			try
			{
				string directoryName = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
				if (!string.IsNullOrEmpty(directoryName))
				{
					list.Add(Path.Combine(directoryName, "overloadcherryshooter"));
					list.Add(Path.Combine(directoryName, "overloadcherryshooter.unity3d"));
					list.Add(Path.Combine(directoryName, "overloadcherryshooter.bundle"));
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
						bool isEnabled = true;
						BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(43, 1, ref isEnabled);
						if (isEnabled)
						{
							bepInExInfoLogInterpolatedStringHandler.AppendLiteral("OverloadCherryShooter_BepInEx: 尝试从文件加载资源包: ");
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
					bool isEnabled2 = true;
					BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler2 = new BepInExInfoLogInterpolatedStringHandler(41, 2, ref isEnabled2);
					if (isEnabled2)
					{
						bepInExInfoLogInterpolatedStringHandler2.AppendLiteral("OverloadCherryShooter_BepInEx: 资源包加载失败 ");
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
			bool isEnabled3 = true;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler3 = new BepInExInfoLogInterpolatedStringHandler(41, 1, ref isEnabled3);
			if (isEnabled3)
			{
				bepInExInfoLogInterpolatedStringHandler3.AppendLiteral("OverloadCherryShooter_BepInEx: 文件加载过程异常: ");
				bepInExInfoLogInterpolatedStringHandler3.AppendFormatted(ex2.Message);
			}
			log3.LogInfo(bepInExInfoLogInterpolatedStringHandler3);
		}
		if (assetBundle == null)
		{
			Log.LogInfo("OverloadCherryShooter_BepInEx: 尝试从嵌入资源加载资源包 overloadcherryshooter");
			try
			{
				assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "overloadcherryshooter" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
			}
			catch (Exception ex3)
			{
				ManualLogSource log4 = Log;
				bool isEnabled4 = true;
				BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler4 = new BepInExInfoLogInterpolatedStringHandler(41, 1, ref isEnabled4);
				if (isEnabled4)
				{
					bepInExInfoLogInterpolatedStringHandler4.AppendLiteral("OverloadCherryShooter_BepInEx: 嵌入资源加载异常: ");
					bepInExInfoLogInterpolatedStringHandler4.AppendFormatted(ex3.Message);
				}
				log4.LogInfo(bepInExInfoLogInterpolatedStringHandler4);
			}
		}
		if (assetBundle == null)
		{
			Log.LogError("OverloadCherryShooter_BepInEx: 无法加载资源包 overloadcherryshooter。请确认：\n1) 文件放置于 游戏目录/PlantsVsZombiesRH_Data/StreamingAssets/Mods/ 下；\n2) 文件名为 overloadcherryshooter（无扩展名）或 .unity3d/.bundle；\n3) 若使用内嵌，请将文件作为 EmbeddedResource；");
			return;
		}
		GameObject gameObject = null;
		GameObject gameObject2 = null;
		try
		{
			foreach (string allAssetName in assetBundle.GetAllAssetNames())
			{
				ManualLogSource log5 = Log;
				bool isEnabled5 = true;
				BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler5 = new BepInExInfoLogInterpolatedStringHandler(38, 1, ref isEnabled5);
				if (isEnabled5)
				{
					bepInExInfoLogInterpolatedStringHandler5.AppendLiteral("OverloadCherryShooter_BepInEx: 资源包包含: ");
					bepInExInfoLogInterpolatedStringHandler5.AppendFormatted(allAssetName);
				}
				log5.LogInfo(bepInExInfoLogInterpolatedStringHandler5);
			}
			string[] array = new string[3] { "OverloadCherryShooterPrefab", "overloadcherryshooterprefab", "assets/overloadcherryshooter/overloadcherryshooterprefab.prefab" };
			string[] array2 = new string[3] { "OverloadCherryShooterPreview", "overloadcherryshooterpreview", "assets/overloadcherryshooter/overloadcherryshooterpreview.prefab" };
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
			bool isEnabled6 = true;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler6 = new BepInExInfoLogInterpolatedStringHandler(43, 1, ref isEnabled6);
			if (isEnabled6)
			{
				bepInExInfoLogInterpolatedStringHandler6.AppendLiteral("OverloadCherryShooter_BepInEx: 列举/加载资源时异常: ");
				bepInExInfoLogInterpolatedStringHandler6.AppendFormatted(ex4.Message);
			}
			log6.LogInfo(bepInExInfoLogInterpolatedStringHandler6);
		}
		if (gameObject == null || gameObject2 == null)
		{
			Log.LogError("OverloadCherryShooter_BepInEx: 预制体或预览加载失败（OverloadCherryShooterPrefab / OverloadCherryShooterPreview）");
			return;
		}
		List<(int, int)> fusions = new List<(int, int)>
		{
			(1001, 16),
			(16, 1001)
		};
		CustomCore.RegisterCustomPlant<Shooter, OverloadCherryShooter>(OverloadCherryShooter.PlantID, gameObject, gameObject2, fusions, 0.1f, 0f, 60, 300, 20f, 800);
		CustomCore.AddFusion(1001, OverloadCherryShooter.PlantID, 10);
		CustomCore.AddFusion(1001, 10, OverloadCherryShooter.PlantID);
		CustomCore.AddPlantAlmanacStrings(OverloadCherryShooter.PlantID, $"过载樱桃射手({OverloadCherryShooter.PlantID})", "<color=#3D1400>作者：梧萱梦汐X（复刻）</color>\n\n<color=#0000FF>只能存活30s，子弹命中僵尸时释放1800伤害的樱桃爆炸，对3*3范围的僵尸造成伤害并使其红温</color>\n<color=#0000FF>碾压/死亡时自爆，对3*3范围的僵尸造成200伤害，使其红温</color>\n<color=#0000FF>融合寒冰菇可变回樱桃豌豆射手</color>\n\n<color=#905000>韧性：</color><color=#FF0000>300</color>\n<color=#905000>伤害：</color><color=#FF0000>60/0.1s（子弹）+ 1800（爆炸伤害）</color>\n<color=#905000>融合配方：</color><color=#FF0000>樱桃豌豆射手+火爆辣椒</color>\n");
	}
}
