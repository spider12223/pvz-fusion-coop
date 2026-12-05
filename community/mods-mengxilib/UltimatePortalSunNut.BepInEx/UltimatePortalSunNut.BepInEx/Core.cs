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

namespace UltimatePortalSunNut.BepInEx;

[BepInPlugin("ultimateportalsunnut.plugin", "UltimatePortalSunNut", "1.0.0")]
public class Core : BasePlugin
{
	public const int UltimatePortalSunNutID = 5087;

	public const int BigPortalSunNutID = 5088;

	public const int SunNutID = 1006;

	public const int PortalNutID = 1215;

	public const int PLANT_TOUGHNESS = 16000;

	public const int DAMAGE_LIMIT = 1000;

	public const int BIG_NUT_DAMAGE = 1800;

	public const int RESTORE_DAMAGE_THRESHOLD = 2000;

	public static Core Instance { get; private set; }

	public static GameObject BigPortalSunNutPrefab { get; private set; }

	public override void Load()
	{
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		Instance = this;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<UltimatePortalSunNutComponent>();
		ClassInjector.RegisterTypeInIl2Cpp<BigPortalSunNutComponent>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "ultimateportalsunnut" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			Log.LogError("[UltimatePortalSunNut] 无法加载AssetBundle");
			return;
		}
		List<(int, int)> fusions = new List<(int, int)>
		{
			(1006, 1215),
			(1215, 1006)
		};
		CustomCore.RegisterCustomPlant<UltimatePortalNut, UltimatePortalSunNutComponent>(5087, assetBundle.GetAsset<GameObject>("UltimatePortalSunNutPrefab"), assetBundle.GetAsset<GameObject>("UltimatePortalSunNutPreview"), fusions, 0f, 0f, 0, 16000, 0f, 675);
		BigPortalSunNutPrefab = assetBundle.GetAsset<GameObject>("BigPortalSunNutPrefab");
		CustomCore.RegisterCustomPlant<BigWallNut, BigPortalSunNutComponent>(5088, BigPortalSunNutPrefab, assetBundle.GetAsset<GameObject>("BigPortalSunNutPreview"), new List<(int, int)>(), 0f, 0f, 1800, 4000, 0f, 0);
		if (!CustomCore.TypeMgrExtra.IsNut.Contains((PlantType)5087))
		{
			CustomCore.TypeMgrExtra.IsNut.Add((PlantType)5087);
		}
		if (!CustomCore.TypeMgrExtra.IsMagnetPlants.Contains((PlantType)5087))
		{
			CustomCore.TypeMgrExtra.IsMagnetPlants.Add((PlantType)5087);
		}
		if (!CustomCore.TypeMgrExtra.BigNut.Contains((PlantType)5088))
		{
			CustomCore.TypeMgrExtra.BigNut.Add((PlantType)5088);
		}
		foreach (BucketType value in Enum.GetValues(typeof(BucketType)))
		{
			CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)5087, value, (Action<Plant>)((Plant plant) =>
			{
				if ((UnityEngine.Object)(object)plant != null && !plant.isCrashed)
				{
					plant.Recover(16000f, (DamageType)0, true, false);
					plant.UpdateText();
					UltimatePortalSunNutComponent.SummonAndRecover(plant);
				}
			}));
		}
		CustomCore.AddPlantAlmanacStrings(5087, $"究极超时空阳光帝果({5087})", "究极超时空阳光帝果\n\n<color=#3D1400>作者：梧萱梦汐X、爱画的樱指、天才小菜菜o</color>\n\n<color=#3D1400>特点：</color>\n<color=red>①给予铁器，回满血并生成1800/帧伤的超时空阳光保龄球</color>\n<color=red>②点击花费500阳光（阳光≥500时可点击）也可释放保龄球，可重复点击，允许多个保龄球存在</color>\n<color=red>③韧性16000，限伤1000</color>\n<color=red>④铁植物，免疫碾压并击退，有1/3概率免疫伤害</color>\n<color=red>⑤受到2000伤害后回溯3秒前血量并免疫伤害2秒</color>\n<color=red>⑥12秒未受伤害时，回复1倍韧性血量</color>\n<color=red>⑦被啃咬时，对啃咬者施加3秒传送状态</color>\n<color=red>⑧受到伤害时掉落大阳光（1秒内掉落一个）</color>\n\n<color=#3D1400>融合配方：</color><color=red>阳光坚果+超时空坚果</color>");
		CustomCore.AddPlantAlmanacStrings(5088, $"超时空阳光保龄球({5088})", "超时空阳光保龄球\n\n<color=#3D1400>作者：梧萱梦汐X、爱画的樱指</color>\n\n<color=#3D1400>伤害：</color><color=red>1800/帧伤</color>");
		Log.LogInfo("[UltimatePortalSunNut] 插件加载完成");
	}
}
