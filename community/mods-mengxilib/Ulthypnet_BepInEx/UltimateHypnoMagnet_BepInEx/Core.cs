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
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace UltimateHypnoMagnet_BepInEx;

[BepInPlugin("com.ultimatehypnomagnet.bepinex", "魅帝磁力菇植物BepInEx版本", "1.0.0")]
public class Core : BasePlugin
{
	public static Core Instance { get; private set; }

	public override void Load()
	{
		Instance = this;
		try
		{
			Log.LogInfo("魅帝磁力菇植物BepInEx版本: 开始加载插件...");
			ClassInjector.RegisterTypeInIl2Cpp<Ulthypnet>();
			new HarmonyLib.Harmony("com.ultimatehypnomagnet.bepinex").PatchAll();
			Log.LogInfo("魅帝磁力菇植物BepInEx版本: Harmony补丁已应用");
			LoadUlthypnetPlant();
		}
		catch (System.Exception ex)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(26, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("魅帝磁力菇植物BepInEx版本: 插件加载失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log.LogError(bepInExErrorLogInterpolatedStringHandler);
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(24, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("魅帝磁力菇植物BepInEx版本: 错误详情: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.StackTrace);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}

	private void LoadUlthypnetPlant()
	{
		try
		{
			Log.LogInfo("魅帝磁力菇植物BepInEx版本: 开始加载魅帝磁力菇植物资源...");
			Assembly executingAssembly = System.Reflection.Assembly.GetExecutingAssembly();
			string[] manifestResourceNames = executingAssembly.GetManifestResourceNames();
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(25, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("魅帝磁力菇植物BepInEx版本: 程序集名称: ");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(executingAssembly.GetName().Name);
			}
			log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(28, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("魅帝磁力菇植物BepInEx版本: 找到 ");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(manifestResourceNames.Length);
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral(" 个嵌入资源:");
			}
			log2.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			string[] array = manifestResourceNames;
			foreach (string t in array)
			{
				ManualLogSource log3 = Log;
				bool isEnabled3 = true;
				bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(22, 1, ref isEnabled3);
				if (isEnabled3)
				{
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral("魅帝磁力菇植物BepInEx版本:   - ");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(t);
				}
				log3.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			}
			AssetBundle assetBundle = null;
			try
			{
				assetBundle = CustomCore.GetAssetBundle(executingAssembly, "ulthypnet" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
			}
			catch (System.Exception ex)
			{
				ManualLogSource log4 = Log;
				bool isEnabled4 = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(48, 1, ref isEnabled4);
				if (isEnabled4)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("魅帝磁力菇植物BepInEx版本: CustomCore.GetAssetBundle 失败: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log4.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
			if (assetBundle == null && manifestResourceNames.Length != 0)
			{
				array = manifestResourceNames;
				foreach (string text in array)
				{
					if (!text.Contains("ulthypnet", System.StringComparison.OrdinalIgnoreCase))
					{
						continue;
					}
					ManualLogSource log5 = Log;
					bool isEnabled5 = true;
					bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(30, 1, ref isEnabled5);
					if (isEnabled5)
					{
						bepInExInfoLogInterpolatedStringHandler.AppendLiteral("魅帝磁力菇植物BepInEx版本: 尝试使用完整资源名称: ");
						bepInExInfoLogInterpolatedStringHandler.AppendFormatted(text);
					}
					log5.LogInfo(bepInExInfoLogInterpolatedStringHandler);
					try
					{
						string text2 = text;
						if (text.Contains('.'))
						{
							string[] array2 = text.Split('.');
							for (int j = 0; j < array2.Length; j++)
							{
								if (array2[j].Equals("ulthypnet", System.StringComparison.OrdinalIgnoreCase))
								{
									text2 = string.Join(".", array2.Skip(j));
									break;
								}
							}
						}
						assetBundle = CustomCore.GetAssetBundle(executingAssembly, AndroidAbName.Resolve(text2));
						if (assetBundle != null)
						{
							ManualLogSource log6 = Log;
							bool isEnabled6 = true;
							bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(32, 1, ref isEnabled6);
							if (isEnabled6)
							{
								bepInExInfoLogInterpolatedStringHandler.AppendLiteral("魅帝磁力菇植物BepInEx版本: 使用资源名称 '");
								bepInExInfoLogInterpolatedStringHandler.AppendFormatted(text2);
								bepInExInfoLogInterpolatedStringHandler.AppendLiteral("' 成功加载");
							}
							log6.LogInfo(bepInExInfoLogInterpolatedStringHandler);
							break;
						}
					}
					catch (System.Exception ex2)
					{
						ManualLogSource log7 = Log;
						bool isEnabled7 = true;
						BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler2 = new BepInExWarningLogInterpolatedStringHandler(32, 2, ref isEnabled7);
						if (isEnabled7)
						{
							bepInExWarningLogInterpolatedStringHandler2.AppendLiteral("魅帝磁力菇植物BepInEx版本: 尝试资源名称 '");
							bepInExWarningLogInterpolatedStringHandler2.AppendFormatted(text);
							bepInExWarningLogInterpolatedStringHandler2.AppendLiteral("' 失败: ");
							bepInExWarningLogInterpolatedStringHandler2.AppendFormatted(ex2.Message);
						}
						log7.LogWarning(bepInExWarningLogInterpolatedStringHandler2);
					}
				}
			}
			if (assetBundle == null)
			{
				string path = Application.streamingAssetsPath + "/Mods/ulthypnet";
				if (File.Exists(path))
				{
					assetBundle = AssetBundle.LoadFromFile(path);
				}
			}
			if (assetBundle == null)
			{
				Log.LogError("魅帝磁力菇植物BepInEx版本: 无法加载魅帝磁力菇植物资源包");
				return;
			}
			Log.LogInfo("魅帝磁力菇植物BepInEx版本: 成功加载魅帝磁力菇植物资源包");
			GameObject gameObject = null;
			GameObject gameObject2 = null;
			Il2CppReferenceArray<UnityEngine.Object> il2CppReferenceArray = assetBundle.LoadAllAssets();
			ManualLogSource log8 = Log;
			bool isEnabled8 = true;
			bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(36, 1, ref isEnabled8);
			if (isEnabled8)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("魅帝磁力菇植物BepInEx版本: AssetBundle包含 ");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(il2CppReferenceArray.Length);
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral(" 个资源");
			}
			log8.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			foreach (UnityEngine.Object item in il2CppReferenceArray)
			{
				ManualLogSource log9 = Log;
				bool isEnabled9 = true;
				bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(30, 2, ref isEnabled9);
				if (isEnabled9)
				{
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral("魅帝磁力菇植物BepInEx版本: 资源类型: ");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(item.GetType().Name);
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral(", 名称: ");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(item.name);
				}
				log9.LogInfo(bepInExInfoLogInterpolatedStringHandler);
				GameObject gameObject3 = item.TryCast<GameObject>();
				if (gameObject3 != null)
				{
					ManualLogSource log10 = Log;
					bool isEnabled10 = true;
					bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(32, 1, ref isEnabled10);
					if (isEnabled10)
					{
						bepInExInfoLogInterpolatedStringHandler.AppendLiteral("魅帝磁力菇植物BepInEx版本: 找到GameObject: ");
						bepInExInfoLogInterpolatedStringHandler.AppendFormatted(gameObject3.name);
					}
					log10.LogInfo(bepInExInfoLogInterpolatedStringHandler);
					if (gameObject3.name == "HypnoMagnetPrefab" || gameObject3.name == "HypnoMagnetPrefab.prefab")
					{
						Log.LogInfo("魅帝磁力菇植物BepInEx版本: 成功加载魅帝磁力菇植物Prefab");
						gameObject = gameObject3.Cast<GameObject>();
						Shooter component = gameObject.GetComponent<Shooter>();
						if ((UnityEngine.Object)(object)component != null)
						{
							((Plant)component).thePlantType = (PlantType)261;
						}
					}
					else if (gameObject3.name == "HypnoMagnetPreview" || gameObject3.name == "HypnoMagnetPreview.prefab")
					{
						Log.LogInfo("魅帝磁力菇植物BepInEx版本: 成功加载魅帝磁力菇植物Preview");
						gameObject2 = gameObject3.Cast<GameObject>();
					}
				}
				else
				{
					ManualLogSource log11 = Log;
					bool isEnabled11 = true;
					bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(43, 2, ref isEnabled11);
					if (isEnabled11)
					{
						bepInExInfoLogInterpolatedStringHandler.AppendLiteral("魅帝磁力菇植物BepInEx版本: 资源 ");
						bepInExInfoLogInterpolatedStringHandler.AppendFormatted(item.name);
						bepInExInfoLogInterpolatedStringHandler.AppendLiteral(" 不是GameObject类型，实际类型: ");
						bepInExInfoLogInterpolatedStringHandler.AppendFormatted(item.GetType().FullName);
					}
					log11.LogInfo(bepInExInfoLogInterpolatedStringHandler);
				}
			}
			if (gameObject == null || gameObject2 == null)
			{
				Log.LogInfo("魅帝磁力菇植物BepInEx版本: 尝试按名称直接加载资源...");
				string[] array3 = new string[3] { "HypnoMagnetPrefab", "hypnomagnetprefab", "HypnoMagnetPrefab.prefab" };
				string[] array4 = new string[3] { "HypnoMagnetPreview", "hypnomagnetpreview", "HypnoMagnetPreview.prefab" };
				array = array3;
				foreach (string text3 in array)
				{
					try
					{
						gameObject = assetBundle.GetAsset<GameObject>(text3);
						if (gameObject != null)
						{
							ManualLogSource log12 = Log;
							bool isEnabled12 = true;
							bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(34, 1, ref isEnabled12);
							if (isEnabled12)
							{
								bepInExInfoLogInterpolatedStringHandler.AppendLiteral("魅帝磁力菇植物BepInEx版本: 成功通过名称加载Prefab: ");
								bepInExInfoLogInterpolatedStringHandler.AppendFormatted(text3);
							}
							log12.LogInfo(bepInExInfoLogInterpolatedStringHandler);
							break;
						}
					}
					catch (System.Exception ex3)
					{
						ManualLogSource log13 = Log;
						bool isEnabled13 = true;
						bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(31, 2, ref isEnabled13);
						if (isEnabled13)
						{
							bepInExInfoLogInterpolatedStringHandler.AppendLiteral("魅帝磁力菇植物BepInEx版本: 加载Prefab失败 ");
							bepInExInfoLogInterpolatedStringHandler.AppendFormatted(text3);
							bepInExInfoLogInterpolatedStringHandler.AppendLiteral(": ");
							bepInExInfoLogInterpolatedStringHandler.AppendFormatted(ex3.Message);
						}
						log13.LogInfo(bepInExInfoLogInterpolatedStringHandler);
					}
				}
				array = array4;
				foreach (string text4 in array)
				{
					try
					{
						gameObject2 = assetBundle.GetAsset<GameObject>(text4);
						if (gameObject2 != null)
						{
							ManualLogSource log14 = Log;
							bool isEnabled14 = true;
							bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(35, 1, ref isEnabled14);
							if (isEnabled14)
							{
								bepInExInfoLogInterpolatedStringHandler.AppendLiteral("魅帝磁力菇植物BepInEx版本: 成功通过名称加载Preview: ");
								bepInExInfoLogInterpolatedStringHandler.AppendFormatted(text4);
							}
							log14.LogInfo(bepInExInfoLogInterpolatedStringHandler);
							break;
						}
					}
					catch (System.Exception ex4)
					{
						ManualLogSource log15 = Log;
						bool isEnabled15 = true;
						bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(32, 2, ref isEnabled15);
						if (isEnabled15)
						{
							bepInExInfoLogInterpolatedStringHandler.AppendLiteral("魅帝磁力菇植物BepInEx版本: 加载Preview失败 ");
							bepInExInfoLogInterpolatedStringHandler.AppendFormatted(text4);
							bepInExInfoLogInterpolatedStringHandler.AppendLiteral(": ");
							bepInExInfoLogInterpolatedStringHandler.AppendFormatted(ex4.Message);
						}
						log15.LogInfo(bepInExInfoLogInterpolatedStringHandler);
					}
				}
			}
			if (gameObject != null && gameObject2 != null)
			{
				Log.LogInfo("魅帝磁力菇植物BepInEx版本: 成功加载魅帝磁力菇植物AssetBundle");
				RegisterUlthypnetPlant(gameObject, gameObject2);
			}
			else
			{
				Log.LogError("魅帝磁力菇植物BepInEx版本: 无法找到魅帝磁力菇植物Prefab或Preview");
				if (gameObject == null)
				{
					Log.LogError("魅帝磁力菇植物BepInEx版本: Prefab为空");
				}
				if (gameObject2 == null)
				{
					Log.LogError("魅帝磁力菇植物BepInEx版本: Preview为空");
				}
			}
			Log.LogInfo("魅帝磁力菇植物BepInEx版本: LoadUlthypnetPlant 方法执行完成");
		}
		catch (System.Exception ex5)
		{
			ManualLogSource log16 = Log;
			bool isEnabled16 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(31, 1, ref isEnabled16);
			if (isEnabled16)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("魅帝磁力菇植物BepInEx版本: 加载魅帝磁力菇植物失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex5.Message);
			}
			log16.LogError(bepInExErrorLogInterpolatedStringHandler);
			ManualLogSource log17 = Log;
			bool isEnabled17 = true;
			bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(24, 1, ref isEnabled17);
			if (isEnabled17)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("魅帝磁力菇植物BepInEx版本: 错误详情: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex5.StackTrace);
			}
			log17.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
		finally
		{
			Log.LogInfo("魅帝磁力菇植物BepInEx版本: LoadUlthypnetPlant 方法执行完成（finally块）");
		}
	}

	private void RegisterUlthypnetPlant(GameObject prefab, GameObject preview)
	{
		try
		{
			Log.LogInfo("魅帝磁力菇植物BepInEx版本: 开始注册魅帝磁力菇植物...");
			List<(int, int)> fusions = new List<(int, int)>
			{
				(1157, 900),
				(900, 1157)
			};
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(50, 2, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("魅帝磁力菇植物BepInEx版本: 注册参数 -> BaseType: ");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(typeof(Magnetshroom).FullName);
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral(", CustomType: ");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(typeof(Ulthypnet).FullName);
			}
			log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			CustomCore.RegisterCustomPlant<Magnetshroom, Ulthypnet>(261, prefab, preview, fusions, 3f, 0f, 0, 300, 50f, 750);
			Magnetshroom component = prefab.GetComponent<Magnetshroom>();
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(47, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("魅帝磁力菇植物BepInEx版本: Prefab 是否挂载 Magnetshroom 组件: ");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted((UnityEngine.Object)(object)component != null);
			}
			log2.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			try
			{
				string[] array = prefab.GetComponents<Plant>()?.Where((Plant p) => (UnityEngine.Object)(object)p != null).Select((Plant p) =>
				{
					Il2CppSystem.Type il2CppType = ((Il2CppSystem.Object)(object)p).GetIl2CppType();
					return ((il2CppType != null) ? il2CppType.FullName : null) ?? ((object)p).GetType().FullName;
				}).ToArray();
				string[] value = array ?? System.Array.Empty<string>();
				ManualLogSource log3 = Log;
				bool isEnabled3 = true;
				bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(38, 1, ref isEnabled3);
				if (isEnabled3)
				{
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral("魅帝磁力菇植物BepInEx版本: Prefab 上的 Plant 组件: ");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(string.Join(", ", value));
				}
				log3.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			}
			catch (System.Exception ex)
			{
				ManualLogSource log4 = Log;
				bool isEnabled4 = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(35, 1, ref isEnabled4);
				if (isEnabled4)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("魅帝磁力菇植物BepInEx版本: 检查 Plant 组件类型失败: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log4.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
			if (!CustomCore.TypeMgrExtra.IsMagnetPlants.Contains((PlantType)261))
			{
				CustomCore.TypeMgrExtra.IsMagnetPlants.Add((PlantType)261);
				Log.LogInfo("魅帝磁力菇植物BepInEx版本: 魅帝磁力菇植物已添加到磁力系统");
			}
			try
			{
				string t = string.Join(", ", CustomCore.TypeMgrExtra.IsMagnetPlants.Select((PlantType p) =>
				{
					//IL_000b: Unknown result type (might be due to invalid IL or missing references)
					//IL_001f: Unknown result type (might be due to invalid IL or missing references)
					//IL_0025: Expected I4, but got Unknown
					return $"{p}({(int)p})";
				}));
				ManualLogSource log5 = Log;
				bool isEnabled5 = true;
				bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(28, 1, ref isEnabled5);
				if (isEnabled5)
				{
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral("魅帝磁力菇植物BepInEx版本: 当前磁力植物列表: ");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(t);
				}
				log5.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			}
			catch (System.Exception ex2)
			{
				ManualLogSource log6 = Log;
				bool isEnabled6 = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler2 = new BepInExWarningLogInterpolatedStringHandler(28, 1, ref isEnabled6);
				if (isEnabled6)
				{
					bepInExWarningLogInterpolatedStringHandler2.AppendLiteral("魅帝磁力菇植物BepInEx版本: 记录磁力列表失败: ");
					bepInExWarningLogInterpolatedStringHandler2.AppendFormatted(ex2.Message);
				}
				log6.LogWarning(bepInExWarningLogInterpolatedStringHandler2);
			}
			Log.LogInfo("魅帝磁力菇植物BepInEx版本: 魅帝磁力菇植物注册成功");
			string description = "给予铁器生成魅惑究极僵尸\r\n\r\n作者：梧萱梦汐X（适配）\r\n\r\n<color=#3D1400>特点：</color><color=red> 手动操作给予不同的铁器以生成不同的魅惑究极僵尸\r\n铁镐：究极舞台巡演车\r\n铁桶：究极Z教授\r\n小丑盒：究极玩偶匣皇\r\n橄榄头盔：究极黑橄榄将军\r\n机甲：究极机械保龄球\r\n超级机甲碎片：究极鱼型裂空机甲\r\n梯子：究极舞台巡演车</color>\r\n<color=#3D1400>融合配方：</color><color=red>魅帝菇+魅惑磁力菇</color>\r\n\r\n<color=#3D1400> 别被它软萌的外表骗了。当夜幕降临时，这株会\"变魔术\"的磁力菇，可是能把废铁场变成僵尸战场的\"魅惑女王\"呢～（悄悄说：它最得意的作品，永远是能让所有僵尸跟着跳机械舞的\"究极舞台巡演车\"——毕竟，有哪个僵尸能拒绝抵御住麦寇的诱惑呢？）</color>";
			CustomCore.AddPlantAlmanacStrings(261, "魅帝磁力菇(261)", description);
			Log.LogInfo("魅帝磁力菇植物BepInEx版本: 魅帝磁力菇植物图鉴字符串添加成功");
			Log.LogInfo("魅帝磁力菇植物BepInEx版本: 准备调用 RegisterItemUseEvents 方法...");
			try
			{
				RegisterItemUseEvents();
				Log.LogInfo("魅帝磁力菇植物BepInEx版本: RegisterItemUseEvents 方法调用完成");
			}
			catch (System.Exception ex3)
			{
				ManualLogSource log7 = Log;
				bool isEnabled7 = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(48, 1, ref isEnabled7);
				if (isEnabled7)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("魅帝磁力菇植物BepInEx版本: RegisterItemUseEvents 方法调用失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex3.Message);
				}
				log7.LogError(bepInExErrorLogInterpolatedStringHandler);
				ManualLogSource log8 = Log;
				bool isEnabled8 = true;
				bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(24, 1, ref isEnabled8);
				if (isEnabled8)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("魅帝磁力菇植物BepInEx版本: 异常类型: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex3.GetType().Name);
				}
				log8.LogError(bepInExErrorLogInterpolatedStringHandler);
				ManualLogSource log9 = Log;
				bool isEnabled9 = true;
				bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(24, 1, ref isEnabled9);
				if (isEnabled9)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("魅帝磁力菇植物BepInEx版本: 错误详情: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex3.StackTrace);
				}
				log9.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
		catch (System.Exception ex4)
		{
			ManualLogSource log10 = Log;
			bool isEnabled10 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler2 = new BepInExErrorLogInterpolatedStringHandler(31, 1, ref isEnabled10);
			if (isEnabled10)
			{
				bepInExErrorLogInterpolatedStringHandler2.AppendLiteral("魅帝磁力菇植物BepInEx版本: 注册魅帝磁力菇植物失败: ");
				bepInExErrorLogInterpolatedStringHandler2.AppendFormatted(ex4.Message);
			}
			log10.LogError(bepInExErrorLogInterpolatedStringHandler2);
			ManualLogSource log11 = Log;
			bool isEnabled11 = true;
			bepInExErrorLogInterpolatedStringHandler2 = new BepInExErrorLogInterpolatedStringHandler(24, 1, ref isEnabled11);
			if (isEnabled11)
			{
				bepInExErrorLogInterpolatedStringHandler2.AppendLiteral("魅帝磁力菇植物BepInEx版本: 错误详情: ");
				bepInExErrorLogInterpolatedStringHandler2.AppendFormatted(ex4.StackTrace);
			}
			log11.LogError(bepInExErrorLogInterpolatedStringHandler2);
		}
	}

	private void RegisterItemUseEvents()
	{
		try
		{
			Log.LogInfo("魅帝磁力菇植物BepInEx版本: 开始注册物品使用事件...");
			CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)261, (BucketType)2, (System.Action<Plant>)SummonJack);
			CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)261, (BucketType)1, (System.Action<Plant>)SummonStriker);
			CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)261, (BucketType)4, (System.Action<Plant>)SummonBowling);
			CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)261, (BucketType)5, (System.Action<Plant>)SummonSpider);
			CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)261, (BucketType)10, (System.Action<Plant>)SummonGramps);
			CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)261, (BucketType)0, (System.Action<Plant>)SummonGramps);
			CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)261, (BucketType)7, (System.Action<Plant>)SummonHypnodancer);
			CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)261, (BucketType)3, (System.Action<Plant>)SummonHypnodancer);
			CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)261, (BucketType)6, (System.Action<Plant>)SummonTrident);
			CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)261, (BucketType)8, (System.Action<Plant>)SummonAbyssal);
			CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)261, (BucketType)9, (System.Action<Plant>)SummonAbyssal);
			Log.LogInfo("魅帝磁力菇植物BepInEx版本: 物品使用事件注册成功");
			Log.LogInfo("魅帝磁力菇植物BepInEx版本: RegisterItemUseEvents 方法内部 try 块执行完成");
		}
		catch (System.Exception ex)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(30, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("魅帝磁力菇植物BepInEx版本: 注册物品使用事件失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log.LogError(bepInExErrorLogInterpolatedStringHandler);
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(24, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("魅帝磁力菇植物BepInEx版本: 错误详情: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.StackTrace);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
		finally
		{
			Log.LogInfo("魅帝磁力菇植物BepInEx版本: RegisterItemUseEvents 方法执行完成（finally块）");
		}
	}

	private static void SummonJack(Plant plant)
	{
		try
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)224, ((Component)(object)plant).transform.position.x, false);
			ManualLogSource log = Instance.Log;
			bool isEnabled = true;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(37, 0, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("魅帝磁力菇植物BepInEx版本: 召唤究极舞台巡演车 (ID: 224)");
			}
			log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		}
		catch (System.Exception ex)
		{
			ManualLogSource log2 = Instance.Log;
			bool isEnabled2 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(31, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("魅帝磁力菇植物BepInEx版本: 召唤究极舞台巡演车失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}

	private static void SummonStriker(Plant plant)
	{
		try
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)220, ((Component)(object)plant).transform.position.x, false);
			ManualLogSource log = Instance.Log;
			bool isEnabled = true;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(35, 0, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("魅帝磁力菇植物BepInEx版本: 召唤究极Z教授 (ID: 220)");
			}
			log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		}
		catch (System.Exception ex)
		{
			ManualLogSource log2 = Instance.Log;
			bool isEnabled2 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(29, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("魅帝磁力菇植物BepInEx版本: 召唤究极Z教授失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}

	private static void SummonBowling(Plant plant)
	{
		try
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)219, ((Component)(object)plant).transform.position.x, false);
			ManualLogSource log = Instance.Log;
			bool isEnabled = true;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(36, 0, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("魅帝磁力菇植物BepInEx版本: 召唤究极玩偶匣皇 (ID: 219)");
			}
			log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		}
		catch (System.Exception ex)
		{
			ManualLogSource log2 = Instance.Log;
			bool isEnabled2 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(30, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("魅帝磁力菇植物BepInEx版本: 召唤究极玩偶匣皇失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}

	private static void SummonSpider(Plant plant)
	{
		try
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)221, ((Component)(object)plant).transform.position.x, false);
			ManualLogSource log = Instance.Log;
			bool isEnabled = true;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(37, 0, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("魅帝磁力菇植物BepInEx版本: 召唤究极机械保龄球 (ID: 221)");
			}
			log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		}
		catch (System.Exception ex)
		{
			ManualLogSource log2 = Instance.Log;
			bool isEnabled2 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(31, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("魅帝磁力菇植物BepInEx版本: 召唤究极机械保龄球失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}

	private static void SummonGramps(Plant plant)
	{
		try
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)223, ((Component)(object)plant).transform.position.x, false);
			ManualLogSource log = Instance.Log;
			bool isEnabled = true;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(37, 0, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("魅帝磁力菇植物BepInEx版本: 召唤究极舞台巡演车 (ID: 223)");
			}
			log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		}
		catch (System.Exception ex)
		{
			ManualLogSource log2 = Instance.Log;
			bool isEnabled2 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(31, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("魅帝磁力菇植物BepInEx版本: 召唤究极舞台巡演车失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}

	private static void SummonHypnodancer(Plant plant)
	{
		try
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)222, ((Component)(object)plant).transform.position.x, false);
			ManualLogSource log = Instance.Log;
			bool isEnabled = true;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(36, 0, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("魅帝磁力菇植物BepInEx版本: 召唤究极玩偶匣皇 (ID: 222)");
			}
			log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		}
		catch (System.Exception ex)
		{
			ManualLogSource log2 = Instance.Log;
			bool isEnabled2 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(30, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("魅帝磁力菇植物BepInEx版本: 召唤究极玩偶匣皇失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}

	private static void SummonTrident(Plant plant)
	{
		try
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)218, ((Component)(object)plant).transform.position.x, false);
			ManualLogSource log = Instance.Log;
			bool isEnabled = true;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(37, 0, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("魅帝磁力菇植物BepInEx版本: 召唤究极黑橄榄将军 (ID: 218)");
			}
			log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		}
		catch (System.Exception ex)
		{
			ManualLogSource log2 = Instance.Log;
			bool isEnabled2 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(31, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("魅帝磁力菇植物BepInEx版本: 召唤究极黑橄榄将军失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}

	private static void SummonAbyssal(Plant plant)
	{
		try
		{
			CreateZombie.Instance.SetZombieWithMindControl(plant.thePlantRow, (ZombieType)212, ((Component)(object)plant).transform.position.x, false);
			ManualLogSource log = Instance.Log;
			bool isEnabled = true;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(38, 0, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("魅帝磁力菇植物BepInEx版本: 召唤究极鱼型裂空机甲 (ID: 212)");
			}
			log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		}
		catch (System.Exception ex)
		{
			ManualLogSource log2 = Instance.Log;
			bool isEnabled2 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(32, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("魅帝磁力菇植物BepInEx版本: 召唤究极鱼型裂空机甲失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}
}
