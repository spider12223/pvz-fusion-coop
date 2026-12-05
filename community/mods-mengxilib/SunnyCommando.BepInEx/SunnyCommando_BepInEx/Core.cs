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

namespace SunnyCommando_BepInEx;

[BepInPlugin("com.sunnycommando.bepinex", "Sunny Commando (BepInEx)", "1.0.0")]
public class Core : BasePlugin
{
	internal const int PlantId = 806;

	internal const int SmallSunItemType = 1;

	internal const int SmallSunValue = 5;

	private HarmonyLib.Harmony _harmony;

	public override void Load()
	{
		Log.LogInfo("SunnyCommando_BepInEx: 开始加载插件...");
		try
		{
			ClassInjector.RegisterTypeInIl2Cpp<SunnyCommandoBehaviour>();
			ClassInjector.RegisterTypeInIl2Cpp<SunnyCommandoSunStack>();
			_harmony = HarmonyLib.Harmony.CreateAndPatchAll(typeof(Core).Assembly, "com.sunnycommando.bepinex.harmony");
			AssetBundle assetBundle = LoadAssetBundle();
			if (assetBundle == null)
			{
				Log.LogError("SunnyCommando_BepInEx: 无法加载 sunnycommando 资源包，插件初始化中止。");
				return;
			}
			if (!TryExtractAssets(assetBundle, out var prefab, out var preview))
			{
				Log.LogError("SunnyCommando_BepInEx: 资源包中缺失 SuperGatlingPrefab 或 SuperGatlingPreview。");
				return;
			}
			EnsureBaseComponent(prefab);
			List<(int, int)> fusions = new List<(int, int)>
			{
				(1, 1168),
				(1168, 1),
				(1000, 1090),
				(1090, 1000),
				(1651, 0),
				(0, 1651)
			};
			CustomCore.RegisterCustomPlant<SuperSnowGatling, SunnyCommandoBehaviour>(806, prefab, preview, fusions, 0.3f, 0f, 100, 300, 50f, 175);
			CustomCore.AddPlantAlmanacStrings(806, "超级阳光机枪射手(806)", "一次发射六颗阳光子弹，有概率一次发射大量阳光子弹\n\n<color=#3D1400>伤害：</color><color=red>100×6/0.3秒</color>\n<color=#3D1400>特点：</color><color=red>子弹命中僵尸时会为其叠加“阳光层数”，层数以黄色数字显示在僵尸附近；僵尸死亡时，每5层“阳光层数”在其位置生成1个阳光。</color>\n<color=#3D1400>技能：</color><color=red>发射子弹时，会为全场豌豆向目葵的子弹赋予叠加“阳光层数”的能力。</color>\n<color=#3D1400>融合配方：</color><color=red>超级机枪射手+向日葵</color>\n\n<color=#3D1400>作者：</color><color=red>梧萱梦汐X（重制）</color>\n<color=#3D1400>向日葵豌豆射手的超好搭档</color>\n");
			Log.LogInfo("SunnyCommando_BepInEx: 插件加载完成，超级阳光机枪射手已注册。");
		}
		catch (Exception ex)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(30, 2, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("SunnyCommando_BepInEx: 加载失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("\n");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.StackTrace);
			}
			log.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}

	private static void EnsureBaseComponent(GameObject prefab)
	{
		foreach (Shooter componentsInChild in prefab.GetComponentsInChildren<Shooter>(includeInactive: true))
		{
			UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(object)componentsInChild);
		}
		SuperSnowGatling val = prefab.GetComponent<SuperSnowGatling>();
		if ((UnityEngine.Object)(object)val == null)
		{
			val = prefab.AddComponent<SuperSnowGatling>();
		}
		((Plant)val).thePlantType = (PlantType)806;
	}

