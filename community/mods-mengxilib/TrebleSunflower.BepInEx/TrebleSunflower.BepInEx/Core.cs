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

namespace TrebleSunflower.BepInEx;

[BepInPlugin("com.treblesunflower.bepinex", "超级三子向日葵 TrebleSunflower (BepInEx)", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantID = 1827;

	public static Core Instance { get; private set; }

	public override void Load()
	{
		Instance = this;
		try
		{
			HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
			ClassInjector.RegisterTypeInIl2Cpp<TrebleSunflowerComponent>();
			LoadAndRegisterPlant();
		}
		catch (Exception ex)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(32, 2, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("TrebleSunflower_BepInEx: 加载失败: ");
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
			foreach (string item in new List<string>
			{
				Application.streamingAssetsPath + "/Mods/treblesunflower",
				Application.streamingAssetsPath + "/Mods/treblesunflower.unity3d",
				Application.streamingAssetsPath + "/Mods/treblesunflower.bundle",
				Application.dataPath + "/StreamingAssets/Mods/treblesunflower",
				Application.dataPath + "/StreamingAssets/Mods/treblesunflower.unity3d",
				Application.dataPath + "/StreamingAssets/Mods/treblesunflower.bundle",
				Path.Combine(Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) ?? "", "treblesunflower"),
				Path.Combine(Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) ?? "", "treblesunflower.unity3d"),
				Path.Combine(Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) ?? "", "treblesunflower.bundle"),
				Path.Combine(Directory.GetCurrentDirectory(), "treblesunflower", "treblesunflower"),
				Path.Combine(Directory.GetCurrentDirectory(), "treblesunflower", "treblesunflower.unity3d"),
				Path.Combine(Directory.GetCurrentDirectory(), "treblesunflower", "treblesunflower.bundle")
			}.Distinct())
			{
				try
				{
					if (File.Exists(item))
					{
						assetBundle = AssetBundle.LoadFromFile(item);
						if (assetBundle != null)
						{
							break;
						}
					}
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
		if (assetBundle == null)
		{
			try
			{
				assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "treblesunflower" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
			}
			catch
			{
			}
		}
		if (assetBundle == null)
		{
			Log.LogError("TrebleSunflower_BepInEx: 无法加载资源包 treblesunflower。请确认：\n1) 文件放置于 游戏目录/PlantsVsZombiesRH_Data/StreamingAssets/Mods/ 下；\n2) 文件名为 treblesunflower(.unity3d/.bundle)；\n3) 若使用内嵌，已在工程中作为 EmbeddedResource 链接");
			return;
		}
		GameObject gameObject = null;
		GameObject gameObject2 = null;
		try
		{
			string[] array = new string[5] { "TrebleSunflowerPrefab", "treblesunflowerprefab", "treblesunflowerprefab", "assets/treblesunflower/treblesunflowerprefab.prefab", "TrebleSunflowerPrefab.prefab" };
			string[] array2 = new string[5] { "TrebleSunflowerPreview", "treblesunflowerpreview", "treblesunflowerpreview", "assets/treblesunflower/treblesunflowerpreview.prefab", "TrebleSunflowerPreview.prefab" };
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
		catch
		{
		}
		if (gameObject == null || gameObject2 == null)
		{
			Log.LogError("TrebleSunflower_BepInEx: 预制体或预览加载失败（TrebleSunflowerPrefab / TrebleSunflowerPreview）");
			return;
		}
		List<(int, int)> fusions = new List<(int, int)>
		{
			(1033, 1),
			(1, 1033)
		};
		CustomCore.RegisterCustomPlant<SunFlower, TrebleSunflowerComponent>(1827, gameObject, gameObject2, fusions, 0f, 15f, 0, 300, 15f, 150);
		CustomCore.AddPlantAlmanacStrings(1827, "超级三子向日葵", "<color=#3D1400>作者：梧萱梦汐X、挥刀不是刀</color>\n\n<color=#3D1400>特点：</color>\n<color=#0000FF>每15秒集中产生3个25阳光，有50%概率额外掉落一个阳光</color>\n\n<color=#905000>韧性：</color><color=#FF0000>300</color>\n<color=#905000>融合配方：</color><color=#FF0000>双子向日葵 + 向日葵</color>\n<color=#905000>产光效率：</color><color=#FF0000>25*3+25(50%概率)/15s</color>");
	}
}
