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

namespace Changes;

[BepInPlugin("Changes", "Changes", "1.0.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		Console.OutputEncoding = Encoding.UTF8;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly(), (string)null);
		ClassInjector.RegisterTypeInIl2Cpp<Changes>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "change");
		CustomCore.RegisterCustomPlant<WallNut, Changes>(Changes.PlantID, Extensions.GetAsset<GameObject>(assetBundle, "ChangesPrefab"), Extensions.GetAsset<GameObject>(assetBundle, "ChangesPreview"), new List<(int, int)>(), 0f, 1f, 0, 8000, 15f, 50);
		CustomCore.TypeMgrExtra.UncrashablePlants.Add((PlantType)Changes.PlantID);
		CustomCore.RegisterCustomCardToColorfulCards((PlantType)Changes.PlantID, 1);
		CustomCore.TypeMgrExtra.FlyingPlants.Add((PlantType)Changes.PlantID);
		CustomCore.AddPlantAlmanacStrings(Changes.PlantID, "Luck Module (" + Changes.PlantID + ")", "Change your luck!\n\n<color=#3D1400>Author:</color><color=red>Murong Guqing</color>\n<color=#3D1400>Trait:</color><color=red>1‰ drop when a zombie dies</color>\n\n<color=#3D1400>Feature:</color><color=red>Randomly triggers one of the following effects</color>\n<color=blue>60%:</color><color=red>Nothing happens</color>\n<color=blue>10%:</color><color=red>Randomly transform zombies on the field (Zomboss unaffected; zombies with max HP under 5M become 5M; max HP above 5M sets HP to 5M; HP under 5M unchanged)</color>\n<color=blue>7%:</color><color=red>Randomly change zombie HP on the field (Zomboss: 5M~25M / other zombies: 10K~50K / armor: 500)</color>\n<color=blue>4.9%:</color><color=red>Randomly change sun (0~1.5k)</color>\n<color=blue>4.9%:</color><color=red>Randomly change money (0~20K)</color>\n<color=blue>4%:</color><color=red>All plants on the field reset</color>\n<color=blue>2%:</color><color=red>All plants on the field weakened (turn blue, HP /5, ATK /10, stackable)</color>\n<color=blue>2%:</color><color=red>All plants on the field gain 2000 shield</color>\n<color=blue>2%:</color><color=red>All plants on the field enraged (turn purple, HP x3, ATK x5)</color>\n<color=blue>1%:</color><color=red>All plants on the field reach level 3</color>\n<color=blue>1%:</color><color=red>All plants on the field become Starlight</color>\n<color=blue>1%:</color><color=red>Each plant on the field has a 1/4 chance to be removed</color>\n<color=blue>0.1%:</color><color=red>Slay all zombies on the field</color>\n<color=blue>0.1%:</color><color=red>Zomboss incoming</color>\n<color=red>Caution:</color><color=blue>Randomly transforming zombies and slaying all zombies weaken some custom zombies</color>\n<color=red>Reminder:</color><color=blue>Randomly transforming zombies may make the zombies on the field keep multiplying</color>\n\n<color=#3D1400>Sometimes luck is part of strength too.</color>\n");
	}
}
