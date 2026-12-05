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

namespace SuperObsidianGatling;

[BepInPlugin("Ttpersik.SuperObsidianGatling", "SuperObsidianGatling", "1.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<SuperObsidianGatling>();
		TryUnloadSameNameAssetBundles("superobsidiangatling");
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "superobsidiangatling" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		try
		{
			assetBundle.name = "superobsidiangatling_SuperObsidianGatling";
		}
		catch
		{
		}
		CustomCore.RegisterCustomPlant<SuperSnowGatling, SuperObsidianGatling>(SuperObsidianGatling.PlantID, assetBundle.GetAsset<GameObject>("SuperObsidianGatlingPrefab"), assetBundle.GetAsset<GameObject>("SuperObsidianGatlingPreview"), new List<(int, int)>
		{
			(1165, 1506),
			(1506, 1165)
		}, 0.1f, 10f, 600, 8000, 20f, 500);
		int plantID = SuperObsidianGatling.PlantID;
		string text = "超级黑曜石机枪射手(";
		CustomCore.AddPlantAlmanacStrings(plantID, text + ((object)(PlantType)SuperObsidianGatling.PlantID/*cast due to constrained. prefix*/).ToString() + ")", "<color=#3D1400>一次发射六颗火辣豌豆或黑曜石豌豆，有概率一次发射大量火辣豌豆和黑曜石豌豆。</color>\n\n<color=#3D1400>伤害：</color><color=#FF0000>600*6/0,5 seconds</color>\n<color=#3D1400>融合配方: </color><color=#FF0000>超级火辣机枪射手+超级寒冰机枪射手</color>\n<color=#3D1400>特点：</color><color=#FF0000>有60%的几率发射黑曜石豌豆和40%的几率发射火辣豌豆。攻击有5%概率散射大量黑曜石豌豆和火辣豌豆，持续5秒。火辣豌豆具有两次穿透能力，同时可以赋予命中僵尸红温效果。</color>\n\n<color=#3D1400>在那危机四伏的草坪战场，超级黑曜石机枪射手宛如一位冷峻的守护者，带着与生俱来的强大气场降临。它扎根之处，是僵尸们难以逾越的雷池。它身形魁梧而坚实，幽邃的色泽中似乎暗藏着无尽的能量，每一寸纹理都仿佛铭刻着战斗的誓言。当僵尸如潮水般涌来，只需种下超级黑曜石机枪射手，它便能以钢铁般的火力，为戴夫守护住那最后的希望之地，让草坪永远保持着生机与安宁 。</color>");
	}

	private static void TryUnloadSameNameAssetBundles(string bundleName)
	{
		try
		{
			if (string.IsNullOrEmpty(bundleName))
			{
				return;
			}
			AssetBundle[] array = null;
			try
			{
				array = Resources.FindObjectsOfTypeAll<AssetBundle>();
			}
			catch
			{
			}
			if (array == null)
			{
				return;
			}
			AssetBundle[] array2 = array;
			foreach (AssetBundle assetBundle in array2)
			{
				if (!(assetBundle == null) && string.Equals(assetBundle.name, bundleName, StringComparison.OrdinalIgnoreCase))
				{
					try
					{
						assetBundle.Unload(unloadAllLoadedObjects: false);
					}
					catch
					{
					}
				}
			}
		}
		catch
		{
		}
	}
}
