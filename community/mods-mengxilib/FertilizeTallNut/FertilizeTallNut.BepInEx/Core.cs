using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace FertilizeTallNut.BepInEx;

[BepInPlugin("FertilizeTallNut.BepInEx", "FertilizeTallNut", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantId = 5144;

	public const int TallNutId = 1027;

	public const int MaxHealth = 8000;

	public const int SunCost = 175;

	public const float CardCooldown = 40f;

	public const int DamagePerFertilizeDrop = 3000;

	public override void Load()
	{
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<FertilizeTallNutComponent>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "fertilizetallnut" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			Log.LogError("[FertilizeTallNut] 嵌入资源 fertilizetallnut 加载失败。");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("FertilizeTallNutPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("FertilizeTallNutPreview");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[FertilizeTallNut] 缺少 FertilizeTallNutPrefab 或 FertilizeTallNutPreview。");
			return;
		}
		List<(int, int)> fusions = new List<(int, int)>();
		CustomCore.RegisterCustomPlant<WallNut, FertilizeTallNutComponent>(5144, asset, asset2, fusions, 0f, 0f, 0, 8000, 40f, 175);
		if (!CustomCore.TypeMgrExtra.IsNut.Contains((PlantType)5144))
		{
			CustomCore.TypeMgrExtra.IsNut.Add((PlantType)5144);
		}
		if (!CustomCore.TypeMgrExtra.IsTallNut.Contains((PlantType)5144))
		{
			CustomCore.TypeMgrExtra.IsTallNut.Add((PlantType)5144);
		}
		CustomCore.RegisterCustomUseFertilizeOnPlantEvent((PlantType)1027, (Action<Plant>)FertilizeTallNutFertilizeHandler.OnFertilizeOnTallNutSlot);
		CustomCore.AddPlantAlmanacStrings(5144, "肥料高坚果", "作者：梧萱梦汐X\n\n<color=#3D1400>韧性：</color><color=red>8000</color>\n<color=#3D1400>价格：</color><color=red>175</color>\u3000<color=#3D1400>冷却：</color><color=red>40秒</color>\n\n<color=#3D1400>融合：</color><color=red>对高坚果使用肥料</color>\n\n<color=#3D1400>特点：</color>\n<color=red>①每累计受到3000伤害，在自身位置掉落一包肥料</color>\n<color=red>②死亡时，以自身为中心3×3范围内的植物生命值回满</color>");
		Log.LogInfo("[FertilizeTallNut] 插件加载完成。");
	}
}
