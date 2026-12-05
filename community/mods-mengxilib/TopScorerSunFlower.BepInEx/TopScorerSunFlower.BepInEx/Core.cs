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

namespace TopScorerSunFlower.BepInEx;

[BepInPlugin("topscorersunflower.bepinex", "TopScorerSunFlower", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantId = 5180;

	public const int MaxHealth = 300;

	public const int SunCost = 500;

	public const float CardCooldown = 20f;

	public const float ProduceMediumSunIntervalSeconds = 5f;

	public const int MediumSunItemType = 1;

	public const float ProduceIntervalReducePerStack = 0.1f;

	public const float CritChancePerStack = 0.1f;

	public const float CritDamageBonusPerStack = 0.5f;

	public const float MinProduceInterval = 0.5f;

	public static ManualLogSource PluginLogger { get; private set; }

	public override void Load()
	{
		PluginLogger = Log;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<TopScorerSunFlowerComponent>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "topscorersunflower" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			Log.LogError("[TopScorerSunFlower] 无法加载内嵌 AssetBundle：topscorersunflower");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("TopScorerSunflowerPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("TopScorerSunflowerPreview");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[TopScorerSunFlower] Bundle 需含 TopScorerSunflowerPrefab、TopScorerSunflowerPreview");
			return;
		}
		List<(int, int)> fusions = new List<(int, int)>();
		CustomCore.RegisterCustomPlant<SunFlower, TopScorerSunFlowerComponent>(5180, asset, asset2, fusions, 0f, 0f, 0, 300, 20f, 500);
		CustomCore.RegisterCustomCardToColorfulCards((PlantType)5180);
		CustomCore.AddPlantAlmanacStrings(5180, $"状元葵({5180})", "<color=#3D1400>作者：</color><color=red>梧萱梦汐X</color>\n\n<color=#3D1400>价格：</color><color=red>500</color>\n<color=#3D1400>韧性：</color><color=red>300</color>\n<color=#3D1400>冷却：</color><color=red>20 秒</color>\n<color=#3D1400>特点：</color><color=red>彩卡。每 5 秒生产 1 枚大型阳光。每一株状元葵为场上植物赋予 [锦绣前程] 增益：场上每存在 1 株状元葵：产光类植物生产间隔 −10%；全场植物攻击额外获得 10% 暴击率与 50% 暴击伤害（均可叠加）。</color>");
		ManualLogSource log = Log;
		bool isEnabled = true;
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(33, 1, ref isEnabled);
		if (isEnabled)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[TopScorerSunFlower] 已加载，PlantId=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(5180);
		}
		log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
	}
}
