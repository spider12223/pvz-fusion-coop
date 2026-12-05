using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using CustomizeLib.MelonLoader;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace WildWater;

[BepInPlugin("WildWater", "WildWater", "1.0.0")]
public class Core : BasePlugin
{
	[HarmonyPatch(typeof(Bucket))]
	public static class Bucket_Patch
	{
		[HarmonyPostfix]
		[HarmonyPatch("Die")]
		public static void Die(Bucket __instance)
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Invalid comparison between Unknown and I4
			Il2CppSystem.Collections.Generic.List<Plant> allPlants = Lawnf.GetAllPlants();
			var enumerator = allPlants.GetEnumerator();
			while (enumerator.MoveNext())
			{
				Plant current = enumerator.Current;
				try
				{
					if ((int)current.thePlantType == WildWater.PlantID && current.starUp)
					{
						WildWater.B();
					}
				}
				catch
				{
					throw;
				}
			}
		}
	}

	public static int Buff1 { get; set; }

	public static int Buff2 { get; set; }

	public override void Load()
	{
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		Console.OutputEncoding = Encoding.UTF8;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly(), (string)null);
		ClassInjector.RegisterTypeInIl2Cpp<WildWater>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "wildwater");
		CustomCore.RegisterCustomPlant<ObsidianWallNut, WildWater>(WildWater.PlantID, Extensions.GetAsset<GameObject>(assetBundle, "WildWaterPrefab"), Extensions.GetAsset<GameObject>(assetBundle, "WildWaterPreview"), new System.Collections.Generic.List<(int, int)>(), 1.5f, 0f, 99999999, 8000, 15f, 375);
		CustomCore.TypeMgrExtra.IsFirePlant.Add((PlantType)WildWater.PlantID);
		CustomCore.TypeMgrExtra.IsTallNut.Add((PlantType)WildWater.PlantID);
		CustomCore.TypeMgrExtra.UncrashablePlants.Add((PlantType)WildWater.PlantID);
		CustomCore.RegisterCustomCardToColorfulCards((PlantType)WildWater.PlantID, 1);
		CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)WildWater.PlantID, (BucketType)2, (Action<Plant>)WildWater.A);
		CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)WildWater.PlantID, (BucketType)1, (Action<Plant>)WildWater.A);
		CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)WildWater.PlantID, (BucketType)4, (Action<Plant>)WildWater.A);
		CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)WildWater.PlantID, (BucketType)5, (Action<Plant>)WildWater.A);
		CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)WildWater.PlantID, (BucketType)10, (Action<Plant>)WildWater.A);
		CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)WildWater.PlantID, (BucketType)0, (Action<Plant>)WildWater.A);
		CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)WildWater.PlantID, (BucketType)7, (Action<Plant>)WildWater.A);
		CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)WildWater.PlantID, (BucketType)3, (Action<Plant>)WildWater.A);
		CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)WildWater.PlantID, (BucketType)6, (Action<Plant>)WildWater.A);
		CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)WildWater.PlantID, (BucketType)8, (Action<Plant>)WildWater.A);
		CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)WildWater.PlantID, (BucketType)9, (Action<Plant>)WildWater.A);
		CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)WildWater.PlantID, (BucketType)11, (Action<Plant>)WildWater.A);
		CustomCore.RegisterCustomClickCardOnPlantEvent((PlantType)WildWater.PlantID, (PlantType)224, (Action<Plant>)WildWater.A, (Func<Plant, bool>)null, default(CustomClickCardOnPlant));
		CustomCore.RegisterCustomClickCardOnPlantEvent((PlantType)WildWater.PlantID, (PlantType)225, (Action<Plant>)WildWater.A, (Func<Plant, bool>)null, default(CustomClickCardOnPlant));
		CustomCore.RegisterCustomOnMixEvent((PlantType)224, (PlantType)WildWater.PlantID, (Action<Plant>)WildWater.A);
		CustomCore.RegisterCustomOnMixEvent((PlantType)225, (PlantType)WildWater.PlantID, (Action<Plant>)WildWater.A);
		Buff1 = CustomCore.RegisterCustomBuff("Catalyst: iron items needed per chemical experiment reduced to 5", (BuffType)1, (Func<bool>)(() => true), 2500, (PlantType)WildWater.PlantID, 1, default(BuffBgType));
		Buff2 = CustomCore.RegisterCustomBuff("Radioactive element: each collection deals 200 true damage to all zombies on the field", (BuffType)1, (Func<bool>)(() => true), 2500, (PlantType)WildWater.PlantID, 1, default(BuffBgType));
		CustomCore.AddPlantAlmanacStrings(WildWater.PlantID, "Wild Tidewater (" + WildWater.PlantID + ")", "Loves collecting all kinds of iron items for chemical research.</color>\n<color=purple>Has a chance to become Starlight form when planted</color>\n\n<color=#3D1400>Author:</color><color=red>Murong Guqing</color>\n<color=#3D1400>Artist:</color><color=red>Wild Tidewater</color>\n<color=#3D1400>Toughness:</color><color=red>8000</color>\n<color=#3D1400>Trait:</color><color=red>Heals 1500 every 15 s, immune to crush, tall wall</color>\n<color=#3D1400>Feature:</color><color=red>Iron items can be used on it (Starlight form collects automatically); every 10 iron items collected trigger one chemical experiment (the collected count is shared by all individuals)</color>\n<color=purple>Experiment results:</color>\n<color=red>(9.9%) Breakthrough Potion:</color><color=blue>All zombies on the field take 500 true damage</color>\n<color=red>(9.9%) Guard Potion:</color><color=blue>All plants on the field gain 1000 shield</color>\n<color=red>(9.9%) Saturation Potion:</color><color=blue>Restore HP of all plants on the field to their max toughness</color>\n<color=red>(9.9%) Slow Potion:</color><color=blue>Slow all zombies on the field for 10 s</color>\n<color=red>(9.9%) Freeze Potion:</color><color=blue>Freeze all zombies on the field for 5 s</color>\n<color=red>(9.9%) Fragility Potion:</color><color=blue>Make all zombies on the field overheat</color>\n<color=red>(9.9%) Hallucinogen Potion:</color><color=blue>Charm all charmable zombies on the field</color>\n<color=red>(9.9%) Toxin Potion:</color><color=blue>Poison all zombies on the field for 10 s</color>\n<color=red>(9.9%) Restraint Potion:</color><color=blue>All non-leader zombies on the field stop acting for 5 s</color>\n<color=red>(9.9%) Nausea Potion:</color><color=blue>All zombies on the field change lanes</color>\n<color=red>(1%) Experiment failed:</color><color=blue>Causes a huge explosion; leaked materials destroy part of the ground</color>\n\n<color=#3D1400>Trait 1:</color><color=red>Catalyst: iron items needed per chemical experiment reduced to 5</color>\n<color=#3D1400>Trait 2:</color><color=red>Radioactive element: each collection deals 200 true damage to all zombies on the field</color>\n\n<color=purple>Starlight Wild Tidewater</color>\n<color=#3D1400>Feature:</color><color=red>Automatically collects iron items on the field while on the field</color>\n\n<color=#3D1400>A chemistry-loving content creator; even being here is no exception.</color>\n");
	}
}
