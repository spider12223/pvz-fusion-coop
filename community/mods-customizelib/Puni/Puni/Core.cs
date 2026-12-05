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

namespace Puni;

[BepInPlugin("Puni", "Puni", "1.0.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		Console.OutputEncoding = Encoding.UTF8;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly(), (string)null);
		ClassInjector.RegisterTypeInIl2Cpp<Puni>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "puni");
		CustomCore.RegisterCustomPlant<WallNut, Puni>(Puni.PlantID, Extensions.GetAsset<GameObject>(assetBundle, "PuniPrefab"), Extensions.GetAsset<GameObject>(assetBundle, "PuniPreview"), new List<(int, int)>(), 0f, 1f, 0, 1000000, 20f, 50000);
		CustomCore.TypeMgrExtra.IsTallNut.Add((PlantType)Puni.PlantID);
		CustomCore.TypeMgrExtra.UncrashablePlants.Add((PlantType)Puni.PlantID);
		CustomCore.AddPlantAlmanacStrings(Puni.PlantID, "Puni(" + Puni.PlantID + ")", "Puni from the Sair universe brings its seven seals\n<color=red>Has a tiny chance to transform into</color><color=purple>Starlight Puni</color>\n<color=red>Limit 1 on the field</color>\n\n<color=#3D1400>Author:</color><color=red>Murong Guqing</color>\n<color=#3D1400>Toughness:</color><color=red>1000000</color>\n<color=#3D1400>Traits:</color><color=red>Comes with seven seals, each with its own effect; click them in-game to view</color>\n\n<color=red>Seals:</color>\n<color=purple>Void Seal:</color><color=red>Bite damage taken is fixed at 1</color>\n<color=purple>Element Seal:</color><color=red>When bitten, randomly inflicts one of [Overheat/Slow/Freeze/Ember/Garlic Poison/Teleport] on the biter</color>\n<color=purple>Energy Seal:</color><color=red>Spawns an Ultimate plant at a random spot on the field every 180 s</color>\n<color=purple>Life Seal:</color><color=red>Restores 2000 HP every 30 s</color>\n<color=purple>Rebirth Seal:</color><color=red>Grants a shield equal to max HP</color>\n<color=purple>Eternity Seal:</color><color=red>Checks every 30 s; if HP is below 2000, it is fully restored</color>\n<color=purple>Holiness Seal:</color><color=red>Grants all plants 6 s invincibility every 300 s</color>\n\n<color=red>Starlight Puni</color>\n<color=blue>After all seven seals are lifted, Puni's true form appears</color>\n\n<color=purple>Puni True Form:</color><color=red>Has all effects of the seven seals</color>\n\n<color=#3D1400>No one knows where it comes from or when it was born, for its power can warp space. It is too strong to detect; perhaps it is only a legend.</color>\n\n<color=red>Note: never shovel up Puni, or the consequences are on you!!!</color>\n\n");
		AssetBundle.UnloadAllAssetBundles(false);
		AssetBundle assetBundle2 = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "puniii");
		CustomCore.RegisterCustomPlantSkin<WallNut, Puni>(Puni.PlantID, Extensions.GetAsset<GameObject>(assetBundle2, "PuniPrefab"), Extensions.GetAsset<GameObject>(assetBundle2, "PuniPreview"), new List<(int, int)>(), 0f, 1f, 0, 1000000, 20f, 50000, (List<(BulletType, List<GameObject>)>)null);
		ClassInjector.RegisterTypeInIl2Cpp<Sls>();
		AssetBundle.UnloadAllAssetBundles(false);
		AssetBundle assetBundle3 = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "punii");
		CustomCore.RegisterCustomPlant<WallNut, Sls>(Sls.PlantID, Extensions.GetAsset<GameObject>(assetBundle3, "PuniPrefab"), Extensions.GetAsset<GameObject>(assetBundle3, "PuniPreview"), new List<(int, int)>(), 0f, 1f, 0, 1000000, 20f, 50000);
		CustomCore.TypeMgrExtra.IsTallNut.Add((PlantType)Sls.PlantID);
		CustomCore.TypeMgrExtra.UncrashablePlants.Add((PlantType)Sls.PlantID);
		CustomCore.RegisterCustomUseFertilizeOnPlantEvent((PlantType)Sls.PlantID, (Action<Plant>)Sls.text);
		CustomCore.AddPlantAlmanacStrings(Sls.PlantID, "Solensen(" + Sls.PlantID + ")", "A disaster star from the demon realm, Puni's reflection\n<color=blue>When Puni appears, it may take its place</color>\n<color=red>Has a tiny chance to transform into</color><color=purple>Starlight Solensen</color>\n<color=red>Cannot be removed normally, but it has a surprise when it dies</color>\n\n<color=#3D1400>Author:</color><color=red>Murong Guqing</color>\n<color=#3D1400>Toughness:</color><color=red>1000000 (HP actually does nothing to it)</color>\n<color=#3D1400>Traits:</color><color=red>Has 5 lives; every 15 s spawns random zombies in the last three columns (no Zombie Kings); click in-game to view Solensen's lives</color>\n\n<color=red>Starlight Solensen</color>\n<color=blue>Has 7 lives; every 10 s spawns random zombies in the last six columns, with a chance of Zombie Kings; click in-game to view Starlight Solensen's lives</color>\n\n<color=#3D1400>Light and dark are two poles. When your eyes grow used to the night, they no longer adapt to the light. You only imagine the cruelty of darkness falling, never the stillness when darkness spreads. When light first shone, did it not sting your eyes? Of the countless changes in the universe, which did not come with destruction and rebuilding?</color>\n\n<color=red>Note: all Solensen on the field share lives; if one dies, the others are automatically restored to full lives</color>\n\n<color=red>Friendly reminder: Solensen became the apprentice of the zombie Crimson Lotus upon arrival, so it inherited one weakness (explore it yourself)</color>\n\n");
		AssetBundle.UnloadAllAssetBundles(false);
		AssetBundle assetBundle4 = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "puniiii");
		CustomCore.RegisterCustomPlantSkin<WallNut, Sls>(Sls.PlantID, Extensions.GetAsset<GameObject>(assetBundle4, "PuniPrefab"), Extensions.GetAsset<GameObject>(assetBundle4, "PuniPreview"), new List<(int, int)>(), 0f, 1f, 0, 1000000, 20f, 50000, (List<(BulletType, List<GameObject>)>)null);
		ClassInjector.RegisterTypeInIl2Cpp<Fy>();
		AssetBundle.UnloadAllAssetBundles(false);
		AssetBundle assetBundle5 = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "puniiiii");
		CustomCore.RegisterCustomPlant<WallNut, Fy>(Fy.PlantID, Extensions.GetAsset<GameObject>(assetBundle5, "PuniPrefab"), Extensions.GetAsset<GameObject>(assetBundle5, "PuniPreview"), new List<(int, int)>(), 0f, 1f, 0, Fy.i(), 20f, 50000);
		CustomCore.TypeMgrExtra.IsTallNut.Add((PlantType)Fy.PlantID);
		CustomCore.TypeMgrExtra.UncrashablePlants.Add((PlantType)Fy.PlantID);
		CustomCore.AddPlantAlmanacStrings(Fy.PlantID, "Puni Juvenile(" + Fy.PlantID + ")", "The juvenile form of Puni's true form\n<color=red>Has a tiny chance to transform into</color><color=purple>Starlight Puni Juvenile</color>\n<color=#3D1400>Author:</color><color=red>Murong Guqing</color>\n<color=#3D1400>Toughness:</color><color=red>5000</color>\n<color=#3D1400>Traits:</color><color=red>Has all effects of Puni's seven seals</color>\n\n<color=red>Starlight Puni Juvenile</color>\n<color=#3D1400>Toughness:</color><color=red>10000</color>\n<color=#3D1400>Traits:</color><color=red>Has all effects of Puni's seven seals</color>\n\n<color=#3D1400>No one knows where it comes from or when it was born, for its power can warp space. It is too strong to detect; perhaps it is only a legend.</color>\n\n");
	}
}
