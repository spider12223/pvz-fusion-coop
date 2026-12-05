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

namespace UltimatePortalTallNut.BepInEx;

[BepInPlugin("ultimateportaltallnut.plugin", "UltimatePortalTallNut", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantID = 5125;

	public const int PortalNutID = 945;

	public const int TallNutID = 1027;

	public const int WallNutID = 3;

	public const int Toughness = 32000;

	public const int DamageLimit = 1000;

	public const int MetalHealAmount = 500;

	public const int RewindThreshold = 2000;

	public const float RewindSeconds = 3f;

	public const float InvincibleAfterRewind = 1f;

	public const float FullHealDelay = 30f;

	public static Core Instance { get; private set; }

	public override void Load()
	{
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		Instance = this;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<UltimatePortalTallNutComponent>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "ultimateportaltallnut" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			Log.LogError("[UltimatePortalTallNut] 资源包 ultimateportaltallnut 加载失败");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("UltimatePortalTallNutPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("UltimatePortalTallNutPreview");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[UltimatePortalTallNut] 缺少 UltimatePortalTallNutPrefab 或 UltimatePortalTallNutPreview");
			return;
		}
		List<(int, int)> fusions = new List<(int, int)>
		{
			(945, 1027),
			(1027, 945)
		};
		CustomCore.RegisterCustomPlant<UltimatePortalNut, UltimatePortalTallNutComponent>(5125, asset, asset2, fusions, 0f, 0f, 0, 32000, 60f, 700);
		if (!CustomCore.TypeMgrExtra.IsNut.Contains((PlantType)5125))
		{
			CustomCore.TypeMgrExtra.IsNut.Add((PlantType)5125);
		}
		if (!CustomCore.TypeMgrExtra.IsTallNut.Contains((PlantType)5125))
		{
			CustomCore.TypeMgrExtra.IsTallNut.Add((PlantType)5125);
		}
		if (!CustomCore.TypeMgrExtra.IsMagnetPlants.Contains((PlantType)5125))
		{
			CustomCore.TypeMgrExtra.IsMagnetPlants.Add((PlantType)5125);
		}
		CustomCore.RegisterCustomUseFertilizeOnPlantEvent((PlantType)945, (PlantType)5125);
		foreach (BucketType value in Enum.GetValues(typeof(BucketType)))
		{
			CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)5125, value, (Action<Plant>)((Plant plant) =>
			{
				if ((UnityEngine.Object)(object)plant != null && !plant.isCrashed)
				{
					plant.Recover(500f, (DamageType)0, true, false);
					plant.UpdateText();
				}
			}));
		}
		CustomCore.AddFusion(945, 5125, 3);
		CustomCore.AddFusion(945, 3, 5125);
		CustomCore.AddPlantAlmanacStrings(5125, $"究极超时空高坚果({5125})", "究极超时空高坚果\n\n<color=#3D1400>作者：</color><color=red>梧萱梦汐X、不爱画画的黑曜石战神</color>\n<color=#3D1400>韧性：</color><color=red>32000</color>\n\n<color=#3D1400>特点：</color>\n<color=red>①限伤1000，防碾压，高坚果类</color>\n<color=red>②每次受击有1/3概率免疫本次伤害</color>\n<color=red>③累计受到2000伤害时，回溯到3秒前血量并无敌1秒</color>\n<color=red>④30秒未受伤害且未满血时，回复至满血</color>\n<color=red>⑤磁力植物，给予铁器回血500，可自动吸收场地上铁器回血500</color>\n<color=red>⑥带防具僵尸啃咬时：对其防具造成1%真伤，并吸收伤害的50%转化为回血</color>\n<color=red>⑦被啃咬时，有25%概率将啃咬者传送至本行最右侧，触发后冷却10秒</color>\n\n<color=#3D1400>融合配方：</color><color=red>超时空坚果+高坚果、超时空坚果+化肥、与坚果融合可变回超时空坚果</color>");
		Log.LogInfo("[UltimatePortalTallNut] 插件加载完成");
	}
}
