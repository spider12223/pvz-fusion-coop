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
using UnityEngine;

namespace EnchantingTable;

[BepInPlugin("EnchantingTable", "EnchantingTable", "1.0.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		Console.OutputEncoding = Encoding.UTF8;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly(), (string)null);
		ClassInjector.RegisterTypeInIl2Cpp<EnchantingTable>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "enchantingtable");
		CustomCore.RegisterCustomPlant<WallNut, EnchantingTable>(EnchantingTable.PlantID, Extensions.GetAsset<GameObject>(assetBundle, "EnchantingTablePrefab"), Extensions.GetAsset<GameObject>(assetBundle, "EnchantingTablePreview"), new List<(int, int)>(), 0f, 1f, 0, 10000, 20f, 500);
		CustomCore.TypeMgrExtra.IsTallNut.Add((PlantType)EnchantingTable.PlantID);
		CustomCore.TypeMgrExtra.UncrashablePlants.Add((PlantType)EnchantingTable.PlantID);
		CustomCore.RegisterCustomCardToColorfulCards((PlantType)EnchantingTable.PlantID, 1);
		CustomCore.RegisterSuperSkill(2011, (Func<Plant, int>)((Plant plant) => 500), (Action<Plant>)EnchantingTable.text2, 1000);
		CustomCore.AddPlantAlmanacStrings(EnchantingTable.PlantID, "Enchanting Table(" + EnchantingTable.PlantID + ")", "The Enchanting Table is a plant that spends coins or sun to enchant the plant card in your hand.\n\n<color=#3D1400>Author:</color><color=red>Murong Guqing</color>\n<color=#3D1400>Toughness:</color><color=red>10000</color>\n<color=#3D1400>Traits:</color><color=red>Crush-proof, ladder-proof, tall-nut (knowledge is a mountain you cannot climb over, only step by step)</color>\n<color=#3D1400>Feature:</color><color=red>Click a held plant card to enchant it at random. Enchanting costs 2000 coins; if coins are short, it costs 2500 sun instead</color>\n\n<color=purple>Enchant effects (each enchant replaces the previous one)</color><color=red>(Note: a plant without Starlight form that turns Starlight only changes texture; apart from level-up effects it gives no other bonus)</color>\n<color=blue>Level 1 plant:</color><color=red>5x attack</color>\n<color=blue>Level 2 plant:</color><color=red>3x max HP, 10x attack</color>\n<color=blue>Level 3 plant:</color><color=red>5x max HP, 15x attack, nut-type plants are crush-proof</color>\n<color=blue>Starlight plant:</color><color=red>Turns the plant into a Starlight plant</color>\n<color=blue>Level 1 Starlight plant:</color><color=red>Turns the plant into a Starlight plant and gives it Level 1 plant traits</color>\n<color=blue>Level 2 Starlight plant:</color><color=red>Turns the plant into a Starlight plant and gives it Level 2 plant traits</color>\n<color=blue>Level 3 Starlight plant:</color><color=red>Turns the plant into a Starlight plant and gives it Level 3 plant traits</color>\n<color=blue>Weakness curse:</color><color=red>(light-blue plant), max HP /5, attack /10</color>\n\n<color=blue>Scrap enchant:</color><color=red>The plant card is scrapped and the enchant cost is refunded (very low chance)</color>\n<color=#3D1400>Friendly reminder: \"Never try to enchant the Enchanting Table, something very terrible will happen\"</color>\n");
	}
}
