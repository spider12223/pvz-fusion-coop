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

namespace JungleBamboo.BepInEx;

public static class Core
{
	public const int PlantID = 5118;

	public const int PlantToughness = 6000;

	public const float PlantCooldownSeconds = 30f;

	public const int PlantSunCost = 125;

	public const int HealAmount = 500;

	public const float HealIntervalSeconds = 10f;

	public const float RegrowDelaySeconds = 30f;

	public const float RegrowChance = 0.2f;

	public const int RegrowMaxHealth = 2000;

	public static void Register(BasePlugin host)
	{
		ManualLogSource log = host.Log;
		ClassInjector.RegisterTypeInIl2Cpp<JungleBambooComponent>();
		ClassInjector.RegisterTypeInIl2Cpp<DelayRunner>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "junglebamboo" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			log.LogError("[丛林竹] AssetBundle junglebamboo 加载失败（嵌入资源名不匹配？）");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("JungleBambooPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("JungleBambooPreview");
		if (asset == null || asset2 == null)
		{
			log.LogError("[丛林竹] AssetBundle 中缺少 JungleBambooPrefab/JungleBambooPreview");
			return;
		}
		asset.tag = "Plant";
		asset2.tag = "Preview";
		asset.transform.localScale = new Vector3(0.35f, 0.35f, 0.35f);
		asset2.transform.localScale = new Vector3(0.35f, 0.35f, 0.35f);
		List<(int, int)> fusions = new List<(int, int)>();
		CustomCore.RegisterCustomPlant<Plant, JungleBambooComponent>(5118, asset, asset2, fusions, 0f, 0f, 0, 6000, 30f, 125);
		try
		{
			CustomCore.RegisterCustomCardToColorfulCards((PlantType)5118);
		}
		catch (Exception ex)
		{
			log.LogWarning("[丛林竹] 注册彩卡失败：" + ex.Message);
		}
		TryAddTypeFlag(() => CustomCore.TypeMgrExtra.IsWaterPlant, (PlantType)5118, log, "IsWaterPlant");
		TryAddTypeFlag(() => CustomCore.TypeMgrExtra.IsNut, (PlantType)5118, log, "IsNut");
		TryAddTypeFlag(() => CustomCore.TypeMgrExtra.IsTallNut, (PlantType)5118, log, "IsTallNut");
		CustomCore.AddPlantAlmanacStrings(5118, "丛林竹", "水生高大植物\n\n<color=#3D1400>作者：</color><color=red>梧萱梦汐X、橙源是咸鱼</color>\n<color=#3D1400>价格：</color><color=red>125</color>\n<color=#3D1400>冷却：</color><color=red>30s</color>\n<color=#3D1400>韧性：</color><color=red>6000</color>\n\n<color=#3D1400>特性：</color><color=red>水生，高大植物，每10秒回复500韧性，自身死亡30秒后有20%概率在本格重新生长一株2000韧性的丛林竹（仅一次）</color>\n\n<color=#3D1400>宝开语</color>：远古时期的丛林竹曾经为了躲避某种黑白相间的恐怖生物，从而躲进了水里，慢慢的就演化成了如今的模样");
		log.LogInfo("[丛林竹] 已注册，PlantID=" + 5118);
	}

	private static void TryAddTypeFlag(Func<List<PlantType>> getter, PlantType pt, ManualLogSource log, string name)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			List<PlantType> list = getter();
			if (list != null && !list.Contains(pt))
			{
				list.Add(pt);
			}
		}
		catch (Exception ex)
		{
			log.LogWarning("[丛林竹] 特性标记 " + name + " 注册失败：" + ex.Message);
		}
	}
}
