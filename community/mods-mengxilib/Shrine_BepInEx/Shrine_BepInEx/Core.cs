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

namespace Shrine_BepInEx;

[BepInPlugin("com.shrine.bepinex", "Shrine植物BepInEx版本", "1.0.0")]
public class Core : BasePlugin
{
	public static Core Instance { get; private set; }

	public ManualLogSource Logger { get; private set; }

	public override void Load()
	{
		Instance = this;
		Logger = Log;
		try
		{
			ClassInjector.RegisterTypeInIl2Cpp<ForceContinuousAttackPatches.SnowLotusEssenceComponent>();
			ClassInjector.RegisterTypeInIl2Cpp<ForceContinuousAttackPatches.TemporaryAttackSpeedBoost>();
			new HarmonyLib.Harmony("com.shrine.bepinex").PatchAll();
			LoadShrinePlant();
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Logger;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(27, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Shrine植物BepInEx版本: 插件加载失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			logger.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}

	private void LoadShrinePlant()
	{
		try
		{
			AssetBundle assetBundle = AssetBundle.LoadFromMemory(ShrineAssetBundle.GetAssetBundleData());
			if (assetBundle == null)
			{
				Logger.LogError("Shrine植物BepInEx版本: 无法从内存加载Shrine植物资源包");
				return;
			}
			GameObject gameObject = null;
			GameObject gameObject2 = null;
			foreach (UnityEngine.Object item in assetBundle.LoadAllAssets())
			{
				GameObject gameObject3 = item.TryCast<GameObject>();
				if (!(gameObject3 != null))
				{
					continue;
				}
				if (gameObject3.name == "ShrinePrefab")
				{
					gameObject = gameObject3.Cast<GameObject>();
					Shooter component = gameObject.GetComponent<Shooter>();
					if ((UnityEngine.Object)(object)component != null)
					{
						((Plant)component).thePlantType = (PlantType)820;
					}
				}
				else if (gameObject3.name == "ShrinePreview")
				{
					gameObject2 = gameObject3.Cast<GameObject>();
				}
			}
			if (gameObject != null && gameObject2 != null)
			{
				RegisterShrinePlant(gameObject, gameObject2);
			}
			else
			{
				Logger.LogError("Shrine植物BepInEx版本: 无法找到Shrine植物Prefab或Preview");
			}
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Logger;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(33, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Shrine植物BepInEx版本: 加载Shrine植物失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			logger.LogError(bepInExErrorLogInterpolatedStringHandler);
			ManualLogSource logger2 = Logger;
			bool isEnabled2 = true;
			bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(25, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Shrine植物BepInEx版本: 错误详情: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex);
			}
			logger2.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}

	private void RegisterShrinePlant(GameObject prefab, GameObject preview)
	{
		try
		{
			MethodInfo[] array = (from m in typeof(CustomCore).GetMethods(BindingFlags.Static | BindingFlags.Public)
				where m.Name == "RegisterCustomPlant"
				select m).ToArray();
			for (int num = 0; num < array.Length; num++)
			{
				_ = array[num];
			}
			MethodInfo methodInfo = null;
			array = (from m in typeof(CustomCore).GetMethods(BindingFlags.Static | BindingFlags.Public)
				where m.Name == "RegisterCustomPlant"
				select m).ToArray();
			foreach (MethodInfo methodInfo2 in array)
			{
				if (methodInfo2.IsGenericMethodDefinition && methodInfo2.GetGenericArguments().Length == 1)
				{
					methodInfo = methodInfo2;
					break;
				}
			}
			if (methodInfo != null)
			{
				try
				{
					MethodInfo methodInfo3 = methodInfo.MakeGenericMethod(typeof(Shooter));
					List<(int, int)> list = new List<(int, int)>
					{
						(1227, 11),
						(11, 1227)
					};
					methodInfo3.Invoke(null, new object[10] { 820, prefab, preview, list, 0.5f, 0f, 0, 1000, 30f, 725 });
				}
				catch (TargetInvocationException ex)
				{
					ManualLogSource logger = Logger;
					bool isEnabled = true;
					BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(51, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Shrine植物BepInEx版本: RegisterCustomPlant调用失败 - 内部异常: ");
						bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.InnerException?.Message);
					}
					logger.LogError(bepInExErrorLogInterpolatedStringHandler);
					ManualLogSource logger2 = Logger;
					bool isEnabled2 = true;
					bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(27, 1, ref isEnabled2);
					if (isEnabled2)
					{
						bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Shrine植物BepInEx版本: 内部异常类型: ");
						bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.InnerException?.GetType().Name);
					}
					logger2.LogError(bepInExErrorLogInterpolatedStringHandler);
					ManualLogSource logger3 = Logger;
					bool isEnabled3 = true;
					bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(27, 1, ref isEnabled3);
					if (isEnabled3)
					{
						bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Shrine植物BepInEx版本: 内部异常堆栈: ");
						bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.InnerException?.StackTrace);
					}
					logger3.LogError(bepInExErrorLogInterpolatedStringHandler);
				}
				catch (Exception ex2)
				{
					ManualLogSource logger4 = Logger;
					bool isEnabled4 = true;
					BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler2 = new BepInExErrorLogInterpolatedStringHandler(44, 1, ref isEnabled4);
					if (isEnabled4)
					{
						bepInExErrorLogInterpolatedStringHandler2.AppendLiteral("Shrine植物BepInEx版本: RegisterCustomPlant调用失败: ");
						bepInExErrorLogInterpolatedStringHandler2.AppendFormatted(ex2.Message);
					}
					logger4.LogError(bepInExErrorLogInterpolatedStringHandler2);
					ManualLogSource logger5 = Logger;
					bool isEnabled5 = true;
					bepInExErrorLogInterpolatedStringHandler2 = new BepInExErrorLogInterpolatedStringHandler(25, 1, ref isEnabled5);
					if (isEnabled5)
					{
						bepInExErrorLogInterpolatedStringHandler2.AppendLiteral("Shrine植物BepInEx版本: 异常类型: ");
						bepInExErrorLogInterpolatedStringHandler2.AppendFormatted(ex2.GetType().Name);
					}
					logger5.LogError(bepInExErrorLogInterpolatedStringHandler2);
					ManualLogSource logger6 = Logger;
					bool isEnabled6 = true;
					bepInExErrorLogInterpolatedStringHandler2 = new BepInExErrorLogInterpolatedStringHandler(25, 1, ref isEnabled6);
					if (isEnabled6)
					{
						bepInExErrorLogInterpolatedStringHandler2.AppendLiteral("Shrine植物BepInEx版本: 异常堆栈: ");
						bepInExErrorLogInterpolatedStringHandler2.AppendFormatted(ex2.StackTrace);
					}
					logger6.LogError(bepInExErrorLogInterpolatedStringHandler2);
				}
			}
			else
			{
				Logger.LogError("Shrine植物BepInEx版本: 无法找到合适的RegisterCustomPlant方法");
			}
			string description = "<color=#3D1400>作者：梧萱梦汐X（复刻）</color>\n\n<color=#3D1400>特点：</color>\n<color=#0000FF>1.出场可存在10秒</color>\n<color=#0000FF>2.存在期间，大幅提高全场植物攻速</color>\n\n<color=#905000>融合配方：</color><color=#FF0000>芦荟医师+毁灭菇</color>";
			CustomCore.AddPlantAlmanacStrings(820, "禁忌毁荟(820)", description);
		}
		catch (Exception ex3)
		{
			ManualLogSource logger7 = Logger;
			bool isEnabled7 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler3 = new BepInExErrorLogInterpolatedStringHandler(33, 1, ref isEnabled7);
			if (isEnabled7)
			{
				bepInExErrorLogInterpolatedStringHandler3.AppendLiteral("Shrine植物BepInEx版本: 注册Shrine植物失败: ");
				bepInExErrorLogInterpolatedStringHandler3.AppendFormatted(ex3.Message);
			}
			logger7.LogError(bepInExErrorLogInterpolatedStringHandler3);
		}
	}
}
