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
using Il2CppInterop.Runtime.Injection;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace MowerPumpkin.BepInEx;

[BepInPlugin("mowerpumpkin.bepinex", "MowerPumpkin", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantId = 8001;

	public const int MaxHealth = 8000;

	public const int DamageLimit = 50;

	public const int IronHeal = 1000;

	public const float TransformSeconds = 60f;

	public const string AssetBundleName = "mowerpumpkin";

	private const string AlmanacText = "<color=#3D1400>作者：</color><color=red>梧萱梦汐X、橙源不是咸鱼</color>\n<color=#3D1400>韧性：</color><color=red>8000</color>\n<color=#3D1400>配方：</color><color=red>将任意能加入磁力链的南瓜壳类植物在其内部且不带有任何植物的情况下，在地图最左侧放置 60 秒，自动变成小推车保护壳</color>\n\n<color=#3D1400>特性：</color>\n<color=red>①限伤 50</color>\n<color=red>②防碾压</color>\n<color=red>③用手套移动时会带走本格内的植物（不包括飞行以及花盆、荷叶类植物）</color>\n<color=red>④自身无法接入磁力链</color>\n<color=red>⑤将僵尸铁器掉落物喂给其能够回复 1000 血量；死亡后重置本行小推车（如果本行没有小推车的话重新生成一辆）</color>\n<color=red>⑥为本格内的植物提供防碾压（与它同格的其它植物免疫碾压，碾压伤害由保护壳承担）</color>\n\n<color=#955300>宝开语：小推车保护壳看起来人畜无害，但最好祈祷他别突然动起来，因为他真的能把人创飞</color>";

	internal static ManualLogSource PluginLog { get; private set; }

	public override void Load()
	{
		PluginLog = Log;
		bool isEnabled = true;
		try
		{
			HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		}
		catch (Exception ex)
		{
			ManualLogSource log = Log;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(24, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[小推车保护壳] Harmony 补丁注册失败：");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log.LogError(bepInExErrorLogInterpolatedStringHandler);
			return;
		}
		try
		{
			ClassInjector.RegisterTypeInIl2Cpp<MowerPumpkinComponent>();
			ClassInjector.RegisterTypeInIl2Cpp<MowerPumpkinManager>();
		}
		catch (Exception ex2)
		{
			ManualLogSource log2 = Log;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(23, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[小推车保护壳] IL2CPP 组件注册失败：");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex2.Message);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler);
			return;
		}
		AssetBundle assetBundle;
		try
		{
			assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "mowerpumpkin" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		}
		catch (Exception ex3)
		{
			ManualLogSource log3 = Log;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(17, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[小推车保护壳] 资源包加载失败：");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex3.Message);
			}
			log3.LogError(bepInExErrorLogInterpolatedStringHandler);
			return;
		}
		if (assetBundle == null)
		{
			ManualLogSource log4 = Log;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(24, 0, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[小推车保护壳] 资源包加载失败：返回结果为空。");
			}
			log4.LogError(bepInExErrorLogInterpolatedStringHandler);
			return;
		}
		GameObject asset;
		GameObject asset2;
		try
		{
			asset = assetBundle.GetAsset<GameObject>("MowerPumpkinPrefab");
			asset2 = assetBundle.GetAsset<GameObject>("MowerPumpkinPreview");
		}
		catch (Exception ex4)
		{
			ManualLogSource log5 = Log;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(17, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[小推车保护壳] 读取预制体失败：");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex4.Message);
			}
			log5.LogError(bepInExErrorLogInterpolatedStringHandler);
			return;
		}
		if (asset == null || asset2 == null || asset.transform == null || asset2.transform == null)
		{
			Log.LogError("[小推车保护壳] 无法在 AssetBundle 中找到 MowerPumpkinPrefab/MowerPumpkinPreview，请确认资源名称。");
			return;
		}
		try
		{
			asset.tag = "Plant";
			asset2.tag = "Preview";
		}
		catch (Exception ex5)
		{
			ManualLogSource log6 = Log;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(18, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[小推车保护壳] 预制体初始化失败：");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex5.Message);
			}
			log6.LogError(bepInExErrorLogInterpolatedStringHandler);
			return;
		}
		try
		{
			CustomCore.RegisterCustomPlant<Pumpkin, MowerPumpkinComponent>(8001, asset, asset2, new List<(int, int)>(), 0f, 0f, 0, 8000, 0f, 0);
		}
		catch (Exception ex6)
		{
			ManualLogSource log7 = Log;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(16, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[小推车保护壳] 注册植物失败：");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex6.Message);
			}
			log7.LogError(bepInExErrorLogInterpolatedStringHandler);
			return;
		}
		TrySetup("设置南瓜类别失败", () =>
		{
			AddUnique(CustomCore.TypeMgrExtra.IsPumpkin, (PlantType)8001);
		});
		TrySetup("设置植物类别失败", () =>
		{
			AddUnique(CustomCore.TypeMgrExtra.IsNut, (PlantType)8001);
			AddUnique(CustomCore.TypeMgrExtra.IsTallNut, (PlantType)8001);
		});
		TrySetup("设置防碾压类别失败", () =>
		{
			AddUnique(CustomCore.TypeMgrExtra.UncrashablePlants, (PlantType)8001);
		});
		TrySetup("屏蔽磁力链类别失败", () =>
		{
			CustomCore.TypeMgrExtra.IsMagnetPlants.Remove((PlantType)8001);
			CustomCore.TypeMgrExtraSkin.IsMagnetPlants[(PlantType)8001] = 0;
		});
		TrySetup("注册铁器回血事件失败", () =>
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			BucketType[] array = (BucketType[])Enum.GetValues(typeof(BucketType));
			foreach (BucketType val in array)
			{
				if (!CustomCore.CustomUseItems.ContainsKey(((PlantType)8001, val)))
				{
					CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)8001, val, (Action<Plant>)((Plant plant) =>
					{
						MowerPumpkinUtil.HealFromIron(plant);
					}));
				}
			}
		});
		TrySetup("添加图鉴文本失败", () =>
		{
			CustomCore.AddPlantAlmanacStrings(8001, "小推车保护壳", "<color=#3D1400>作者：</color><color=red>梧萱梦汐X、橙源不是咸鱼</color>\n<color=#3D1400>韧性：</color><color=red>8000</color>\n<color=#3D1400>配方：</color><color=red>将任意能加入磁力链的南瓜壳类植物在其内部且不带有任何植物的情况下，在地图最左侧放置 60 秒，自动变成小推车保护壳</color>\n\n<color=#3D1400>特性：</color>\n<color=red>①限伤 50</color>\n<color=red>②防碾压</color>\n<color=red>③用手套移动时会带走本格内的植物（不包括飞行以及花盆、荷叶类植物）</color>\n<color=red>④自身无法接入磁力链</color>\n<color=red>⑤将僵尸铁器掉落物喂给其能够回复 1000 血量；死亡后重置本行小推车（如果本行没有小推车的话重新生成一辆）</color>\n<color=red>⑥为本格内的植物提供防碾压（与它同格的其它植物免疫碾压，碾压伤害由保护壳承担）</color>\n\n<color=#955300>宝开语：小推车保护壳看起来人畜无害，但最好祈祷他别突然动起来，因为他真的能把人创飞</color>");
		});
		ManualLogSource log8 = Log;
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(23, 1, ref isEnabled);
		if (isEnabled)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[小推车保护壳] 注册完成，PlantID=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(8001);
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("。");
		}
		log8.LogInfo(bepInExInfoLogInterpolatedStringHandler);
	}

	private static void AddUnique<T>(List<T> list, T value)
	{
		if (list != null && !list.Contains(value))
		{
			list.Add(value);
		}
	}

	private static void TrySetup(string what, Action action)
	{
		try
		{
			action();
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLog = PluginLog;
			if (pluginLog != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(10, 2, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[小推车保护壳] ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(what);
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("：");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLog.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}
}
