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

namespace SuperMachineObsidianJalapeno.BepInEx;

[BepInPlugin("SuperMachineObsidianJalapeno.BepInEx", "SuperMachineObsidianJalapeno", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantID = 5120;

	public const int ObsidianJalapenoID = 1173;

	public const int SuperMachineNutID = 1151;

	public const int NutCardID = 3;

	public const int HypnoLandSubmarineID = 211;

	public const int PlantToughness = 32000;

	public const int SpawnHealthMultiplier = 80;

	public const int DamageLimit = 500;

	public const int FeedHeal = 32000;

	public const int NutCardHeal = 32000;

	internal static BasePlugin Instance;

	public override void Load()
	{
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		Instance = this;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<SuperMachineObsidianJalapenoComponent>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "supermachineobsidianjalapeno" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			Log.LogError("[SuperMachineObsidianJalapeno] 资源包加载失败: supermachineobsidianjalapeno");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("SuperMachineObsidianJalapenoPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("SuperMachineObsidianJalapenoPreview");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[SuperMachineObsidianJalapeno] 未找到Prefab/Preview，请检查资源名。");
			return;
		}
		List<(int, int)> fusions = new List<(int, int)>
		{
			(1173, 1151),
			(1151, 1173)
		};
		CustomCore.RegisterCustomPlant<ObsidianJalapeno, SuperMachineObsidianJalapenoComponent>(5120, asset, asset2, fusions, 0f, 0f, 1800, 32000, 30f, 1000);
		if (!CustomCore.TypeMgrExtra.IsNut.Contains((PlantType)5120))
		{
			CustomCore.TypeMgrExtra.IsNut.Add((PlantType)5120);
		}
		if (!CustomCore.TypeMgrExtra.IsFirePlant.Contains((PlantType)5120))
		{
			CustomCore.TypeMgrExtra.IsFirePlant.Add((PlantType)5120);
		}
		if (!CustomCore.TypeMgrExtra.IsIcePlant.Contains((PlantType)5120))
		{
			CustomCore.TypeMgrExtra.IsIcePlant.Add((PlantType)5120);
		}
		foreach (BucketType value in Enum.GetValues(typeof(BucketType)))
		{
			CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)5120, value, (Action<Plant>)((Plant plant) =>
			{
				if (!((UnityEngine.Object)(object)plant == null) && !plant.isCrashed)
				{
					plant.Recover(32000f, (DamageType)0, true, false);
					SuperMachineObsidianJalapenoComponent component = ((Component)(object)plant).GetComponent<SuperMachineObsidianJalapenoComponent>();
					if (component != null)
					{
						component.OnFedMetal();
					}
				}
			}));
		}
		CustomCore.AddPlantAlmanacStrings(5120, "究极机械辣椒", "<color=#3D1400>究极机械辣椒</color>\n\n<color=#3D1400>作者：</color><color=red>梧萱梦汐X、终极强化机械辣椒</color>\n<color=#3D1400>韧性：</color><color=red>32000</color>\n<color=#3D1400>融合配方：</color>\n<color=red>黑曜石辣椒+超级机械坚果</color>\n\n<color=#3D1400>特性：</color>\n<color=red>①免疫沉默寒冷</color>\n\n<color=red>②韧性32000，血量可突破韧性上限，出场时拥有80倍韧性血量</color>\n\n<color=red>③不再会自己扣血20%，自身限伤500，自身防碾压；</color>\n\n<color=red>④可以为全场植物承伤，受到寒冰菇/火爆辣椒效果时回复32000的血量，</color>\n\n<color=red>⑤投喂铁器回复32000血，每投喂5个铁器召唤释放全屏辣椒或寒冰菇效果；</color>\n\n<color=red>⑥对其使用坚果在该位置召唤一个魅惑的地鱼僵尸并回复32000血而且还会召唤全屏辣椒加寒冰菇效果；</color>\n\n<color=red>⑦场上消失的铁器会为其回复32000血；</color>");
	}
}
