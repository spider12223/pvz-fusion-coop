using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace UltimateJalapenoObsidianPotatoNut.BepInEx;

[BepInPlugin("UltimateJalapenoObsidianPotatoNut.BepInEx", "UltimateJalapenoObsidianPotatoNut", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantID = 5119;

	public const int UltimateJalapenoID = 977;

	public const int ObsidianPotatoMineID = 925;

	public const int UltimateObsidianTallNutID = 5111;

	public const int PotatoMineID = 4;

	public const int PlantToughness = 96000;

	public const int PotatoDamageBase = 500;

	public const int LowHealthShareThreshold = 3000;

	public const float TriggerCooldownSeconds = 1f;

	public static int Trait1ID = -1;

	public static int Trait2ID = -1;

	public override void Load()
	{
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<UltimateJalapenoObsidianPotatoNutComponent>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "ultimatejalapenoobsidianpotatonut" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			Log.LogError("[UltimateJalapenoObsidianPotatoNut] 资源包加载失败：ultimatejalapenoobsidianpotatonut");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("UltimateJalapenoObsidianPotatoNutPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("UltimateJalapenoObsidianPotatoNutPreview");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[UltimateJalapenoObsidianPotatoNut] 资源缺失：UltimateJalapenoObsidianPotatoNutPrefab / UltimateJalapenoObsidianPotatoNutPreview");
			return;
		}
		List<(int, int)> fusions = new List<(int, int)>
		{
			(977, 925),
			(925, 977),
			(5111, 4),
			(4, 5111)
		};
		CustomCore.RegisterCustomPlant<UltimateJalapeno, UltimateJalapenoObsidianPotatoNutComponent>(5119, asset, asset2, fusions, 0f, 0f, 0, 96000, 0f, 0);
		if (!CustomCore.TypeMgrExtra.IsNut.Contains((PlantType)5119))
		{
			CustomCore.TypeMgrExtra.IsNut.Add((PlantType)5119);
		}
		if (!CustomCore.TypeMgrExtra.IsFirePlant.Contains((PlantType)5119))
		{
			CustomCore.TypeMgrExtra.IsFirePlant.Add((PlantType)5119);
		}
		RegisterTraits();
		CustomCore.AddPlantAlmanacStrings(5119, "终极不朽黑曜石土豆雷", "终极不朽黑曜石土豆雷\n\n<color=#3D1400>作者：</color><color=red>梧萱梦汐X、究极聚爆压缩樱桃炸弹、肾蕨石Pterolithos</color>\n\n<color=#3D1400>韧性：</color><color=red>96000</color>\n<color=#3D1400>融合配方：</color><color=red>究极黑曜石辣椒菇 + 究级黑曜石土豆雷</color>\n\n<color=#3D1400>特点：</color>\n<color=purple>① 限伤100，免疫碾压并击退，获得一层充能。</color>绝对低矮植物，会阻挡矿工前进并击退，同时获得一层充能。\n\n<color=purple>② 每次受伤时获得一层充能。</color>每15秒消耗10层充能回复15000血量，直至血量回满为止。每总计受到超过500伤害，释放一次500伤害的土豆雷爆炸。\n\n<color=purple>③ 每有100只僵尸死亡，获得50层充能。</color>释放土豆地雷、受到寒冰菇、火爆辣椒、黑曜石辣椒菇效果时，分别获得3、3、8、16层充能，并消耗当前20%的充能对场上僵尸造成「充能×自身血量×1/200」的伤害，并在本格释放当前血量×1/10的土豆地雷爆炸效果。\n\n<color=purple>④ 场上每有植物将要死亡时，消耗该植物韧性/200层充能，使其回复至满血。</color>随后为全场植物回复50%韧性的血量；在自身处释放寒冰菇和火爆辣椒效果，同时释放消耗充能×土豆地雷伤害的土豆雷爆炸效果（1秒冷却）。\n\n<color=purple>⑤ 终极不朽黑曜石土豆雷受伤时会使其他终极不朽黑曜石土豆雷受到相同伤害。</color>当其血量降至3000以下后，伤害将由其余终极黑曜石不朽土豆雷共同分担，直至其血量大于3000后停止（仍可计算充能、减伤，再分担伤害）。\n\n<color=purple>⑥ 根深蒂固：</color>免疫挖掘，无法被在本格毁灭菇爆炸产生的坑洞代码杀。\n\n<color=#3D1400>词条一：烽火连营</color>\n<color=red>终极不朽黑曜石土豆雷均处在同一列时获得60%减伤（在一减与计算之后）</color>\n\n<color=#3D1400>词条二：铁马冰河</color>\n<color=red>终极黑曜石不朽土豆雷在受到碾压时会释放火爆辣椒与土豆雷效果</color>");
		Log.LogInfo("[UltimateJalapenoObsidianPotatoNut] 插件加载完成");
	}

	private void RegisterTraits()
	{
		try
		{
			Trait1ID = BuffCompat.RegisterCustomBuff("烽火连营：同列时获得60%减伤", (BuffType)2, () => true, 0, (PlantType)5119, 1, BuffBgType.Day, (ZombieType)(-1), 702001, (PlantType)(-1), addProbability: false);
			Trait2ID = BuffCompat.RegisterCustomBuff("铁马冰河：受碾压释放火爆辣椒与土豆雷", (BuffType)2, () => true, 0, (PlantType)5119, 1, BuffBgType.Day, (ZombieType)(-1), 702002, (PlantType)(-1), addProbability: false);
		}
		catch
		{
			Trait1ID = -1;
			Trait2ID = -1;
		}
	}
}
