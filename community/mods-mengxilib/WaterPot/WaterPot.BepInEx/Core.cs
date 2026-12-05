using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using Il2CppInterop.Runtime.Injection;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace WaterPot.BepInEx;

public static class Core
{
	public const int PlantID = 2012;

	private const int PLANT_TOUGHNESS = 300;

	private const float PLANT_COOLDOWN = 7.5f;

	private const int PLANT_SUN_COST = 25;

	public static void Register(BasePlugin host)
	{
		ManualLogSource log = host.Log;
		ClassInjector.RegisterTypeInIl2Cpp<WaterPotComponent>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "waterpot" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			log.LogError("[水盆] AssetBundle waterpot 加载失败");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("WaterPotPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("WaterPotPreview");
		if (asset == null || asset2 == null)
		{
			log.LogError("[水盆] AssetBundle 中缺少 WaterPotPrefab/WaterPotPreview");
			return;
		}
		CustomCore.RegisterCustomPlant<Plant, WaterPotComponent>(2012, asset, asset2, new List<(int, int)>(), 0f, 0f, 0, 300, 7.5f, 25);
		try
		{
			if (!CustomCore.TypeMgrExtra.IsPot.Contains((PlantType)2012))
			{
				CustomCore.TypeMgrExtra.IsPot.Add((PlantType)2012);
			}
		}
		catch (Exception ex)
		{
			log.LogWarning("[水盆] 特性标记 IsPot 注册失败：" + ex.Message);
		}
		CustomCore.RegisterCustomCardToColorfulCards((PlantType)2012);
		CustomCore.AddPlantAlmanacStrings(2012, "水盆", "水上植物的\"花盆\"基座。\n\n<color=#3D1400>作者：</color><color=red>梧萱梦汐X、红烧黛鱼</color>\n<color=#3D1400>韧性：</color><color=red>300</color>\n<color=#3D1400>消耗：</color><color=red>25</color>\n<color=#3D1400>冷却：</color><color=red>7.5秒</color>\n\n<color=green>【效果】</color>\n承载水生植物的花盆，可在陆地上为水生植物刷新水盆（冷却2秒）。");
		log.LogInfo("[水盆] 已注册，PlantID=" + 2012);
	}
}
