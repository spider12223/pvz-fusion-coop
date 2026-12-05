using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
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

namespace ObsidianSeed_BepInEx;

[BepInPlugin("com.obsidianseed.bepinex", "黑曜石西瓜植物BepInEx版本", "1.0.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		Log.LogInfo("黑曜石西瓜植物BepInEx版本: 开始加载插件...");
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		Log.LogInfo("黑曜石西瓜植物BepInEx版本: Harmony补丁已应用");
		ClassInjector.RegisterTypeInIl2Cpp<ObsidianSeed>();
		ClassInjector.RegisterTypeInIl2Cpp<ObsidianMelonpult>();
		LoadObsidianSeedPlant();
		try
		{
			List<MethodInfo> list = (from m in typeof(CustomCore).GetMethods(BindingFlags.Static | BindingFlags.Public)
				where m.Name == "RegisterCustomBuff"
				orderby m.GetParameters().Length descending
				select m).ToList();
			int num = -1;
			bool flag = false;
			foreach (MethodInfo item in list)
			{
				ParameterInfo[] parameters = item.GetParameters();
				if (parameters.Length < 5 || parameters[0].ParameterType != typeof(string) || parameters[1].ParameterType != typeof(BuffType) || parameters[2].ParameterType != typeof(Func<bool>) || parameters[3].ParameterType != typeof(int) || parameters[4].ParameterType != typeof(PlantType))
				{
					continue;
				}
				List<object> list2 = new List<object>
				{
					"种子加速：黑曜石西瓜投手的种子生产时间从30秒降低为10秒",
					(object)(BuffType)1,
					(Func<bool>)(() => (UnityEngine.Object)(object)Board.Instance != null && Board.Instance.ObjectExist<ObsidianMelonpult>()),
					0,
					(object)(PlantType)260
				};
				for (int num2 = 5; num2 < parameters.Length; num2++)
				{
					ParameterInfo parameterInfo = parameters[num2];
					Type parameterType = parameterInfo.ParameterType;
					string text = (parameterInfo.Name ?? string.Empty).ToLowerInvariant();
					if (parameterType == typeof(int))
					{
						if (text.Contains("level"))
						{
							list2.Add(1);
						}
						else if (text.Contains("id"))
						{
							list2.Add(426001);
						}
						else
						{
							list2.Add(0);
						}
					}
					else if (parameterType == typeof(bool))
					{
						list2.Add(false);
					}
					else if (parameterType == typeof(PlantType))
					{
						list2.Add(-1);
					}
					else if (parameterType.IsEnum)
					{
						if (parameterType.Name.IndexOf("Zombie", StringComparison.OrdinalIgnoreCase) >= 0)
						{
							list2.Add(Enum.ToObject(parameterType, -1));
						}
						else
						{
							list2.Add(Enum.GetValues(parameterType).GetValue(0));
						}
					}
					else if (parameterInfo.HasDefaultValue)
					{
						list2.Add(parameterInfo.DefaultValue ?? (parameterType.IsValueType ? Activator.CreateInstance(parameterType) : null));
					}
					else
					{
						list2.Add(parameterType.IsValueType ? Activator.CreateInstance(parameterType) : null);
					}
				}
				if (item.Invoke(null, list2.ToArray()) is int num3 && num3 != -1)
				{
					num = num3;
					flag = true;
					break;
				}
			}
			ObsidianMelonpult.Buff = (flag ? num : (-1));
			if (flag)
			{
				ManualLogSource log = Log;
				bool isEnabled = true;
				BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(19, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[黑曜石西瓜] 词条注册成功，ID: ");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(ObsidianMelonpult.Buff);
				}
				log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			}
			else
			{
				Log.LogWarning("[黑曜石西瓜] 未匹配到可用 RegisterCustomBuff 签名，词条功能将不可用");
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(16, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[黑曜石西瓜] 注册词条失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler);
			ManualLogSource log3 = Log;
			bool isEnabled3 = true;
			bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(14, 1, ref isEnabled3);
			if (isEnabled3)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[黑曜石西瓜] 异常类型: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.GetType().Name);
			}
			log3.LogError(bepInExErrorLogInterpolatedStringHandler);
			ObsidianMelonpult.Buff = -1;
		}
		Log.LogInfo("黑曜石西瓜植物BepInEx版本: 插件加载完成 - 黑曜石西瓜植物功能已启用");
		Log.LogInfo("黑曜石西瓜植物BepInEx版本: 功能包括 - 生长后生成火线和冰冻效果");
	}

	private void LoadObsidianSeedPlant()
	{
		try
		{
			Log.LogInfo("黑曜石西瓜植物BepInEx版本: 开始加载黑曜石西瓜植物资源...");
			LoadObsidianSeed();
			LoadObsidianMelon();
		}
		catch (Exception ex)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(26, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("黑曜石西瓜植物BepInEx版本: 资源加载失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log.LogError(bepInExErrorLogInterpolatedStringHandler);
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(24, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("黑曜石西瓜植物BepInEx版本: 错误详情: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.StackTrace);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}

	private void LoadObsidianSeed()
	{
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "obsidianseed" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			assetBundle = AssetBundle.LoadFromFile(Application.streamingAssetsPath + "/Mods/obsidianseed");
		}
		if (!(assetBundle != null))
		{
			Log.LogError("黑曜石西瓜植物BepInEx版本: 无法加载黑曜石种子资源包");
			return;
		}
		Log.LogInfo("黑曜石西瓜植物BepInEx版本: 尝试从obsidianseed Bundle加载黑曜石种子资源...");
		string[]? array = assetBundle.GetAllAssetNames();
		ManualLogSource log = Log;
		bool isEnabled = true;
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(44, 0, ref isEnabled);
		if (isEnabled)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("黑曜石西瓜植物BepInEx版本: obsidianseed Bundle中包含的资源:");
		}
		log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		string[] array2 = array;
		foreach (string t in array2)
		{
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(4, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("  - ");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(t);
			}
			log2.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		}
		string[] array3 = new string[4] { "wallnutprefab", "wallnutprefab.prefab", "WallNutPrefab", "assets/obsidianseed/wallnutprefab.prefab" };
		string[] array4 = new string[4] { "wallnutpreview", "wallnutpreview.prefab", "WallNutPreview", "assets/obsidianseed/wallnutpreview.prefab" };
		GameObject gameObject = null;
		GameObject gameObject2 = null;
		Log.LogInfo("黑曜石西瓜植物BepInEx版本: 尝试加载黑曜石种子预制体...");
		array2 = array3;
		foreach (string text in array2)
		{
			ManualLogSource log3 = Log;
			bool isEnabled3 = true;
			bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(27, 1, ref isEnabled3);
			if (isEnabled3)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("黑曜石西瓜植物BepInEx版本: 尝试加载预制体: ");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(text);
			}
			log3.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			try
			{
				gameObject = assetBundle.GetAsset<GameObject>(text);
				if (gameObject != null)
				{
					ManualLogSource log4 = Log;
					bool isEnabled4 = true;
					bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(32, 1, ref isEnabled4);
					if (isEnabled4)
					{
						bepInExInfoLogInterpolatedStringHandler.AppendLiteral("黑曜石西瓜植物BepInEx版本: 成功找到黑曜石种子预制体: ");
						bepInExInfoLogInterpolatedStringHandler.AppendFormatted(text);
					}
					log4.LogInfo(bepInExInfoLogInterpolatedStringHandler);
					break;
				}
				ManualLogSource log5 = Log;
				bool isEnabled5 = true;
				bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(27, 1, ref isEnabled5);
				if (isEnabled5)
				{
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral("黑曜石西瓜植物BepInEx版本: 预制体加载失败: ");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(text);
				}
				log5.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			}
			catch (Exception ex)
			{
				ManualLogSource log6 = Log;
				bool isEnabled6 = true;
				bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(30, 2, ref isEnabled6);
				if (isEnabled6)
				{
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral("黑曜石西瓜植物BepInEx版本: 预制体加载异常: ");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(text);
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral(" - ");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log6.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			}
		}
		Log.LogInfo("黑曜石西瓜植物BepInEx版本: 尝试加载黑曜石种子预览...");
		array2 = array4;
		foreach (string text2 in array2)
		{
			ManualLogSource log7 = Log;
			bool isEnabled7 = true;
			bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(26, 1, ref isEnabled7);
			if (isEnabled7)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("黑曜石西瓜植物BepInEx版本: 尝试加载预览: ");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(text2);
			}
			log7.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			try
			{
				gameObject2 = assetBundle.GetAsset<GameObject>(text2);
				if (gameObject2 != null)
				{
					ManualLogSource log8 = Log;
					bool isEnabled8 = true;
					bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(31, 1, ref isEnabled8);
					if (isEnabled8)
					{
						bepInExInfoLogInterpolatedStringHandler.AppendLiteral("黑曜石西瓜植物BepInEx版本: 成功找到黑曜石种子预览: ");
						bepInExInfoLogInterpolatedStringHandler.AppendFormatted(text2);
					}
					log8.LogInfo(bepInExInfoLogInterpolatedStringHandler);
					break;
				}
				ManualLogSource log9 = Log;
				bool isEnabled9 = true;
				bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(26, 1, ref isEnabled9);
				if (isEnabled9)
				{
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral("黑曜石西瓜植物BepInEx版本: 预览加载失败: ");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(text2);
				}
				log9.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			}
			catch (Exception ex2)
			{
				ManualLogSource log10 = Log;
				bool isEnabled10 = true;
				bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(29, 2, ref isEnabled10);
				if (isEnabled10)
				{
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral("黑曜石西瓜植物BepInEx版本: 预览加载异常: ");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(text2);
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral(" - ");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(ex2.Message);
				}
				log10.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			}
		}
		if (gameObject != null && gameObject2 != null)
		{
			Log.LogInfo("黑曜石西瓜植物BepInEx版本: 成功加载黑曜石种子资源包");
			CustomCore.RegisterCustomPlant<WallNut, ObsidianSeed>(266, gameObject, gameObject2, new List<(int, int)>(), 1.5f, 0f, 500, 2000, 50f, 175);
			string name = "黑曜石种子(266)";
			string description = "生长为黑曜石西瓜\n\n<color=#3D1400>特点：</color><color=red>播种后90秒生长出一个黑曜石西瓜投手</color>\n\n<color=#3D1400>承伤特性：</color><color=red>为全场植物承伤，每次伤害限伤50点。可以消耗自身血量为其他破损植物回复血量</color>\n\n<color=#3D1400>融合配方：</color><color=red>暂无</color>\n<color=#3D1400>我们瓜瓜的子嗣</color>\n\n<color=#3D1400>作者：梧萱梦汐X（复刻）</color>\n";
			CustomCore.AddPlantAlmanacStrings(266, name, description);
			Log.LogInfo("黑曜石西瓜植物BepInEx版本: 黑曜石种子植物注册成功");
		}
		else
		{
			Log.LogError("黑曜石西瓜植物BepInEx版本: 无法加载黑曜石种子预制体或预览");
		}
	}

	private void LoadObsidianMelon()
	{
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "hybridmelon" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			assetBundle = AssetBundle.LoadFromFile(Application.streamingAssetsPath + "/Mods/hybridmelon");
		}
		if (!(assetBundle != null))
		{
			Log.LogError("黑曜石西瓜植物BepInEx版本: 无法加载黑曜石西瓜投手资源包");
			return;
		}
		Log.LogInfo("黑曜石西瓜植物BepInEx版本: 尝试从hybridmelon Bundle加载黑曜石西瓜投手资源...");
		string[]? array = assetBundle.GetAllAssetNames();
		ManualLogSource log = Log;
		bool isEnabled = true;
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(43, 0, ref isEnabled);
		if (isEnabled)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("黑曜石西瓜植物BepInEx版本: hybridmelon Bundle中包含的资源:");
		}
		log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		string[] array2 = array;
		foreach (string t in array2)
		{
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(4, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("  - ");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(t);
			}
			log2.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		}
		string[] array3 = new string[4] { "firemelonprefab", "firemelonprefab.prefab", "FireMelonPrefab", "assets/obsidianmelon/firemelonprefab.prefab" };
		string[] array4 = new string[4] { "melonpultpreview", "melonpultpreview.prefab", "MelonpultPreview", "assets/obsidianmelon/melonpultpreview.prefab" };
		GameObject gameObject = null;
		GameObject gameObject2 = null;
		Log.LogInfo("黑曜石西瓜植物BepInEx版本: 尝试加载黑曜石西瓜投手预制体...");
		array2 = array3;
		foreach (string text in array2)
		{
			ManualLogSource log3 = Log;
			bool isEnabled3 = true;
			bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(27, 1, ref isEnabled3);
			if (isEnabled3)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("黑曜石西瓜植物BepInEx版本: 尝试加载预制体: ");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(text);
			}
			log3.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			try
			{
				gameObject = assetBundle.GetAsset<GameObject>(text);
				if (gameObject != null)
				{
					ManualLogSource log4 = Log;
					bool isEnabled4 = true;
					bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(34, 1, ref isEnabled4);
					if (isEnabled4)
					{
						bepInExInfoLogInterpolatedStringHandler.AppendLiteral("黑曜石西瓜植物BepInEx版本: 成功找到黑曜石西瓜投手预制体: ");
						bepInExInfoLogInterpolatedStringHandler.AppendFormatted(text);
					}
					log4.LogInfo(bepInExInfoLogInterpolatedStringHandler);
					break;
				}
				ManualLogSource log5 = Log;
				bool isEnabled5 = true;
				bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(27, 1, ref isEnabled5);
				if (isEnabled5)
				{
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral("黑曜石西瓜植物BepInEx版本: 预制体加载失败: ");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(text);
				}
				log5.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			}
			catch (Exception ex)
			{
				ManualLogSource log6 = Log;
				bool isEnabled6 = true;
				bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(30, 2, ref isEnabled6);
				if (isEnabled6)
				{
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral("黑曜石西瓜植物BepInEx版本: 预制体加载异常: ");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(text);
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral(" - ");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log6.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			}
		}
		Log.LogInfo("黑曜石西瓜植物BepInEx版本: 尝试加载黑曜石西瓜投手预览...");
		array2 = array4;
		foreach (string text2 in array2)
		{
			ManualLogSource log7 = Log;
			bool isEnabled7 = true;
			bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(26, 1, ref isEnabled7);
			if (isEnabled7)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("黑曜石西瓜植物BepInEx版本: 尝试加载预览: ");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(text2);
			}
			log7.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			try
			{
				gameObject2 = assetBundle.GetAsset<GameObject>(text2);
				if (gameObject2 != null)
				{
					ManualLogSource log8 = Log;
					bool isEnabled8 = true;
					bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(33, 1, ref isEnabled8);
					if (isEnabled8)
					{
						bepInExInfoLogInterpolatedStringHandler.AppendLiteral("黑曜石西瓜植物BepInEx版本: 成功找到黑曜石西瓜投手预览: ");
						bepInExInfoLogInterpolatedStringHandler.AppendFormatted(text2);
					}
					log8.LogInfo(bepInExInfoLogInterpolatedStringHandler);
					break;
				}
				ManualLogSource log9 = Log;
				bool isEnabled9 = true;
				bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(26, 1, ref isEnabled9);
				if (isEnabled9)
				{
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral("黑曜石西瓜植物BepInEx版本: 预览加载失败: ");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(text2);
				}
				log9.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			}
			catch (Exception ex2)
			{
				ManualLogSource log10 = Log;
				bool isEnabled10 = true;
				bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(29, 2, ref isEnabled10);
				if (isEnabled10)
				{
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral("黑曜石西瓜植物BepInEx版本: 预览加载异常: ");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(text2);
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral(" - ");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(ex2.Message);
				}
				log10.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			}
		}
		if (gameObject != null && gameObject2 != null)
		{
			Log.LogInfo("黑曜石西瓜植物BepInEx版本: 成功加载黑曜石西瓜投手资源包");
			CustomCore.RegisterCustomPlant<WinterMelon, ObsidianMelonpult>(260, gameObject, gameObject2, new List<(int, int)>(2)
			{
				(1116, 1149),
				(1149, 1116)
			}, 1.5f, 0f, 300, 8000, 30f, 225);
			string name = "黑曜石西瓜投手(260)";
			string description = "扔出黑曜石西瓜(冰瓜）攻击僵尸.\n\n<color=#3D1400>伤害: </color><color=#8B0000>300/0.5秒</color>\n\n<color=black>特点: </color><color=#8B0000>每30秒在植物前方生成一颗黑曜石种子。黑曜石种子会慢慢生长出新的黑曜石西瓜投手.</color>\n\n<color=#3D1400>词条buff: </color><color=#8B0000>种子加速：种子生产时间从30秒降低为10秒</color>\n\n<color=#3D1400>融合配方: </color><color=#8B0000>冰瓜+火瓜</color>\n\n<color=#3D1400>当赤焰在火瓜表皮跃动成星火，玄冰于冰瓜纹路中凝结成霜花——两种本应相斥的力量，在融合的刹那迸发出奇异的共鸣，生长的躯体流转着冰火的微光，像是大地用两种极端的温度，精心雕琢出的双生战士</color>\n\n<color=#3D1400>作者：梧萱梦汐X（复刻）</color>\n";
			CustomCore.AddPlantAlmanacStrings(260, name, description);
			Log.LogInfo("黑曜石西瓜植物BepInEx版本: 黑曜石西瓜投手植物注册成功");
		}
		else
		{
			Log.LogError("黑曜石西瓜植物BepInEx版本: 无法加载黑曜石西瓜投手预制体或预览");
		}
	}
}
