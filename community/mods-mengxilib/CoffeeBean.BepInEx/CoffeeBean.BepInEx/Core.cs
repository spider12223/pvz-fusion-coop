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

namespace CoffeeBean.BepInEx;

[BepInPlugin("coffeebean.bepinex", "CoffeeBean", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantId = 5142;

	public const int SunCost = 625;

	public const float PlantLingerSeconds = 1f;

	public const float PrefabRootScaleMultiplier = 0.5f;

	public static ManualLogSource PluginLogger { get; private set; }

	public override void Load()
	{
		PluginLogger = Log;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<CoffeeBeanBehaviour>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "coffeebean" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			Log.LogError("[CoffeeBean] 无法加载内嵌 AssetBundle：coffeebean");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("CoffeebeanPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("CoffeebeanPreview");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[CoffeeBean] AssetBundle 中需包含 CoffeebeanPrefab、CoffeebeanPreview");
			return;
		}
		MulRootScale(asset, 0.5f);
		MulRootScale(asset2, 0.5f);
		List<(int, int)> fusions = new List<(int, int)>();
		CustomCore.RegisterCustomPlant<IceBean, CoffeeBeanBehaviour>(5142, asset, asset2, fusions, 0f, 0f, 0, 300, 30f, 625);
		CustomCore.RegisterCustomCardToColorfulCards((PlantType)5142);
		if (!CustomCore.TypeMgrExtra.FlyingPlants.Contains((PlantType)5142))
		{
			CustomCore.TypeMgrExtra.FlyingPlants.Add((PlantType)5142);
		}
		CustomCore.AddPlantAlmanacStrings(5142, "咖啡豆", "<color=#3D1400>作者：</color><color=red>梧萱梦汐X</color>\n\n<color=#3D1400>阳光：</color><color=red>" + 625 + "</color>\n<color=#3D1400>卡槽冷却：</color><color=red>30 秒</color>\n<color=#3D1400>特点：</color><color=red>彩卡，悬浮植物。种植后 1 秒消失；使本格内其他植物的提升 1 级「植物等级」。</color>");
		ManualLogSource log = Log;
		bool isEnabled = true;
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(25, 1, ref isEnabled);
		if (isEnabled)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[CoffeeBean] 已加载，PlantID=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(5142);
		}
		log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
	}

	private static void MulRootScale(GameObject go, float factor)
	{
		go.transform.localScale *= factor;
	}
}
