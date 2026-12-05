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

namespace SuperSunFortress.BepInEx;

[BepInPlugin("inf75.supersunfortress", "SuperSunFortress", "1.0.0")]
public class Core : BasePlugin
{
	internal const int PlantId = 5090;

	internal const int PlantToughness = 32000;

	private const float PlantCooldown = 20f;

	private const int PlantSunCost = 900;

	private const int FortressNutId = 1266;

	private const int SuperSunNutId = 905;

	internal const int SummonSunCost = 200;

	internal const float LoonSunNutSpawnChance = 0.25f;

	internal static AssetBundle AssetBundle;

	internal static GameObject LoonSunNutPrefab;

	internal static GameObject BigSunNutPrefab;

	public override void Load()
	{
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<SuperSunFortressComponent>();
		ClassInjector.RegisterTypeInIl2Cpp<LoonSunNutRollComponent>();
		AssetBundle assetBundle;
		try
		{
			assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "supersunfortress" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		}
		catch (Exception ex)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(15, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[阳光帝垒] 资源包加载失败：");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log.LogError(bepInExErrorLogInterpolatedStringHandler);
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("SuperSunFortressPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("SuperSunFortressPreview");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[阳光帝垒] 无法在 AssetBundle 中找到 SuperSunFortressPrefab / SuperSunFortressPreview，请确认资源名称。");
			return;
		}
		AssetBundle = assetBundle;
		LoonSunNutPrefab = assetBundle.GetAsset<GameObject>("LoonSunNut");
		if (LoonSunNutPrefab == null)
		{
			Log.LogWarning("[阳光帝垒] 无法在 AssetBundle 中找到 LoonSunNut 预制体，25%概率生成小保龄球功能将不可用。");
		}
		BigSunNutPrefab = assetBundle.GetAsset<GameObject>("BigSunNutPrefab");
		if (BigSunNutPrefab == null)
		{
			Log.LogWarning("[阳光帝垒] 无法在 AssetBundle 中找到 BigSunNutPrefab 预制体，将使用 CreatePlant.SetPlant 创建。");
		}
		asset.tag = "Plant";
		asset2.tag = "Preview";
		asset.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
		asset2.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
		try
		{
			CustomCore.RegisterCustomPlant<SuperSunNut, SuperSunFortressComponent>(5090, asset, asset2, new List<(int, int)>
			{
				(1266, 905),
				(905, 1266)
			}, 0f, 0f, 0, 32000, 20f, 900);
		}
		catch (Exception ex2)
		{
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler2 = new BepInExErrorLogInterpolatedStringHandler(14, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler2.AppendLiteral("[阳光帝垒] 注册植物失败：");
				bepInExErrorLogInterpolatedStringHandler2.AppendFormatted(ex2.Message);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler2);
			return;
		}
		CustomCore.TypeMgrExtra.IsNut.Add((PlantType)5090);
		CustomCore.TypeMgrExtra.IsTallNut.Add((PlantType)5090);
		CustomCore.TypeMgrExtra.DoubleBoxPlants.Add((PlantType)5090);
		foreach (BucketType value in Enum.GetValues(typeof(BucketType)))
		{
			CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)5090, value, (Action<Plant>)((Plant plant) =>
			{
				//IL_0042: Unknown result type (might be due to invalid IL or missing references)
				//IL_0048: Invalid comparison between Unknown and I4
				if ((UnityEngine.Object)(object)plant != null && !plant.isCrashed)
				{
					Mouse val = UnityEngine.Object.FindObjectOfType<Mouse>();
					if (!((UnityEngine.Object)(object)val != null) || (!((UnityEngine.Object)(object)val.theCardOnMouse != null) && !(val.theItemOnMouse != null) && (int)val.thePlantTypeOnMouse < 0 && !((UnityEngine.Object)(object)val.thePlantOnGlove != null) && !((UnityEngine.Object)(object)val.theGardenPlantOnGlove != null) && !((UnityEngine.Object)(object)val.cannonPlant != null)))
					{
						SuperSunNut component = ((Component)(object)plant).GetComponent<SuperSunNut>();
						if ((UnityEngine.Object)(object)component != null)
						{
							try
							{
								component.SummonAndRecover();
							}
							catch (Exception)
							{
							}
						}
					}
				}
			}));
		}
		CustomCore.AddPlantAlmanacStrings(5090, "阳光帝垒", "阳光帝果与堡垒坚果的究极防线形态\n\n<color=#3D1400>作者：</color><color=#FF0000>梧萱梦汐X、一只读报帝果</color>\n<color=#3D1400>韧性：</color><color=#FF0000>32000</color>\n<color=#3D1400>融合配方：</color><color=#FF0000>堡垒坚果 + 阳光帝果</color>\n<color=#3D1400>特点：</color><color=#FF0000>巨型植物，高大植物，免疫碾压并击退，继承阳光帝果的全部特性，但召唤/增大保龄球仅消耗200阳光，每次点击有25%概率额外生成一个小保龄球</color>\n\n<color=#3D1400>宝开语：</color>\n“阳光帝垒是一名保龄球爱好者，每天他都会在保龄球馆练习保龄球，他甚至办了一张会员卡。每一次驻守房子时，他都会找僵尸，“温柔”地邀请他们一起练习保龄球”");
		Log.LogInfo("[阳光帝垒] 注册完成。");
	}
}
