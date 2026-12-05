using Il2Cpp;
using MelonLoader;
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

namespace HolographicCard.BepInEx;

[BepInPlugin("holographiccard.bepinex", "HolographicCard", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantId = 5168;

	public const int BaseSunCost = 200;

	public const float CardCooldown = 100f;

	public const int MaxHealth = 300;

	public const int SunDiscountPerPlantOnField = 25;

	public const float CdReductionPerPlantOnField = 5f;

	public static ManualLogSource PluginLogger { get; private set; }

	public override void Load()
	{
		PluginLogger = Log;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<HolographicCardBehaviour>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "holographiccard" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			Log.LogError("[HolographicCard] 无法加载内嵌 AssetBundle：holographiccard");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("HolographicCardPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("HolographicCardPreview");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[HolographicCard] AssetBundle 中需包含 HolographicCardPrefab、HolographicCardPreview");
			return;
		}
		CustomCore.RegisterCustomPlant<SunFlower, HolographicCardBehaviour>(5168, asset, asset2, new List<(int, int)>(), 0f, 0f, 0, 300, 100f, 200);
		CustomCore.RegisterCustomCardToColorfulCards((PlantType)5168);
		CustomCore.AddPlantAlmanacStrings(5168, "全息卡牌投影", "<color=#3D1400>作者：</color><color=red>梧萱梦汐X</color>\n<color=#3D1400>阳光：</color><color=red>" + 200 + "（场上每多 1 株翻倍）</color>\n<color=#3D1400>卡槽冷却：</color><color=red>" + 100 + " 秒</color>\n<color=#3D1400>韧性：</color><color=red>" + 300 + "</color>\n\n<color=#3D1400>特点：</color><color=red>彩卡，无融合配方；无法被僵尸索敌。\n场上每存在 1 株本植物，卡槽上其他植物阳光 −" + 25 + "、冷却 −" + 5 + " 秒（自身除外）。</color>");
		ManualLogSource log = Log;
		bool isEnabled = true;
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(30, 1, ref isEnabled);
		if (isEnabled)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[HolographicCard] 已加载 PlantID=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(5168);
		}
		log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
	}
}
