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

namespace ZombiePeaShooter.BepInEx;

[BepInPlugin("zombiepeashooter.bepinex", "ZombiePeaShooter", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantId = 5169;

	public const int FusionPeaShooterId = 0;

	public const int FusionZombieBlindBoxId = 250;

	public const int MaxHealth = 300;

	public const int SunCost = 200;

	public const float CardCooldown = 7.5f;

	public const int AttackDamage = 100;

	public const float AttackIntervalSeconds = 1.5f;

	public static readonly BulletType ZombieHeadBulletType = (BulletType)6;

	public const int SummonZombieType = 100;

	public const int SummonZombieAttack = 1800;

	public const int SummonZombiePanelAttack = 4500;

	public const float SummonIntervalSeconds = 15f;

	public const string AnimatorShootTriggerName = "shoot";

	public static ManualLogSource PluginLogger { get; private set; }

	public override void Load()
	{
		PluginLogger = Log;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<ZombiePeaShooterBehaviour>();
		ClassInjector.RegisterTypeInIl2Cpp<ZombiePeaShooterAnimBridge>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "zombiepeashooter" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			assetBundle = TryLoadBundleFromFile();
		}
		if (assetBundle == null)
		{
			Log.LogError("[ZombiePeaShooter] 无法加载 AssetBundle：zombiepeashooter");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("ZombiePeaShooterPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("ZombiePeaShooterPreview");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[ZombiePeaShooter] AssetBundle 需包含 ZombiePeaShooterPrefab、ZombiePeaShooterPreview");
			return;
		}
		List<(int, int)> fusions = new List<(int, int)>
		{
			(0, 250),
			(250, 0)
		};
		CustomCore.RegisterCustomPlant<PeaShooter, ZombiePeaShooterBehaviour>(5169, asset, asset2, fusions, 1.5f, 0f, 100, 300, 7.5f, 200);
		try
		{
			CustomCore.TypeMgrExtra.IsFirePlant.Add((PlantType)5169);
		}
		catch
		{
		}
		CustomCore.AddPlantAlmanacStrings(5169, "僵尸射手", "<color=#3D1400>作者：</color><color=red>梧萱梦汐X</color>\n<color=#3D1400>韧性：</color><color=red>300</color>\n<color=#3D1400>阳光：</color><color=red>200</color>\n<color=#3D1400>卡槽冷却：</color><color=red>7.5 秒</color>\n<color=#3D1400>伤害：</color><color=red>100</color>\n<color=#3D1400>融合配方：</color><color=red>豌豆射手 + 僵尸盲盒</color>\n\n<color=#3D1400>特点：</color><color=red>免疫沉默；发射的僵尸头颅可击退僵尸并无限穿透；\n每 15 秒召唤一只攻击力 1800 的魅惑豌豆射手僵尸。</color>");
		ManualLogSource log = Log;
		bool isEnabled = true;
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(31, 1, ref isEnabled);
		if (isEnabled)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[ZombiePeaShooter] 已加载 PlantID=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(5169);
		}
		log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
	}

	private static AssetBundle TryLoadBundleFromFile()
	{
		try
		{
			string path = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) ?? string.Empty;
			string[] array = new string[3]
			{
				Path.Combine(path, "zombiepeashooter"),
				Path.Combine(path, "zombiepeashooter.unity3d"),
				"D:\\Web\\二创\\插件项目Code\\二创项目\\ZombiePeaShooter\\zombiepeashooter"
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
					BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(38, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[ZombiePeaShooter] 从文件加载 AssetBundle: ");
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
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(39, 1, ref isEnabled2);
				if (isEnabled2)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[ZombiePeaShooter] 文件加载 AssetBundle 失败：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger2.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
		return null;
	}

	static Core()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
	}
}
