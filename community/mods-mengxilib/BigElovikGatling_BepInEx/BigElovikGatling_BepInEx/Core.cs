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

namespace BigElovikGatling_BepInEx;

[BepInPlugin("com.bigelovikgatling.bepinex", "云杉机枪炮台 BigElovikGatling (BepInEx)", "1.0.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		Log.LogInfo("BigElovikGatling_BepInEx: 开始加载插件...");
		try
		{
			HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
			ClassInjector.RegisterTypeInIl2Cpp<BigElovikGatling>();
			LoadAndRegisterPlant();
			Log.LogInfo("BigElovikGatling_BepInEx: 插件加载完成");
		}
		catch (Exception ex)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(33, 2, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("BigElovikGatling_BepInEx: 加载失败: ");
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
				Application.streamingAssetsPath + "/Mods/bigelovikgatling",
				Application.streamingAssetsPath + "/Mods/bigelovikgatling.unity3d",
				Application.streamingAssetsPath + "/Mods/bigelovikgatling.bundle",
				Application.dataPath + "/StreamingAssets/Mods/bigelovikgatling",
				Application.dataPath + "/StreamingAssets/Mods/bigelovikgatling.unity3d",
				Application.dataPath + "/StreamingAssets/Mods/bigelovikgatling.bundle"
			};
			try
			{
				string directoryName = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
				if (!string.IsNullOrEmpty(directoryName))
				{
					list.Add(Path.Combine(directoryName, "bigelovikgatling"));
					list.Add(Path.Combine(directoryName, "bigelovikgatling.unity3d"));
					list.Add(Path.Combine(directoryName, "bigelovikgatling.bundle"));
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
						BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(38, 1, ref isEnabled);
						if (isEnabled)
						{
							bepInExInfoLogInterpolatedStringHandler.AppendLiteral("BigElovikGatling_BepInEx: 尝试从文件加载资源包: ");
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
					BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler2 = new BepInExInfoLogInterpolatedStringHandler(36, 2, ref isEnabled2);
					if (isEnabled2)
					{
						bepInExInfoLogInterpolatedStringHandler2.AppendLiteral("BigElovikGatling_BepInEx: 资源包加载失败 ");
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
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler3 = new BepInExInfoLogInterpolatedStringHandler(36, 1, ref isEnabled3);
			if (isEnabled3)
			{
				bepInExInfoLogInterpolatedStringHandler3.AppendLiteral("BigElovikGatling_BepInEx: 文件加载过程异常: ");
				bepInExInfoLogInterpolatedStringHandler3.AppendFormatted(ex2.Message);
			}
			log3.LogInfo(bepInExInfoLogInterpolatedStringHandler3);
		}
		if (assetBundle == null)
		{
			Log.LogInfo("BigElovikGatling_BepInEx: 尝试从嵌入资源加载资源包 bigelovikgatling");
			try
			{
				assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "bigelovikgatling" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
			}
			catch (Exception ex3)
			{
				ManualLogSource log4 = Log;
				bool isEnabled4 = true;
				BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler4 = new BepInExInfoLogInterpolatedStringHandler(36, 1, ref isEnabled4);
				if (isEnabled4)
				{
					bepInExInfoLogInterpolatedStringHandler4.AppendLiteral("BigElovikGatling_BepInEx: 嵌入资源加载异常: ");
					bepInExInfoLogInterpolatedStringHandler4.AppendFormatted(ex3.Message);
				}
				log4.LogInfo(bepInExInfoLogInterpolatedStringHandler4);
			}
		}
		if (assetBundle == null)
		{
			Log.LogError("BigElovikGatling_BepInEx: 无法加载资源包 bigelovikgatling。请确认：\n1) 文件放置于 游戏目录/PlantsVsZombiesRH_Data/StreamingAssets/Mods/ 下；\n2) 文件名为 bigelovikgatling（无扩展名）或 .unity3d/.bundle；\n3) 若使用内嵌，请将文件作为 EmbeddedResource；");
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
				BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler5 = new BepInExInfoLogInterpolatedStringHandler(33, 1, ref isEnabled5);
				if (isEnabled5)
				{
					bepInExInfoLogInterpolatedStringHandler5.AppendLiteral("BigElovikGatling_BepInEx: 资源包包含: ");
					bepInExInfoLogInterpolatedStringHandler5.AppendFormatted(allAssetName);
				}
				log5.LogInfo(bepInExInfoLogInterpolatedStringHandler5);
			}
			string[] array = new string[3] { "BigElovikGatlingPrefab", "bigelovikgatlingprefab", "assets/bigelovikgatling/bigelovikgatlingprefab.prefab" };
			string[] array2 = new string[3] { "BigElovikGatlingPreview", "bigelovikgatlingpreview", "assets/bigelovikgatling/bigelovikgatlingpreview.prefab" };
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
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler6 = new BepInExInfoLogInterpolatedStringHandler(38, 1, ref isEnabled6);
			if (isEnabled6)
			{
				bepInExInfoLogInterpolatedStringHandler6.AppendLiteral("BigElovikGatling_BepInEx: 列举/加载资源时异常: ");
				bepInExInfoLogInterpolatedStringHandler6.AppendFormatted(ex4.Message);
			}
			log6.LogInfo(bepInExInfoLogInterpolatedStringHandler6);
		}
		if (gameObject == null || gameObject2 == null)
		{
			Log.LogError("BigElovikGatling_BepInEx: 预制体或预览加载失败（BigElovikGatlingPrefab / BigElovikGatlingPreview）");
			return;
		}
		List<(int, int)> fusions = new List<(int, int)>
		{
			(36, 1161),
			(1161, 36)
		};
		CustomCore.RegisterCustomPlant<BigGatling, BigElovikGatling>(2020, gameObject, gameObject2, fusions, 0.1f, 0f, 20, 1000, 15f, 1000);
		CustomCore.AddPlantAlmanacStrings(2020, "云杉机枪炮台(2020)", "持续发射大量杉木箭矢\n\n<color=#3D1400>作者：梧萱梦汐X（复刻）</color>\n<color=#3D1400>伤害：</color><color=red>20×3/0.1秒</color>\n<color=#3D1400>特点：</color><color=red>子弹可穿透1次(可穿透冰块)，无视手持防具</color>\n<color=#3D1400>融合配方：</color><color=red>机枪豌豆炮台（底座）+云杉弓手</color>\n<color=#3D1400>\n这株融合植物左半身是机枪豌豆炮台的青铜齿轮，右半身缠绕着云彬弓手的藤蔓。它们不会回头，却能穿透无数僵尸的身体，被命中的僵尸会听见云杉林的叹息——那是千年古杉对入侵者的最后警告。毕竟，谁能想到豌豆与冷凌的杉木，竟能融合出如此暴烈的穿透箭雨？</color>");
	}
}
