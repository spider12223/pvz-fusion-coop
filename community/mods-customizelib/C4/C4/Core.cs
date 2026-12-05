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

namespace C4;

[BepInPlugin("C4", "C4", "1.0.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		Console.OutputEncoding = Encoding.UTF8;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly(), (string)null);
		ClassInjector.RegisterTypeInIl2Cpp<C4>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "c4");
		CustomCore.RegisterCustomPlant<WallNut, C4>(C4.PlantID, Extensions.GetAsset<GameObject>(assetBundle, "C4Prefab"), Extensions.GetAsset<GameObject>(assetBundle, "C4Preview"), new List<(int, int)>(), 1.5f, 0f, 99999999, 1000000, 15f, 375);
		CustomCore.TypeMgrExtra.IsFirePlant.Add((PlantType)C4.PlantID);
		CustomCore.TypeMgrExtra.IsTallNut.Add((PlantType)C4.PlantID);
		CustomCore.TypeMgrExtra.UncrashablePlants.Add((PlantType)C4.PlantID);
		CustomCore.RegisterCustomCardToColorfulCards((PlantType)C4.PlantID, 1);
		CustomCore.AddPlantAlmanacStrings(C4.PlantID, "C4 Bomb(" + C4.PlantID + ")", "BOOM!!!</color>\n\n<color=#3D1400>Author:</color><color=red>慕容孤晴</color>\n<color=#3D1400>Lead designer:</color><color=red>天才小菜菜</color>\n<color=#3D1400>Toughness:</color><color=red>1000000</color>\n<color=#3D1400>Properties:</color><color=red>Cannot be shoveled, immune to crush, immune to silence, tall-nut</color>\n<color=#3D1400>Traits:</color><color=red>On entry, enters a 5 s install mode, then a 10 s defuse window; then an event triggers depending on whether the defuse succeeded</color>\n<color=#3D1400>Install mode:</color><color=red>When the timer ends, a mine is planted on a random tile on the field. Moving the plant off that tile during the defuse window counts as a successful defuse; otherwise it fails</color>\n<color=#3D1400>Defuse success:</color><color=red>Randomly triggers an event (plant max HP ×100 in the 3×3 blast area / drops 5 Imitator cards / drops 2 Fish Ball cards / drops a level 1/2/3 plant card / drops a plant card with a 1000 shield / large sun / large money / drops a Charm Zombie card)</color>\n<color=#3D1400>Defuse failure:</color><color=red>Clears plants in the 3×3 blast area and leaves a crater at the blast site</color>\n\n<color=red>Note:</color><color=blue>Charm Zombie cards dropped by a successful defuse do not disappear on their own</color>\n\n<color=#3D1400>Ding-ding... ding-ding... ding-ding... BOOM!!!</color>\n");
	}
}
