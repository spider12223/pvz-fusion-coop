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

namespace ReincarnateApple.BepInEx;

[BepInPlugin("ReincarnateApple.BepInEx", "ReincarnateApple", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantID = 5107;

	public static ManualLogSource Logger { get; private set; }

	public override void Load()
	{
		try
		{
			Logger = Log;
			Log.LogInfo("[ReincarnateApple] 开始加载插件...");
			new HarmonyLib.Harmony("ReincarnateApple.BepInEx").PatchAll(System.Reflection.Assembly.GetExecutingAssembly());
			ClassInjector.RegisterTypeInIl2Cpp<ReincarnateAppleComponent>();
			RegisterCustomPlant();
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(36, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[ReincarnateApple] 插件加载完成，PlantID = ");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(5107);
			}
			log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		}
		catch (Exception ex)
		{
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(28, 2, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[ReincarnateApple] 插件加载失败: ");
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
			AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "reincarnateapple" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
			if (assetBundle == null)
			{
				Log.LogError("[ReincarnateApple] 无法加载 AssetBundle 'reincarnateapple'");
				return;
			}
			GameObject asset = assetBundle.GetAsset<GameObject>("ReincarnateApplePrefab");
			GameObject asset2 = assetBundle.GetAsset<GameObject>("ReincarnateApplePreview");
			if (asset == null || asset2 == null)
			{
				Log.LogError("[ReincarnateApple] 无法从 AssetBundle 中找到 ReincarnateApplePrefab / ReincarnateApplePreview");
				return;
			}
			CustomCore.RegisterCustomPlant<Apple, ReincarnateAppleComponent>(5107, asset, asset2, new List<(int, int)>(), 0f, 0f, 0, 4000, 20f, 250);
			CustomCore.AddPlantAlmanacStrings(5107, "转生金苹果", "<color=#3D1400>作者：</color><color=red>梧萱梦汐X、铭师呀</color>\n<color=#3D1400>特点：</color>\n<color=red>① 使用 50000 金钱为本体储存 1 次“转生机会”，可叠加。</color>\n<color=red>② 关卡失败时，若场上任意转生金苹果仍有转生次数，则自动消耗 1 次，免除本次失败。</color>\n<color=red>③ 触发转生时，销毁秒杀场地左侧五列的所有非魅惑僵尸。</color>\n<color=red>④ 自身受到伤害时，转生次数重置为0。</color>\n<color=red>⑤ 彩卡，无融合配方。</color>");
			try
			{
				CustomCore.RegisterCustomCardToColorfulCards((PlantType)5107);
				Log.LogInfo("[ReincarnateApple] 已注册为彩卡植物。");
			}
			catch (Exception ex)
			{
				ManualLogSource log = Log;
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(31, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[ReincarnateApple] 注册彩卡失败（可忽略）：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
		catch (Exception ex2)
		{
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(28, 2, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[ReincarnateApple] 注册植物失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex2.Message);
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("\n");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex2.StackTrace);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler);
			throw;
		}
	}
}
