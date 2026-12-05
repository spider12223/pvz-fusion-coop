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
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace SniperHypno_BepInEx;

[BepInPlugin("com.sniperhypno.bepinex", "魅惑狙击射手 SniperHypno (BepInEx)", "1.0.0")]
public class Core : BasePlugin
{
	internal static Core Instance { get; private set; }

	public override void Load()
	{
		try
		{
			Instance = this;
			ClassInjector.RegisterTypeInIl2Cpp<SniperHypno>();
			HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly(), "com.sniperhypno.bepinex");
			LoadAndRegisterPlant();
			Log.LogInfo("SniperHypno_BepInEx: 插件加载完成");
		}
		catch (Exception ex)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(28, 2, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("SniperHypno_BepInEx: 加载失败: ");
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
				Application.streamingAssetsPath + "/Mods/sniperhypno",
				Application.streamingAssetsPath + "/Mods/sniperhypno.unity3d",
				Application.streamingAssetsPath + "/Mods/sniperhypno.bundle",
				Application.dataPath + "/StreamingAssets/Mods/sniperhypno",
				Application.dataPath + "/StreamingAssets/Mods/sniperhypno.unity3d",
				Application.dataPath + "/StreamingAssets/Mods/sniperhypno.bundle"
			};
			try
			{
				string directoryName = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
				if (!string.IsNullOrEmpty(directoryName))
				{
					list.Add(Path.Combine(directoryName, "sniperhypno"));
					list.Add(Path.Combine(directoryName, "sniperhypno.unity3d"));
					list.Add(Path.Combine(directoryName, "sniperhypno.bundle"));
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
						BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(33, 1, ref isEnabled);
						if (isEnabled)
						{
							bepInExInfoLogInterpolatedStringHandler.AppendLiteral("SniperHypno_BepInEx: 尝试从文件加载资源包: ");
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
					BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler2 = new BepInExInfoLogInterpolatedStringHandler(31, 2, ref isEnabled2);
					if (isEnabled2)
					{
						bepInExInfoLogInterpolatedStringHandler2.AppendLiteral("SniperHypno_BepInEx: 资源包加载失败 ");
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
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler3 = new BepInExInfoLogInterpolatedStringHandler(31, 1, ref isEnabled3);
			if (isEnabled3)
			{
				bepInExInfoLogInterpolatedStringHandler3.AppendLiteral("SniperHypno_BepInEx: 文件加载过程异常: ");
				bepInExInfoLogInterpolatedStringHandler3.AppendFormatted(ex2.Message);
			}
			log3.LogInfo(bepInExInfoLogInterpolatedStringHandler3);
		}
		if (assetBundle == null)
		{
			try
			{
				Log.LogInfo("SniperHypno_BepInEx: 尝试从嵌入资源加载 sniperhypno");
				assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "sniperhypno" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
			}
			catch (Exception ex3)
			{
				ManualLogSource log4 = Log;
				bool isEnabled4 = true;
				BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler4 = new BepInExInfoLogInterpolatedStringHandler(31, 1, ref isEnabled4);
				if (isEnabled4)
				{
					bepInExInfoLogInterpolatedStringHandler4.AppendLiteral("SniperHypno_BepInEx: 嵌入资源加载异常: ");
					bepInExInfoLogInterpolatedStringHandler4.AppendFormatted(ex3.Message);
				}
				log4.LogInfo(bepInExInfoLogInterpolatedStringHandler4);
			}
		}
		if (assetBundle == null)
		{
			Log.LogError("SniperHypno_BepInEx: 无法加载资源包 sniperhypno，请确认文件位于 StreamingAssets/Mods 或插件同目录。");
			return;
		}
		GameObject gameObject = null;
		GameObject gameObject2 = null;
		try
		{
			Il2CppReferenceArray<UnityEngine.Object> il2CppReferenceArray = assetBundle.LoadAllAssets();
			foreach (UnityEngine.Object item2 in il2CppReferenceArray)
			{
				GameObject gameObject3 = ((Il2CppObjectBase)(object)item2).TryCast<GameObject>();
				if (!(gameObject3 == null))
				{
					if (string.Equals(gameObject3.name, "SniperPeaPrefab", StringComparison.OrdinalIgnoreCase))
					{
						gameObject = ((Il2CppObjectBase)(object)gameObject3).Cast<GameObject>();
					}
					else if (string.Equals(gameObject3.name, "SniperPeaPreview", StringComparison.OrdinalIgnoreCase))
					{
						gameObject2 = ((Il2CppObjectBase)(object)gameObject3).Cast<GameObject>();
					}
				}
			}
			if (gameObject == null)
			{
				GameObject gameObject4 = il2CppReferenceArray.Select((UnityEngine.Object a) => ((Il2CppObjectBase)(object)a).TryCast<GameObject>()).FirstOrDefault((GameObject g) => g != null);
				gameObject = ((gameObject4 != null) ? ((Il2CppObjectBase)(object)gameObject4).Cast<GameObject>() : null);
			}
			if (gameObject2 == null)
			{
				GameObject gameObject5 = il2CppReferenceArray.Select((UnityEngine.Object a) => ((Il2CppObjectBase)(object)a).TryCast<GameObject>()).Skip(1).FirstOrDefault((GameObject g) => g != null);
				gameObject2 = ((gameObject5 != null) ? ((Il2CppObjectBase)(object)gameObject5).Cast<GameObject>() : null);
			}
		}
		catch (Exception ex4)
		{
			ManualLogSource log5 = Log;
			bool isEnabled5 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(30, 1, ref isEnabled5);
			if (isEnabled5)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("SniperHypno_BepInEx: 解析资源包失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex4.Message);
			}
			log5.LogError(bepInExErrorLogInterpolatedStringHandler);
			return;
		}
		if (gameObject == null || gameObject2 == null)
		{
			Log.LogError("SniperHypno_BepInEx: 未找到 SniperHypno 的 Prefab 或 Preview");
			return;
		}
		try
		{
			((Plant)(gameObject.GetComponent<SniperPea>() ?? gameObject.AddComponent<SniperPea>())).thePlantType = (PlantType)1720;
		}
		catch (Exception ex5)
		{
			ManualLogSource log6 = Log;
			bool isEnabled6 = true;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler5 = new BepInExInfoLogInterpolatedStringHandler(40, 1, ref isEnabled6);
			if (isEnabled6)
			{
				bepInExInfoLogInterpolatedStringHandler5.AppendLiteral("SniperHypno_BepInEx: 设置 SniperPea 组件失败: ");
				bepInExInfoLogInterpolatedStringHandler5.AppendFormatted(ex5.Message);
			}
			log6.LogInfo(bepInExInfoLogInterpolatedStringHandler5);
		}
		List<(int, int)> fusions = new List<(int, int)>
		{
			(1109, 900),
			(900, 1109)
		};
		try
		{
			CustomCore.RegisterCustomPlant<SniperPea, SniperHypno>(1720, gameObject, gameObject2, fusions, 1.5f, 0f, 300, 300, 50f, 750);
			CustomCore.AddPlantAlmanacStrings(1720, "魅惑狙击射手(1720)", "狙击时魅惑僵尸\n\n<color=#3D1400>作者：</color><color=red>梧萱梦汐X（复刻）</color>\n\n<color=#3D1400>伤害：</color><color=red>300/1.5秒</color>\n<color=#3D1400>特点：</color><color=red>每次狙击时魅惑僵尸，对不可魅惑的僵尸造成300伤害。</color>\n<color=#3D1400>融合配方：</color><color=red>魅帝菇+狙击射手</color>\n\n<color=#3D1400>狙击射手蹲在屋顶调试瞄准镜时，路过的魅帝菇轻轻按在了它的枪杆上说道，“这样，你的子弹就能既击穿脑袋，又敲开心门啦。”魅帝菇晃了晃伞盖，菌丝便顺着枪管爬了进去，在准星处织出半透明的光网。</color>");
			Log.LogInfo("SniperHypno_BepInEx: 魅惑狙击射手注册完成");
		}
		catch (Exception ex6)
		{
			ManualLogSource log7 = Log;
			bool isEnabled7 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler2 = new BepInExErrorLogInterpolatedStringHandler(30, 2, ref isEnabled7);
			if (isEnabled7)
			{
				bepInExErrorLogInterpolatedStringHandler2.AppendLiteral("SniperHypno_BepInEx: 注册植物失败: ");
				bepInExErrorLogInterpolatedStringHandler2.AppendFormatted(ex6.Message);
				bepInExErrorLogInterpolatedStringHandler2.AppendLiteral("\n");
				bepInExErrorLogInterpolatedStringHandler2.AppendFormatted(ex6.StackTrace);
			}
			log7.LogError(bepInExErrorLogInterpolatedStringHandler2);
		}
	}
}
