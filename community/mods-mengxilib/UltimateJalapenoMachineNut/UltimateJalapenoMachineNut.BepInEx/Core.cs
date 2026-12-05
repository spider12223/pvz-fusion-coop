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

namespace UltimateJalapenoMachineNut.BepInEx;

[BepInPlugin("UltimateJalapenoMachineNut.BepInEx", "UltimateJalapenoMachineNut", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantID = 5110;

	public const int UltimateJalapenoID = 977;

	public const int SuperMachineNutID = 1151;

	public const int SuperMachineBucketType = 5;

	public const int PLANT_TOUGHNESS = 32000;

	public const int MAX_HEALTH = 1000000000;

	private const float PLANT_COOLDOWN = 0f;

	private const int PLANT_SUN_COST = 0;

	public static int Trait1ID = -1;

	public static int Trait2ID = -1;

	public const int ObsidianMachineNutID = 5110;

	internal static BasePlugin Instance;

	public override void Load()
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		Instance = this;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<UltimateJalapenoMachineNutComponent>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "ultimatejalapenomachinenut" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			Log.LogError("[UltimateJalapenoMachineNut] 资源包 ultimatejalapenomachinenut 加载失败——请确认已正确配置 EmbeddedResource。");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("UltimateJalapenoMachineNutPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("UltimateJalapenoMachineNutPreview");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[UltimateJalapenoMachineNut] 无法从 assetbundle 读取 UltimateJalapenoMachineNutPrefab/UltimateJalapenoMachineNutPreview，请检查资源名称。");
			return;
		}
		List<(int, int)> fusions = new List<(int, int)>
		{
			(977, 1151),
			(1151, 977)
		};
		CustomCore.RegisterCustomPlant<UltimateJalapeno, UltimateJalapenoMachineNutComponent>(5110, asset, asset2, fusions, 0f, 0f, 0, 1000000000, 0f, 0);
		if (!CustomCore.TypeMgrExtra.IsNut.Contains((PlantType)5110))
		{
			CustomCore.TypeMgrExtra.IsNut.Add((PlantType)5110);
		}
		if (!CustomCore.TypeMgrExtra.IsFirePlant.Contains((PlantType)5110))
		{
			CustomCore.TypeMgrExtra.IsFirePlant.Add((PlantType)5110);
		}
		foreach (BucketType bucketType in Enum.GetValues(typeof(BucketType)))
		{
			CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)5110, bucketType, (Action<Plant>)((Plant plant) =>
			{
				//IL_0023: Unknown result type (might be due to invalid IL or missing references)
				if ((UnityEngine.Object)(object)plant != null && !plant.isCrashed)
				{
					UltimateJalapenoMachineNutComponent component = ((Component)(object)plant).GetComponent<UltimateJalapenoMachineNutComponent>();
					if (component != null)
					{
						component.OnUseBucket(bucketType);
					}
				}
			}));
		}
		string name = "终极不朽机械坚果";
		string description = "<color=#8B4513>终极不朽机械坚果，拥有强大的保护与庇护能力</color>\n\n梧萱梦汐X、一只冰大哥、肾蕨石Pterolithos\n\n<color=#3D1400>韧性：</color><color=red>32000</color>\n\n<color=#3D1400>融合配方：</color><color=red>究极强化黑曜石辣椒菇+超级机械坚果</color>\n\n<color=#3D1400>特点：</color>\n<color=red>①铁植物，免疫碾压，被碾压时会击退僵尸，血量可超过韧性。</color>\n<color=red>②当场上存在本株时，全场所有植物获得10%减伤；本株会为自身3×3范围内的植物承受伤害。本株每累计损失1000点生命获得1点充能，可消耗铁器为自己回复1倍韧性；每受到寒冰菇/火爆辣椒/究极强化黑曜石辣椒菇的效果时，分别回复1500/1500/3000点生命值。自身单次实际受到的伤害不会超过8000点。</color>\n<color=red>③当场上有其他植物将要死亡时，若任意一株终极不朽机械坚果拥有至少1点充能，则会消耗1点充能：先将该植物的致命伤转移至自身，并将该植物直接回满血。随后触发“全场庇护”效果：为其他所有植物回满血量，统计本次总回血量并取其1%作为本株的回复量，再在每一行各释放一次火爆辣椒效果，并在本株位置释放一次寒冰菇效果。该“全场庇护”效果累计触发3次后，激活“仁济天下”：设a为场上除本株外生命值最高的一株终极不朽机械坚果当前生命值，b为场上植物总数（同样不包含触发效果的这株本体），则为每一株其他植物增加a/b点当前生命值，并永久增加a/b点生命上限。</color>\n<color=red>④当有至少2株终极不朽机械坚果彼此处于3×3承伤范围内时，记此时场上植物总数为n，取冲击常数m=400/n，这几株终极不朽机械坚果额外获得m%的伤害减免，该减伤与全场减伤等其他减伤效果叠加。</color>\n<color=red>⑤当场上存在本株时，为全场植物提供免疫诅咒（如终极马僵尸、黑杰克等诅咒技能）。</color>\n\n<color=#3D1400>词条一：脱凡之躯：</color><color=red>大幅强化本株的治疗能力：由本株效果产生的治疗量（包括铁器治疗、③的“全场庇护”自愈部分以及寒冰菇/火爆辣椒/究极强化黑曜石辣椒菇带来的治疗）全部×2；同时，若直接使用铁器拖拽本株进行治疗，且本株至少拥有3点充能，则会消耗3点充能并立即释放一次③效果。</color>\n<color=#3D1400>词条二：金刚不坏：</color><color=red>每有500只僵尸死亡，为场上每一株终极不朽机械坚果回复3倍韧性（96000点生命值）；同时本株额外获得50%伤害减免，与全场减伤、互承伤减伤等效果叠加。</color>";
		CustomCore.AddPlantAlmanacStrings(5110, name, description);
		RegisterCustomTraits();
		Log.LogInfo("[UltimateJalapenoMachineNut] 插件加载完成。");
	}

	private void RegisterCustomTraits()
	{
		try
		{
			Trait1ID = CustomCore.RegisterCustomBuff("脱凡之躯：所有回血量×2，同时若直接使用铁器拖拽植株回血将消耗三层充能释放③效果", (BuffType)1, () => true, 0, (PlantType)5110, 1, BuffBgType.Day);
			Trait2ID = CustomCore.RegisterCustomBuff("金刚不坏：每有500只僵尸死亡，回复3倍韧性。同时获得50%减伤（额外）", (BuffType)1, () => true, 0, (PlantType)5110, 1, BuffBgType.Day);
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(56, 2, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[UltimateJalapenoMachineNut] 词条注册成功 - 脱凡之躯ID: ");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(Trait1ID);
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral(", 金刚不坏ID: ");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(Trait2ID);
			}
			log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		}
		catch (Exception ex)
		{
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(40, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[UltimateJalapenoMachineNut] 注册自定义词条失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler);
			Trait1ID = -1;
			Trait2ID = -1;
		}
	}
}
