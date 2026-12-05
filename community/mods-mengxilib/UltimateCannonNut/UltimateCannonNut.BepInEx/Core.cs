using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using Il2CppSystem.Collections.Generic;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace UltimateCannonNut.BepInEx;

[BepInPlugin("UltimateCannonNut.BepInEx", "UltimateCannonNut", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantID = 5192;

	public const int UltimateMelonCannonID = 964;

	public const int WallNutID = 3;

	public const int MelonPultID = 32;

	public const int UltimateWinterMelonID = 957;

	public const int BulletMelonCannon2 = 187;

	public const int PlantToughness = 32000;

	public const int DamageLimit = 500;

	public const int ChargePerHit = 1;

	public const int ChargeThreshold = 10;

	public const int MeteorThreshold = 200;

	public const int IceDoomDamage = 1800;

	public const int FlatShotDamage = 1800;

	public const float FreezeSeconds = 8f;

	public const float IceShroomHeal = 1500f;

	public const int SynergyFreezePerSecond = 20;

	public const int SynergyDamagePerSecond = 500;

	public static int BuffFlashCharge = -1;

	public static int BuffSynergy = -1;

	public override void Load()
	{
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<UltimateCannonNutComponent>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "ultimatecannonnut" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			Log.LogError("[UltimateCannonNut] 资源包加载失败：ultimatecannonnut");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("ultimateCannonNutPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("ultimateCannonNutPreview");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[UltimateCannonNut] 资源缺失：ultimateCannonNutPrefab / ultimateCannonNutPreview");
			return;
		}
		System.Collections.Generic.List<(int, int)> fusions = new System.Collections.Generic.List<(int, int)>
		{
			(964, 3),
			(3, 964)
		};
		CustomCore.RegisterCustomPlant<CabbageNut, UltimateCannonNutComponent>(5192, asset, asset2, fusions, 0f, 0f, 0, 32000, 0f, 0);
		CustomCore.AddFusion(964, 5192, 32);
		CustomCore.AddFusion(964, 32, 5192);
		if (!CustomCore.TypeMgrExtra.IsNut.Contains((PlantType)5192))
		{
			CustomCore.TypeMgrExtra.IsNut.Add((PlantType)5192);
		}
		if (!CustomCore.TypeMgrExtra.IsIcePlant.Contains((PlantType)5192))
		{
			CustomCore.TypeMgrExtra.IsIcePlant.Add((PlantType)5192);
		}
		RegisterTraits();
		CustomCore.AddPlantAlmanacStrings(5192, "究极冷寂极冰果", "夏天就该吃冰西瓜\n<color=#3D1400>作者：</color><color=red>梧萱梦汐X、一只野生的潮水</color>\n\n<color=#3D1400>究极冷寂榴弹炮亚种</color>\n<color=#3D1400>转换配方：</color><color=red>坚果&lt;---&gt;西瓜投手</color>\n<color=#3D1400>韧性：</color><color=red>32000</color>\n\n<color=#3D1400>特点：</color><color=red>免疫辗压并击退，限伤500，受到伤害时获得1层充能，累计十层释放冰毁效果对3＊3范围内的僵尸造成1800伤害，并先前发射一枚伤害1800点的冰毁瓜炮弹；累计200层时若再收到伤害，则消耗所有层数，释放冰毁瓜炮流星雨（等同于究极冷寂榴弹炮发射效果），冻结全场僵尸8秒对免疫冻结的追加自身韧性的20％点伤害</color>\n<color=red>受到寒冰菇效果会回复1500点韧性，累计充能10层回复（累计所受伤害*30%）点韧性，100层时，回复（累计所受伤害*50%）点韧性。</color>\n\n<color=#3D1400>词条1：</color><color=red>极速闪充：一次充能层数＊4</color>\n<color=#3D1400>词条2：</color><color=red>连携-冰霜凌天寒：究极寒寂极冰果和究极冰神瓜同时在场时，究极极冰果将对全屏僵尸每秒累积20点冻结值且造成500点伤害，对于免疫冰冻的僵尸则每秒损失自身最大生命值的10%血量。究极冰神瓜攻速提升100%，且冰雨释放冰毁瓜炮弹。</color>\n\n<color=#3D1400>究极冷寂极冰果并不善长说话，但他有一颗善良的心，愿意在夏天给僵尸送去凉爽，只是僵尸一见到他就说：我屮！冰！！！可能是开心吧</color>");
		Log.LogInfo("[UltimateCannonNut] 插件加载完成");
	}

	private void RegisterTraits()
	{
		try
		{
			BuffFlashCharge = CustomCore.RegisterCustomBuff("极速闪充：一次充能层数＊4", (BuffType)1, () => true, 0, (PlantType)5192, 1, 0);
			BuffSynergy = CustomCore.RegisterCustomBuff("连携-冰霜凌天寒：与究极冰神瓜同场时全屏冻结压制、冰神瓜攻速+100%，且冰雨释放冰毁瓜炮弹", (BuffType)1, () => true, 0, (PlantType)5192, 1, 0);
		}
		catch
		{
			BuffFlashCharge = -1;
			BuffSynergy = -1;
		}
	}

	public static bool HasFlashCharge()
	{
		try
		{
			return BuffFlashCharge >= 0 && Lawnf.TravelAdvanced((AdvBuff)BuffFlashCharge);
		}
		catch
		{
			return false;
		}
	}

	public static bool HasSynergyBuff()
	{
		try
		{
			return BuffSynergy >= 0 && Lawnf.TravelAdvanced((AdvBuff)BuffSynergy);
		}
		catch
		{
			return false;
		}
	}

	public static bool IsMine(Plant plant)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((Object)(object)plant != null)
		{
			return (int)plant.thePlantType == 5192;
		}
		return false;
	}

	public static bool BoardHasSynergyPair()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Invalid comparison between Unknown and I4
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Invalid comparison between Unknown and I4
		if (!HasSynergyBuff())
		{
			return false;
		}
		bool flag = false;
		bool flag2 = false;
		Il2CppSystem.Collections.Generic.List<Plant> allPlants = Lawnf.GetAllPlants();
		if (allPlants == null)
		{
			return false;
		}
		foreach (Plant item in allPlants)
		{
			if (!((Object)(object)item == null) && !item.isCrashed)
			{
				if ((int)item.thePlantType == 5192)
				{
					flag = true;
				}
				else if ((int)item.thePlantType == 957)
				{
					flag2 = true;
				}
				if (flag & flag2)
				{
					return true;
				}
			}
		}
		return false;
	}
}
