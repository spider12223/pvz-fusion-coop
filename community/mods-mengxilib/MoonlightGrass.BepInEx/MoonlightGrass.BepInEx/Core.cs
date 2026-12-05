using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using Il2CppInterop.Runtime.Injection;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace MoonlightGrass.BepInEx;

public static class Core
{
	public const int MoonlightGrassId = 5177;

	public const int MoonlightId = 5178;

	public const int MaxHealth = 300;

	public const int SunCost = 50;

	public const float CardCooldown = 7.5f;

	public const float ProduceCardIntervalSeconds = 30f;

	public const string AnimatorProduceTriggerName = "produce";

	public const float MoonlightLingerSeconds = 2f;

	public const float MoonlightGrassVisualScale = 1.32f;

	public const float MoonlightVisualScale = 0.68f;

	public const float SkillCooldownAccelerateRatio = 0.5f;

	public const float AttackSpeedBuffSeconds = 60f;

	public const float AttackSpeedBoostRatio = 0.5f;

	public const float SkillCooldownBuffSeconds = 60f;

	public const float SkillCooldownRecoverBoostPerSecond = 0.5f;

	public static Vector3 GrassBundleRootScale { get; private set; } = Vector3.one;

	public static Vector3 MoonBundleRootScale { get; private set; } = Vector3.one;

	public static float AttackSpeedMultiplier => 1.5f;

	public static ManualLogSource PluginLogger { get; private set; }

	public static void Register(BasePlugin host)
	{
		ManualLogSource manualLogSource = (PluginLogger = host.Log);
		ClassInjector.RegisterTypeInIl2Cpp<MoonlightGrassComponent>();
		ClassInjector.RegisterTypeInIl2Cpp<MoonlightComponent>();
		ClassInjector.RegisterTypeInIl2Cpp<MoonlightAttackSpeedBuffState>();
		ClassInjector.RegisterTypeInIl2Cpp<MoonlightSkillCooldownBuffState>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "moonlightgrass" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			manualLogSource.LogError("[月光草] 无法加载内嵌 AssetBundle：moonlightgrass");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("MoonlightGrassPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("MoonlightGrassPreview");
		GameObject asset3 = assetBundle.GetAsset<GameObject>("MoonlightPrefab");
		GameObject asset4 = assetBundle.GetAsset<GameObject>("MoonlightPreview");
		if (asset == null || asset2 == null || asset3 == null || asset4 == null)
		{
			manualLogSource.LogError("[月光草] Bundle 需含 MoonlightGrassPrefab/Preview、MoonlightPrefab/Preview");
			return;
		}
		GrassBundleRootScale = asset.transform.localScale;
		MoonBundleRootScale = asset3.transform.localScale;
		MulRootScale(asset, 1.32f);
		MulRootScale(asset2, 1.32f);
		MulRootScale(asset3, 0.68f);
		MulRootScale(asset4, 0.68f);
		List<(int, int)> fusions = new List<(int, int)>();
		CustomCore.RegisterCustomPlant<SunFlower, MoonlightGrassComponent>(5177, asset, asset2, fusions, 0f, 0f, 0, 300, 7.5f, 50);
		CustomCore.RegisterCustomPlant<IceBean, MoonlightComponent>(5178, asset3, asset4, fusions, 0f, 0f, 0, 300, 7.5f, 0);
		CustomCore.RegisterCustomCardToColorfulCards((PlantType)5177);
		try
		{
			if (!CustomCore.TypeMgrExtra.FlyingPlants.Contains((PlantType)5178))
			{
				CustomCore.TypeMgrExtra.FlyingPlants.Add((PlantType)5178);
			}
		}
		catch (Exception ex)
		{
			manualLogSource.LogWarning("[月光草] 特性标记 FlyingPlants 注册失败：" + ex.Message);
		}
		CustomCore.AddPlantAlmanacStrings(5177, $"月光草({5177})", "月光草\n\n<color=#3D1400>价格：</color><color=red>50</color>\n<color=#3D1400>韧性：</color><color=red>300</color>\n<color=#3D1400>冷却：</color><color=red>7.5 秒</color>\n<color=#3D1400>特点：</color><color=red>彩卡。每 30 秒生产月光。</color>");
		CustomCore.AddPlantAlmanacStrings(5178, $"月光({5178})", "月光\n\n<color=#3D1400>特点：</color><color=red>可叠种在其它植物上。若目标有技能则剩余冷却削减 50%；无技能则每层叠月光再提升 50% 攻速，持续 60 秒。</color>");
		bool isEnabled = true;
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(27, 2, ref isEnabled);
		if (isEnabled)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[月光草] 已注册，Grass=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(5177);
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral(" Moonlight=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(5178);
		}
		manualLogSource.LogInfo(bepInExInfoLogInterpolatedStringHandler);
	}

	private static void MulRootScale(GameObject go, float factor)
	{
		if (!(go == null) && !(factor <= 0f))
		{
			go.transform.localScale *= factor;
		}
	}
}
