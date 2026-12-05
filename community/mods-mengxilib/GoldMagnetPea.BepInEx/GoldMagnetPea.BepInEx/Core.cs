using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using BepInEx;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace GoldMagnetPea.BepInEx;

[BepInPlugin("goldmagnetpea.bepinex", "GoldMagnetPea", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantId = 5167;

	public const int FusionGoldMagnetId = 1150;

	public const int FusionThreePeaterId = 14;

	public const int MaxHealth = 1000;

	public const int SunCost = 200;

	public const float CardCooldown = 7.5f;

	public const int AttackDamage = 200;

	public const float AttackIntervalSeconds = 1.5f;

	public const float DropIntervalSeconds = 5f;

	public static readonly BulletType BulletTypeId = (BulletType)99;

	public const int ArmoredDamageMultiplier = 10;

	public const int ArmoredBulletDamage = 2000;

	public const float ArmoredHpDamageRatio = 0.8f;

	public const string AnimatorShootTriggerName = "shoot";

	public static ManualLogSource PluginLogger { get; private set; }

	public override void Load()
	{
		PluginLogger = Log;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<GoldMagnetPeaBehaviour>();
		ClassInjector.RegisterTypeInIl2Cpp<GoldMagnetPeaAnimBridge>();
		ClassInjector.RegisterTypeInIl2Cpp<GoldMagnetPeaBulletTag>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "goldmagnetpea" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			assetBundle = TryLoadBundleFromFile();
		}
		if (assetBundle == null)
		{
			Log.LogError("[GoldMagnetPea] 无法加载 AssetBundle：goldmagnetpea");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("GoldMagnetPeaPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("GoldMagnetPeaPreview");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[GoldMagnetPea] AssetBundle 中需包含 GoldMagnetPeaPrefab、GoldMagnetPeaPreview");
			return;
		}
		List<(int, int)> fusions = new List<(int, int)>
		{
			(1150, 14),
			(14, 1150)
		};
		CustomCore.RegisterCustomPlant<PeaShooter, GoldMagnetPeaBehaviour>(5167, asset, asset2, fusions, 1.5f, 0f, 200, 1000, 7.5f, 200);
		CustomCore.AddPlantAlmanacStrings(5167, "吸金磁射手", "<color=#3D1400>作者：</color><color=red>梧萱梦汐X</color>\n<color=#3D1400>韧性：</color><color=red>1000</color>\n<color=#3D1400>阳光：</color><color=red>200</color>\n<color=#3D1400>卡槽冷却：</color><color=red>7.5 秒</color>\n<color=#3D1400>伤害：</color><color=red>200</color>\n<color=#3D1400>融合配方：</color><color=red>吸金磁 + 三线射手</color>\n\n<color=#3D1400>特点：</color><color=red>每 5 秒掉落 1 个大阳光与 1 颗钻石；\n每次攻击从炮口发射 3 发金币弹；\n对拥有一类或二类防具的僵尸造成 10 倍特攻伤害，并额外造成其当前防具总血量 80% 的伤害；\n攻速慢。</color>");
		ManualLogSource log = Log;
		bool isEnabled = true;
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(28, 1, ref isEnabled);
		if (isEnabled)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[GoldMagnetPea] 已加载 PlantID=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(5167);
		}
		log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
	}

	private static AssetBundle TryLoadBundleFromFile()
	{
		try
		{
			string path = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) ?? string.Empty;
			string[] array = new string[2]
			{
				Path.Combine(path, "goldmagnetpea"),
				Path.Combine(path, "goldmagnetpea.unity3d")
			};
			foreach (string text in array)
			{
				if (!File.Exists(text))
				{
					continue;
				}
				ManualLogSource pluginLogger = PluginLogger;
				if (pluginLogger != null)
				{
					bool isEnabled = true;
					BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(35, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[GoldMagnetPea] 从文件加载 AssetBundle: ");
						bepInExInfoLogInterpolatedStringHandler.AppendFormatted(text);
					}
					pluginLogger.LogInfo(bepInExInfoLogInterpolatedStringHandler);
				}
				AssetBundle assetBundle = AssetBundle.LoadFromFile(text);
				if (assetBundle != null)
				{
					return assetBundle;
				}
			}
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger2 = PluginLogger;
			if (pluginLogger2 != null)
			{
				bool isEnabled2 = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(36, 1, ref isEnabled2);
				if (isEnabled2)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[GoldMagnetPea] 文件加载 AssetBundle 失败：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger2.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
		return null;
	}

	static Core()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
	}
}
