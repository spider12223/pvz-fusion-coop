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

namespace GiftMachine.BepInEx;

[BepInPlugin("GiftMachine.BepInEx", "GiftMachine", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantId = 5146;

	public const int SurpriseGoldPotPlantId = 220;

	public const int SurpriseGiftBoxPlantId = 256;

	public const int ImitaterCardPlantId = 245;

	public const int MaxHealth = 8000;

	public const int DamageCapPerHit = 1000;

	public const int SunCost = 250;

	public const float CardCooldown = 30f;

	public const float GiftCycleSeconds = 25f;

	public const float LotteryDelayAfterGiftSeconds = 7f;

	public const string AnimatorGiftTriggerName = "gift";

	public const int LootGiantSunItemTypeInt = 1;

	public const float InstanceVisualScale = 0.5f;

	public const float InstanceRootTiltZDegrees = 9f;

	public static Vector3 BundlePrefabRootLocalScale { get; internal set; } = Vector3.one;

	public static Vector3 BundlePreviewRootLocalScale { get; internal set; } = Vector3.one;

	public static void ApplyInstanceRootTilt(Transform tr, Rigidbody2D rb)
	{
		if (!(tr == null))
		{
			tr.localEulerAngles = new Vector3(0f, 0f, 9f);
			if (rb != null)
			{
				rb.rotation = 9f;
			}
		}
	}

	public override void Load()
	{
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<GiftMachineComponent>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "giftmachine" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			Log.LogError("[GiftMachine] 嵌入资源 giftmachine 加载失败。请将 AssetBundle 放入本目录并命名为 giftmachine（无扩展名），与 CatPot 的 catpot 用法相同。");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("GiftMachinePrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("GiftMachinePreview");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[GiftMachine] Bundle 中缺少 GiftMachinePrefab 或 GiftMachinePreview。");
			return;
		}
		BundlePrefabRootLocalScale = asset.transform.localScale;
		BundlePreviewRootLocalScale = asset2.transform.localScale;
		List<(int, int)> fusions = new List<(int, int)>
		{
			(220, 256),
			(256, 220)
		};
		CustomCore.RegisterCustomPlant<SunFlower, GiftMachineComponent>(5146, asset, asset2, fusions, 0f, 0f, 0, 8000, 30f, 250);
		if (!CustomCore.TypeMgrExtra.IsNut.Contains((PlantType)5146))
		{
			CustomCore.TypeMgrExtra.IsNut.Add((PlantType)5146);
		}
		if (!CustomCore.TypeMgrExtra.IsTallNut.Contains((PlantType)5146))
		{
			CustomCore.TypeMgrExtra.IsTallNut.Add((PlantType)5146);
		}
		if (!CustomCore.TypeMgrExtra.UncrashablePlants.Contains((PlantType)5146))
		{
			CustomCore.TypeMgrExtra.UncrashablePlants.Add((PlantType)5146);
		}
		try
		{
			CustomCore.RegisterCustomCardToColorfulCards((PlantType)5146);
			Log.LogInfo("[GiftMachine] 已注册为彩卡植物。");
		}
		catch (Exception ex)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(26, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[GiftMachine] 注册彩卡失败（可忽略）：");
				bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
		}
		CustomCore.AddPlantAlmanacStrings(5146, "礼盒机", "<color=#3D1400>作者：</color><color=red>梧萱梦汐X</color>\n\n<color=#3D1400>韧性：</color><color=red>8000</color>\n<color=#3D1400>价格：</color><color=red>250</color>\n<color=#3D1400>冷却：</color><color=red>30 秒</color>\n<color=#3D1400>融合：</color><color=red>惊喜黄金罐子（底座） + 惊喜礼盒</color>\n\n<color=#3D1400>特点：</color>\n<color=red>①彩卡，高坚果类，自身免疫碾压</color>\n<color=red>②单次受到伤害不超过 1000（限伤）</color>\n<color=red>③每 25 秒回满血并抽奖：</color>\n<color=red>50% 惊喜礼盒卡</color>\n<color=red>20% 惊喜黄金罐子卡</color>\n<color=red>20% 巨型阳光×8+钻石×8</color>\n<color=red>10% 模仿者卡</color>");
		Log.LogInfo("[GiftMachine] 插件加载完成。");
	}
}
