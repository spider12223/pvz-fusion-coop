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

namespace SuperObsidianGatling2;

[BepInPlugin("Ttpersik.SuperObsidianGatling2", "SuperObsidianGatling2", "1.0")]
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
			assetBundle.name = "superobsidiangatling_SuperObsidianGatling2_5113";
		}
		catch
		{
		}
		CustomCore.RegisterCustomPlant<SuperSnowGatling, SuperObsidianGatling>(SuperObsidianGatling.PlantID, assetBundle.GetAsset<GameObject>("SuperObsidianGatlingPrefab"), assetBundle.GetAsset<GameObject>("SuperObsidianGatlingPreview"), new List<(int, int)>
		{
			(1173, 1168),
			(1168, 1173)
		}, 0.1f, 10f, 600, 8000, 20f, 500);
		int plantID = SuperObsidianGatling.PlantID;
		string text = "<size=28>超级黑曜石机枪射手(";
		CustomCore.AddPlantAlmanacStrings(plantID, text + ((object)(PlantType)SuperObsidianGatling.PlantID/*cast due to constrained. prefix*/).ToString() + ")", "超级黑曜石机枪射手一次发射6颗黑岩子弹，有概率一次发射大量黑岩豌豆。\n\n<color=#3D1400>作者：</color><color=red>梧萱梦汐X（M版复刻）</color>\n\n<color=#3D1400>韧性：</color><color=red>8000</color>\n\n<color=#3D1400>伤害：</color><color=#FF0000>600×6 / 0.5秒</color>\n\n<color=#3D1400>融合配方：</color><color=#FF0000>黑曜石辣椒菇 + 超级机枪射手</color>\n\n<color=#3D1400>特点：</color>\n<color=#FF0000>①发射黑岩豌豆，有2%概率一次发射大量黑岩豌豆。</color>\n\n<color=#FF0000>②烧血机制：子弹发射自扣血50（最低扣到500）。</color>\n\n<color=#FF0000>③烧血增伤机制：血量每少1%的韧性，普通子弹伤害提高3%。</color>\n\n<color=#FF0000>④黑曜石机制：自身拥有95%减伤，限伤200。</color>\n\n<color=#FF0000>⑤无伤机制：大招期间不会回满血，进入无伤状态。</color>\n\n<color=#FF0000>⑥星辉：子弹发射不再扣血50而是回血50（不超过最大韧性），可以为周围3×3范围内的其它植物承伤（走自身减伤与限伤结算），大招期间进入无伤状态并回满血。</color>\n");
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
