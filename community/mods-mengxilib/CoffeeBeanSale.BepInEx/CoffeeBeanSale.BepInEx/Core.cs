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

namespace CoffeeBeanSale.BepInEx;

[BepInPlugin("coffeebeansale.bepinex", "CoffeeBeanSale", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantId = 5147;

	public const int SunCost = 150;

	public const float CardCooldown = 50f;

	public const float PlantLingerSeconds = 2f;

	public const int SunDiscountPerSale = 50;

	public const float CdReductionSeconds = 10f;

	public const float PrefabRootScaleMultiplier = 1f;

	public static ManualLogSource PluginLogger { get; private set; }

	public override void Load()
	{
		PluginLogger = Log;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<CoffeeBeanSaleBehaviour>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "coffeebeansale" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			Log.LogError("[CoffeeBeanSale] 无法加载内嵌 AssetBundle：coffeebeansale");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("CoffeebeanSalePrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("CoffeebeanSalePreview");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[CoffeeBeanSale] AssetBundle 中需包含 CoffeebeanSalePrefab、CoffeebeanSalePreview");
			return;
		}
		MulRootScale(asset, 1f);
		MulRootScale(asset2, 1f);
		List<(int, int)> fusions = new List<(int, int)>();
		CustomCore.RegisterCustomPlant<IceBean, CoffeeBeanSaleBehaviour>(5147, asset, asset2, fusions, 0f, 0f, 0, 300, 50f, 150);
		CustomCore.RegisterCustomCardToColorfulCards((PlantType)5147);
		if (!CustomCore.TypeMgrExtra.FlyingPlants.Contains((PlantType)5147))
		{
			CustomCore.TypeMgrExtra.FlyingPlants.Add((PlantType)5147);
		}
		CustomCore.AddPlantAlmanacStrings(5147, "促销豆", "<color=#3D1400>作者：</color><color=red>梧萱梦汐X</color>\n\n<color=#3D1400>阳光：</color><color=red>" + 150 + "</color>\n<color=#3D1400>卡槽冷却：</color><color=red>50 秒</color>\n\n<color=#3D1400>特点：</color><color=red>彩卡，悬浮植物。种植后约 2 秒消失；使本格内一株尚未被促销过的其他植物在本局对应植物卡的阳光消耗 -" + 50 + "、卡槽冷却 -" + 10 + " 秒。</color>");
		ManualLogSource log = Log;
		bool isEnabled = true;
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(29, 1, ref isEnabled);
		if (isEnabled)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[CoffeeBeanSale] 已加载，PlantID=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(5147);
		}
		log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
	}

	private static void MulRootScale(GameObject go, float factor)
	{
		go.transform.localScale *= factor;
	}
}
