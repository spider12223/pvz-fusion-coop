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

namespace PeaShooterPot.BepInEx;

[BepInPlugin("PeaShooterPot.BepInEx", "PeaShooterPot", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantID = 5108;

	public static ManualLogSource Logger { get; private set; }

	public override void Load()
	{
		try
		{
			Logger = Log;
			Log.LogInfo("[PeaShooterPot] 开始加载插件...");
			new HarmonyLib.Harmony("PeaShooterPot.BepInEx").PatchAll(System.Reflection.Assembly.GetExecutingAssembly());
			ClassInjector.RegisterTypeInIl2Cpp<PeaShooterPotComponent>();
			RegisterCustomPlant();
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(31, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[PeaShooterPot] 加载完成，PlantID = ");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(5108);
			}
			log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		}
		catch (Exception ex)
		{
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(25, 2, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[PeaShooterPot] 插件加载失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("\n");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.StackTrace);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler);
			throw;
		}
	}

	private void RegisterCustomPlant()
	{
		try
		{
			AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "peashooterpot" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
			if (assetBundle == null)
			{
				Log.LogError("[PeaShooterPot] 无法加载 AssetBundle 'peashooterpot'");
				return;
			}
			GameObject asset = assetBundle.GetAsset<GameObject>("PeaShooterPotPrefab");
			GameObject asset2 = assetBundle.GetAsset<GameObject>("PeaShooterPotPreview");
			if (asset == null || asset2 == null)
			{
				Log.LogError("[PeaShooterPot] 无法从 AssetBundle 中找到 PeaShooterPotPrefab / PeaShooterPotPreview");
				return;
			}
			CustomCore.RegisterCustomPlant<PeaPumpkin, PeaShooterPotComponent>(5108, asset, asset2, new List<(int, int)>(), 1.5f, 0f, 20, 300, 7.5f, 125);
			try
			{
				CustomCore.RegisterCustomCardToColorfulCards((PlantType)5108);
			}
			catch (Exception ex)
			{
				ManualLogSource log = Log;
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(28, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[PeaShooterPot] 注册彩卡失败（可忽略）：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
			CustomCore.AddPlantAlmanacStrings(5108, "豌豆藤蔓", "<color=#3D1400>作者：</color><color=red>梧萱梦汐X、碧蓝天空</color>\n<color=#3D1400>特点：</color>\n<color=red>① 低矮底座植物。</color>\n<color=red>② 若上方格子存在射手类植物，则协同发射上方植物的对应子弹。</color>\n<color=red>③ 触发上方植物子弹时，使上方植物的攻击力翻倍（自身攻击力不会翻倍）。</color>");
		}
		catch (Exception ex2)
		{
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(25, 2, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[PeaShooterPot] 注册植物失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex2.Message);
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("\n");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex2.StackTrace);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler);
			throw;
		}
	}
}
