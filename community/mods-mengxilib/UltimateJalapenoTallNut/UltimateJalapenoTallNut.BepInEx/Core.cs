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

namespace UltimateJalapenoTallNut.BepInEx;

[BepInPlugin("UltimateJalapenoTallNut.BepInEx", "UltimateJalapenoTallNut", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantID = 5111;

	public const int UltimateJalapenoID = 977;

	public const int ObsidianTallNutID = 913;

	public const int TallNutID = 1027;

	public const int UltimateObsidianPotatoNutID = 5119;

	public const int PLANT_TOUGHNESS = 96000;

	private const float PLANT_COOLDOWN = 0f;

	private const int PLANT_SUN_COST = 0;

	public static int Trait1ID = -1;

	public static int Trait2ID = -1;

	internal static BasePlugin Instance;

	public override void Load()
	{
		Instance = this;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<UltimateJalapenoTallNutComponent>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "ultimatejalapenotallnut" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			Log.LogError("[UltimateJalapenoTallNut] 资源包 ultimatejalapenotallnut 加载失败——请确认已正确配置 EmbeddedResource。");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("UltimateJalapenoTallNutPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("UltimateJalapenoTallNutPreview");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[UltimateJalapenoTallNut] 无法从 assetbundle 读取 UltimateJalapenoTallNutPrefab/UltimateJalapenoTallNutPreview，请检查资源名称。");
			return;
		}
		List<(int, int)> fusions = new List<(int, int)>
		{
			(977, 913),
			(913, 977),
			(5119, 1027),
			(1027, 5119)
		};
		CustomCore.RegisterCustomPlant<UltimateJalapeno, UltimateJalapenoTallNutComponent>(5111, asset, asset2, fusions, 0f, 0f, 0, 96000, 0f, 0);
		if (!CustomCore.TypeMgrExtra.IsNut.Contains((PlantType)5111))
		{
			CustomCore.TypeMgrExtra.IsNut.Add((PlantType)5111);
		}
		if (!CustomCore.TypeMgrExtra.IsFirePlant.Contains((PlantType)5111))
		{
			CustomCore.TypeMgrExtra.IsFirePlant.Add((PlantType)5111);
		}
		if (!CustomCore.TypeMgrExtra.IsTallNut.Contains((PlantType)5111))
		{
			CustomCore.TypeMgrExtra.IsTallNut.Add((PlantType)5111);
		}
		string name = "终极不朽黑曜石高坚果";
		string description = "<color=#8B4513>终极不朽黑曜石高坚果，拥有强大的防御与反击能力</color>\n\n作者：梧萱梦汐X、究极聚爆压缩樱桃炸弹、一只冰大哥\n\n<color=#3D1400>韧性：</color><color=red>96000</color>\n\n<color=#3D1400>融合配方：</color><color=red>究极黑曜石辣椒菇+究级黑曜石高坚果</color>\n\n<color=#3D1400>特点：</color>\n<color=red>特性①：免疫碾压并击退，同时获得一层充能。绝对高大植物，可击退空军单位并获得一层充能。</color>\n<color=red>特性②：每次受伤时获得一层充能。每15秒消耗一层充能，回复3000血量，直至血量回满为止。</color>\n<color=red>特性③：每有500只僵尸死亡，获得5层充能；受到寒冰菇、火爆辣椒、黑曜石辣椒菇效果时，分别获得2，5，10层充能并消耗当前25%的充能，对场上僵尸造成[充能 × 当前自身血量 × 0.01]的伤害，并造成黑曜石辣椒菇效果。</color>\n<color=red>特性④：场上每有植物要死亡时，消耗该植物原血量/100层充能，使其回复至满血，然后：(1)为全场植物回复50%韧性的血量；(2)在每行释放一次火爆辣椒效果；(3)释放一次寒冰菇效果。</color>\n<color=red>特性⑤：终极黑曜石不朽高坚果受伤时不会使其他同类同样受到相同伤害。当某一株终极黑曜石不朽高坚果血量降至3000以下后，该株后续受到的伤害将由其余终极黑曜石不朽高坚果共同分担，直至其血量回满为止（仍可计算充能，减伤后的伤害再分担，仍可计算减伤）。</color>\n<color=red>特性⑥：终极黑曜石不朽高坚果在充能大于等于10，25，40时，拥有33%，50%，66%减伤。</color>\n<color=red>限伤：自身单次实际受到的伤害不会超过100点。</color>\n\n<color=#3D1400>词条一：烽火连营：</color><color=red>若终极黑曜石不朽高坚果全部处于同一列时，均获得90%减伤（在一次减伤与计算充能之后额外减伤）。</color>\n<color=#3D1400>词条二：铁马冰河：</color><color=red>终极黑曜石不朽高坚果在受到碾压时会释放黑曜石辣椒菇效果。</color>";
		CustomCore.AddPlantAlmanacStrings(5111, name, description);
		RegisterCustomTraits();
		Log.LogInfo("[UltimateJalapenoTallNut] 插件加载完成。");
	}

	private void RegisterCustomTraits()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			BuffConfig config = new BuffConfig();
			config.desc = "烽火连营：若终极黑曜石不朽高坚果全部处于同一列时，均获得90%减伤";
			config.type = (BuffType)2;
			config.unlock = () => (UnityEngine.Object)(object)Board.Instance != null && Board.Instance.ObjectExist<UltimateJalapenoTallNutComponent>();
			config.cost = 0;
			config.iconPlant = (PlantType)5111;
			config.maxLevel = 1;
			config.backGround = 0;
			Trait1ID = CustomCore.RegisterCustomBuff(config);
			config = new BuffConfig();
			config.desc = "铁马冰河：在受到碾压时会释放黑曜石辣椒菇效果";
			config.type = (BuffType)2;
			config.unlock = () => (UnityEngine.Object)(object)Board.Instance != null && Board.Instance.ObjectExist<UltimateJalapenoTallNutComponent>();
			config.cost = 0;
			config.iconPlant = (PlantType)5111;
			config.maxLevel = 1;
			config.backGround = 0;
			Trait2ID = CustomCore.RegisterCustomBuff(config);
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(53, 2, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[UltimateJalapenoTallNut] 词条注册成功 - 烽火连营ID: ");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(Trait1ID);
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral(", 铁马冰河ID: ");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(Trait2ID);
			}
			log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		}
		catch (Exception ex)
		{
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(37, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[UltimateJalapenoTallNut] 注册自定义词条失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler);
			Trait1ID = -1;
			Trait2ID = -1;
		}
	}
}
