using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace HeliosCattailLour.BepInEx;

[BepInPlugin("HeliosCattailLour.BepInEx", "HeliosCattailLour", "1.0.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		try
		{
			Debug.Log("HeliosCattailLour: Starting plugin load...");
			Debug.Log("HeliosCattailLour: Creating Harmony patches...");
			new HarmonyLib.Harmony("HeliosCattailLour.BepInEx").PatchAll(System.Reflection.Assembly.GetExecutingAssembly());
			Debug.Log("HeliosCattailLour: HarmonyLib.Harmony patches created successfully");
			Debug.Log("HeliosCattailLour: Registering Il2Cpp types...");
			ClassInjector.RegisterTypeInIl2Cpp<HeliosCattailLour>();
			ClassInjector.RegisterTypeInIl2Cpp<HeliosCattailLour_fly>();
			Debug.Log("HeliosCattailLour: Il2Cpp types registered successfully");
			try
			{
				AssetBundle assetBundle = LoadAssetBundleWithFallback("helioscattaillour", "HeliosCattailLour_BepInEx.helioscattaillour");
				if (assetBundle == null)
				{
					Debug.LogWarning("HeliosCattailLour: AssetBundle not found, skip prefab registration.");
					return;
				}
				Debug.Log("AssetBundle loaded successfully");
				string[] array = assetBundle.GetAllAssetNames();
				Debug.Log($"AssetBundle contains {array.Length} assets:");
				string[] array2 = array;
				foreach (string text in array2)
				{
					Debug.Log("  - " + text);
				}
				CustomCore.RegisterCustomPlant<CattailLour, HeliosCattailLour>(1707, assetBundle.GetAsset<GameObject>("HeliosCattailLourPrefab"), assetBundle.GetAsset<GameObject>("HeliosCattailLourPreview"), new List<(int, int)>
				{
					(934, 926),
					(926, 934)
				}, 1.5f, 0f, 200, 300, 30f, 1500);
				HeliosCattailLour.flyPrefab = assetBundle.GetAsset<GameObject>("HeliosCattailLour_fly");
				HeliosCattailLour.flyPrefab.AddComponent<LourFly>();
				HeliosCattailLour.flyPrefab.AddComponent<HeliosCattailLour_fly>();
			}
			catch (Exception ex)
			{
				Debug.LogError("Failed to load AssetBundle: " + ex.Message);
				Debug.LogError("Stack trace: " + ex.StackTrace);
			}
			CustomCore.AddPlantAlmanacStrings(1707, "圣光猫尾草(1707)", "释放追踪阳光卷星菜</color>\n\n<color=#3D1400>作者：梧萱梦汐X（复刻）</color>\n<color=#3D1400>伤害: </color><color=#FF0000>200×2/1.5秒</color>\n<color=#3D1400>融合配方: </color><color=#FF0000>究极太阳神卷心菜(934)+魔法猫尾草(926)，可正反融合</color>\n<color=#3D1400>特点: </color><color=#FF0000>优先索敌离屋子近的僵尸。若僵尸在本行，阳光卷心菜会吸附他，但1颗卷心菜只能造成1次伤害，该僵尸死亡后，卷心菜会转向另一个僵尸；若僵尸在其他行：阳光卷心菜不会吸附该僵尸，而是转变为一次性子弹，此时每颗卷心菜造成的伤害会增加3倍。</color>\n\n<color=#3D1400>我是如此闪亮、明亮和美丽，以至于人们常常把我和太阳混为一谈。我的子弹追逐僵尸到最后，死后它们会去天堂，从高处俯瞰我的美丽!</color>");
			Debug.Log("HeliosCattailLour: Plugin loaded successfully!");
		}
		catch (Exception ex2)
		{
			Debug.LogError("HeliosCattailLour: Plugin load failed: " + ex2.Message);
			Debug.LogError("HeliosCattailLour: Stack trace: " + ex2.StackTrace);
			throw;
		}
	}

	private static AssetBundle LoadAssetBundleWithFallback(params string[] names)
	{
		string[] array = names;
		foreach (string text in array)
		{
			if (string.IsNullOrWhiteSpace(text))
			{
				continue;
			}
			try
			{
				AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), AndroidAbName.Resolve(text));
				if (assetBundle != null)
				{
					return assetBundle;
				}
			}
			catch
			{
			}
		}
		string path = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) ?? "";
		string text2 = global::MelonLoader.Utils.MelonEnvironment.GameRootDirectory ?? "";
		array = names;
		foreach (string text3 in array)
		{
			if (string.IsNullOrWhiteSpace(text3))
			{
				continue;
			}
			string[] array2 = new string[3]
			{
				text3,
				text3 + ".bundle",
				text3 + ".ab"
			};
			foreach (string text4 in array2)
			{
				string[] array3 = new string[3]
				{
					Path.Combine(path, text4),
					Path.Combine(text2, "StreamingAssets", "Mods", text4),
					Path.Combine(text2, "Data", "StreamingAssets", "Mods", text4)
				};
				foreach (string path2 in array3)
				{
					if (File.Exists(path2))
					{
						AssetBundle assetBundle2 = AssetBundle.LoadFromFile(path2);
						if (assetBundle2 != null)
						{
							return assetBundle2;
						}
					}
				}
			}
		}
		return null;
	}
}