	private AssetBundle LoadAssetBundle()
	{
		AssetBundle assetBundle = null;
		List<string> list = new List<string>
		{
			Path.Combine(Application.streamingAssetsPath, "Mods", "sunnycommando"),
			Path.Combine(Application.streamingAssetsPath, "Mods", "sunnycommando.unity3d"),
			Path.Combine(Application.streamingAssetsPath, "Mods", "sunnycommando.bundle"),
			Path.Combine(Application.dataPath, "StreamingAssets", "Mods", "sunnycommando"),
			Path.Combine(Application.dataPath, "StreamingAssets", "Mods", "sunnycommando.unity3d"),
			Path.Combine(Application.dataPath, "StreamingAssets", "Mods", "sunnycommando.bundle")
		};
		try
		{
			string directoryName = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
			if (!string.IsNullOrEmpty(directoryName))
			{
				list.Add(Path.Combine(directoryName, "sunnycommando"));
				list.Add(Path.Combine(directoryName, "sunnycommando.unity3d"));
				list.Add(Path.Combine(directoryName, "sunnycommando.bundle"));
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(33, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("SunnyCommando_BepInEx: 获取插件目录失败: ");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		}
		foreach (string item in list.Where(File.Exists))
		{
			try
			{
				ManualLogSource log2 = Log;
				bool isEnabled2 = true;
				BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler2 = new BepInExInfoLogInterpolatedStringHandler(35, 1, ref isEnabled2);
				if (isEnabled2)
				{
					bepInExInfoLogInterpolatedStringHandler2.AppendLiteral("SunnyCommando_BepInEx: 尝试从文件加载资源包: ");
					bepInExInfoLogInterpolatedStringHandler2.AppendFormatted(item);
				}
				log2.LogInfo(bepInExInfoLogInterpolatedStringHandler2);
				assetBundle = AssetBundle.LoadFromFile(item);
				if (assetBundle != null)
				{
					Log.LogInfo("SunnyCommando_BepInEx: 成功从文件加载资源包。");
					break;
				}
			}
			catch (Exception ex2)
			{
				ManualLogSource log3 = Log;
				bool isEnabled3 = true;
				BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler3 = new BepInExInfoLogInterpolatedStringHandler(32, 2, ref isEnabled3);
				if (isEnabled3)
				{
					bepInExInfoLogInterpolatedStringHandler3.AppendLiteral("SunnyCommando_BepInEx: 从 ");
					bepInExInfoLogInterpolatedStringHandler3.AppendFormatted(item);
					bepInExInfoLogInterpolatedStringHandler3.AppendLiteral(" 加载失败: ");
					bepInExInfoLogInterpolatedStringHandler3.AppendFormatted(ex2.Message);
				}
				log3.LogInfo(bepInExInfoLogInterpolatedStringHandler3);
			}
		}
		if (assetBundle == null)
		{
			Log.LogInfo("SunnyCommando_BepInEx: 尝试从嵌入资源加载资源包 sunnycommando。");
			assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "sunnycommando" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		}
		return assetBundle;
	}

	private bool TryExtractAssets(AssetBundle bundle, out GameObject prefab, out GameObject preview)
	{
		prefab = null;
		preview = null;
		try
		{
			foreach (string allAssetName in bundle.GetAllAssetNames())
			{
				ManualLogSource log = Log;
				bool isEnabled = true;
				BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(30, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral("SunnyCommando_BepInEx: 资源包包含: ");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(allAssetName);
				}
				log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler2 = new BepInExInfoLogInterpolatedStringHandler(31, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExInfoLogInterpolatedStringHandler2.AppendLiteral("SunnyCommando_BepInEx: 列举资源失败: ");
				bepInExInfoLogInterpolatedStringHandler2.AppendFormatted(ex.Message);
			}
			log2.LogInfo(bepInExInfoLogInterpolatedStringHandler2);
		}
		string[] array = new string[3] { "SuperGatlingPrefab", "supergatlingprefab", "assets/sunnycommando/supergatlingprefab.prefab" };
		string[] array2 = new string[3] { "SuperGatlingPreview", "supergatlingpreview", "assets/sunnycommando/supergatlingpreview.prefab" };
		string[] array3 = array;
		foreach (string text in array3)
		{
			try
			{
				prefab = bundle.GetAsset<GameObject>(text);
				if (prefab != null)
				{
					ManualLogSource log3 = Log;
					bool isEnabled3 = true;
					BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler3 = new BepInExInfoLogInterpolatedStringHandler(29, 1, ref isEnabled3);
					if (isEnabled3)
					{
						bepInExInfoLogInterpolatedStringHandler3.AppendLiteral("SunnyCommando_BepInEx: 找到预制体 ");
						bepInExInfoLogInterpolatedStringHandler3.AppendFormatted(text);
					}
					log3.LogInfo(bepInExInfoLogInterpolatedStringHandler3);
					break;
				}
			}
			catch
			{
			}
		}
		array3 = array2;
		foreach (string text2 in array3)
		{
			try
			{
				preview = bundle.GetAsset<GameObject>(text2);
				if (preview != null)
				{
					ManualLogSource log4 = Log;
					bool isEnabled4 = true;
					BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler4 = new BepInExInfoLogInterpolatedStringHandler(28, 1, ref isEnabled4);
					if (isEnabled4)
					{
						bepInExInfoLogInterpolatedStringHandler4.AppendLiteral("SunnyCommando_BepInEx: 找到预览 ");
						bepInExInfoLogInterpolatedStringHandler4.AppendFormatted(text2);
					}
					log4.LogInfo(bepInExInfoLogInterpolatedStringHandler4);
					break;
				}
			}
			catch
			{
			}
		}
		if (prefab != null)
		{
			return preview != null;
		}
		return false;
	}
}
