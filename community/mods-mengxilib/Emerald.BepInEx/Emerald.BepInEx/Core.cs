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

namespace Emerald.BepInEx;

[BepInPlugin("Emerald.BepInEx", "Emerald", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantID = 5132;

	public const int MimicCardPlantId = 245;

	public static ManualLogSource Logger { get; private set; }

	public override void Load()
	{
		Logger = Log;
		Log.LogInfo("[Emerald] 加载中...");
		new HarmonyLib.Harmony("Emerald.BepInEx").PatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<EmeraldComponent>();
		RegisterPlant();
		ManualLogSource log = Log;
		bool isEnabled = true;
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(23, 1, ref isEnabled);
		if (isEnabled)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[Emerald] 加载完成，PlantID=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(5132);
		}
		log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
	}

	private void RegisterPlant()
	{
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "emerald" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			Log.LogError("[Emerald] 无法加载嵌入资源 AssetBundle：emerald");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("EmeraldPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("EmeraldPreview");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[Emerald] AssetBundle 中缺少 EmeraldPrefab / EmeraldPreview");
			return;
		}
		CustomCore.RegisterCustomPlant<Apple, EmeraldComponent>(5132, asset, asset2, new List<(int, int)>(), 0f, 0f, 0, 4000, 20f, 250);
		CustomCore.AddPlantAlmanacStrings(5132, "Emerald", "<color=#3D1400>Author: 梧萱梦汐X</color>\n<color=#955300>Cost:</color><color=red>250</color>\n<color=#955300>Cooldown:</color><color=red>20 s</color>\n<color=#955300>Toughness:</color><color=red>4000</color>\n\n<color=#3D1400>Traits:</color>\n<color=red>① Card plant;</color>\n<color=red>② Clicking costs 5000 sun and gives 2500 money;</color>\n<color=red>③ Using it costs 5000 money and gives 10000 sun, with no skill cooldown;</color>\n<color=#3D1400>-----</color>\n\n<color=red>④ Each click or money use stores 1 energy;</color>\n<color=red>⑤ Energy cap 100; each energy point adds +5% to the exchange bonus;</color>\n<color=red>⑥ At 100 energy, clears all energy and drops an Imitator card at its position;</color>\n<color=#3D1400>-----</color>\n\n<color=red>⑦ Immune to crushing. When damaged, first removes 1 energy; if not enough, takes 1000 money; if still not enough, takes 1000 sun; if all are insufficient, takes HP damage</color>");
		try
		{
			CustomCore.RegisterCustomCardToColorfulCards((PlantType)5132);
			Log.LogInfo("[Emerald] 已注册为彩卡植物。");
		}
		catch (Exception ex)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(22, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[Emerald] 注册彩卡失败（可忽略）：");
				bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
		}
	}
}
