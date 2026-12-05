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

namespace RedRainLotusAloes.BepInEx;

[BepInPlugin("custom.redrainlotusaloes", "RedRainLotusAloes", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantID = 4020;

	public static ManualLogSource LoggerInstance;

	public static GameObject RainPrefab;

	private const int PLANT_MAX_HEALTH = 300;

	private const float PLANT_COOLDOWN = 7.5f;

	private const int PLANT_SUN_COST = 400;

	public override void Load()
	{
		LoggerInstance = Log;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<RedRainLotusAloesComponent>();
		Assembly executingAssembly = System.Reflection.Assembly.GetExecutingAssembly();
		AssetBundle assetBundle;
		try
		{
			assetBundle = CustomCore.GetAssetBundle(executingAssembly, "redrainlotusaloes" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		}
		catch (Exception ex)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(48, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[RedRainLotusAloes] 资源包 redrainlotusaloes 加载失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log.LogError(bepInExErrorLogInterpolatedStringHandler);
			return;
		}
		if (assetBundle == null)
		{
			Log.LogError("[RedRainLotusAloes] 资源包 redrainlotusaloes 为空，请检查 EmbeddedResource 配置。");
			return;
		}
		GameObject gameObject = null;
		GameObject gameObject2 = null;
		GameObject gameObject3 = null;
		try
		{
			gameObject = assetBundle.GetAsset<GameObject>("RedRainLotusAloesPrefab");
			gameObject2 = assetBundle.GetAsset<GameObject>("RedRainLotusAloesPreview");
			gameObject3 = assetBundle.GetAsset<GameObject>("RainPrefab");
		}
		catch (Exception ex2)
		{
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler2 = new BepInExErrorLogInterpolatedStringHandler(38, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler2.AppendLiteral("[RedRainLotusAloes] 从资源包读取 Prefab 失败: ");
				bepInExErrorLogInterpolatedStringHandler2.AppendFormatted(ex2.Message);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler2);
			return;
		}
		if (gameObject == null || gameObject2 == null)
		{
			Log.LogError("[RedRainLotusAloes] 未找到 RedRainLotusAloesPrefab / RedRainLotusAloesPreview，请检查资源名。");
			return;
		}
		RainPrefab = gameObject3;
		if (RainPrefab == null)
		{
			Log.LogWarning("[RedRainLotusAloes] 未找到 RainPrefab，雨特效将不可用，请确认资源名为 RainPrefab。");
		}
		try
		{
			CustomCore.RegisterCustomPlant<LotusAloes, RedRainLotusAloesComponent>(4020, gameObject, gameObject2, new List<(int, int)>(), 0f, 0f, 0, 300, 7.5f, 400);
			CustomCore.RegisterCustomCardToColorfulCards((PlantType)4020);
			string name = $"究极血雨芦荟 ({4020})";
			string description = "究极血雨芦荟\n\n<color=#3D1400>作者：</color><color=red>梧萱梦汐X、铭师机制！</color>\n<color=#3D1400>韧性：</color><color=red>300</color>\n\n<color=green>【特性】</color>\n1. 为全场植物提供 <color=red>30%</color> 伤害加成，攻速提升至 <color=red>150%</color>（攻击间隔减半）。\n2. 每 <color=red>5</color> 秒为全场植物提供 <color=red>250</color> 点护盾，并按总护盾量为全场魅惑僵尸回复生命值。\n3. 场上生命值低于 50% 的植物伤害提升至 <color=red>50%</color> 加成。\n4. 代价：每秒对全场植物造成其最大生命值 <color=red>1%</color> 的真实伤害，其血量最低保留在 <color=red>1%</color>。";
			CustomCore.AddPlantAlmanacStrings(4020, name, description);
			Log.LogInfo("[RedRainLotusAloes] 究极血雨芦荟 注册完成。");
		}
		catch (Exception ex3)
		{
			ManualLogSource log3 = Log;
			bool isEnabled3 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler3 = new BepInExErrorLogInterpolatedStringHandler(28, 2, ref isEnabled3);
			if (isEnabled3)
			{
				bepInExErrorLogInterpolatedStringHandler3.AppendLiteral("[RedRainLotusAloes] 注册植物失败：");
				bepInExErrorLogInterpolatedStringHandler3.AppendFormatted(ex3.Message);
				bepInExErrorLogInterpolatedStringHandler3.AppendLiteral("\n");
				bepInExErrorLogInterpolatedStringHandler3.AppendFormatted(ex3.StackTrace);
			}
			log3.LogError(bepInExErrorLogInterpolatedStringHandler3);
		}
	}
}
