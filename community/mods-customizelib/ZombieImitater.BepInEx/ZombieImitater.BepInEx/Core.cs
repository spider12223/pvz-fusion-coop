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

namespace ZombieImitater.BepInEx;

[BepInPlugin("salmon.zombieinitater", "ZombieImitater", "1.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly(), (string)null);
		ClassInjector.RegisterTypeInIl2Cpp<ZombieImitater>();
		ClassInjector.RegisterTypeInIl2Cpp<ClearCold>();
		Console.OutputEncoding = Encoding.UTF8;
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "zombieimitater");
		CustomCore.RegisterCustomPlant<Imitater, ZombieImitater>(((ID)(ZombieImitater.PlantID)), Extensions.GetAsset<GameObject>(assetBundle, "ZombieimitaterPrefab"), Extensions.GetAsset<GameObject>(assetBundle, "ZombieimitaterPreview"), new List<(int, int)>(), 0f, 0f, 0, 300, 30f, -500);
		CustomCore.RegisterCustomPlant<Imitater, ZombieImitater>(((ID)(ZombieImitater.PlantIDRed)), Extensions.GetAsset<GameObject>(assetBundle, "ZombieimitaterPrefabRed"), Extensions.GetAsset<GameObject>(assetBundle, "ZombieimitaterPreviewRed"), new List<(int, int)>(), 0f, 0f, 0, 300, 30f, -500);
		CustomCore.AddPlantAlmanacStrings(((ID)(ZombieImitater.PlantID)), "Zombie Imitator", "Blank face, cold and stiff; the source of the calamity has taken shape.\n\n<color=#3D1400>Art by: @林秋-AutumnLin</color>\n<color=#3D1400>Traits:</color><color=red>①Cannot be shoveled or moved by glove\n②Not targeted by zombies\n③1.5 s after entering, spawns a random zombie, or a special output\n④If the Zombie Imitator card disappears without being planted, a Zombie Imitator appears at random in the columns to the right of column five</color>\n<color=#3D1400>Probability details:</color>\n<color=red>Regular zombies (60%); Ultimate zombies (20%); Leader and Boss zombies (10%); special events (5%); Diamond Imitator (5%). Spawned zombies have random toughness of ×0.8 / ×1 / ×1.2</color>\n<color=#3D1400>Event details:</color>\n<color=red>①Gain a trait: zombie trait (80%); normal trait (10%); Strong-Ultimate trait (10%)\n②Spawns a Diamond Imitator</color>\n<color=#3D1400>Special enhancements:</color><color=red>①<Boss>Zombie King Dr. Zomboss: HP ×100, immune to chill and freeze\n②<Boss>Golden Zombie King Dr. Zomboss: HP ×100, immune to chill and freeze\n③<Boss>Black Olive Marshal: HP ×15\n④<Boss>Black Olive General: HP ×15\n⑤<Boss>Stage Tour Bus: HP ×15</color>\n\n<color=#3D1400>The Zombie Imitator has won the 'Zombie and Me: Almost the Same' contest several times, and no other plant comes close to his skill at disguise. \"Once, I met a plant whose disguise was as good as mine. The judges were about to declare us tied for first. That's when I did something that won me first place and made them lose the will to challenge me again. That was the last edition of that contest,\" the Zombie Imitator said, looking at the plants below. \"I walked out of the arena and faced the horde, and they didn't bite me.\"</color>\n\n<color=#955300>Price:</color><color=red>-500</color>\n<color=#955300>Cooldown:</color><color=red>30 s</color>");
		CustomCore.AddPlantAlmanacStrings(((ID)(ZombieImitater.PlantIDRed)), "Red-Eyed Zombie Imitator", "Eyes stained with blood; calamity approaches.\n\n<color=#3D1400>Art by: @林秋-AutumnLin</color>\n<color=#3D1400>Usage condition:</color><color=red>When planting a Zombie Imitator, 50% chance to mutate</color>\n<color=#3D1400>Traits:</color><color=red>Has all the traits of the Zombie Imitator</color>\n\n<color=#3D1400>The Red-Eyed Zombie Imitator's eyes were actually the prize for the winner of the last 'Zombie and Me: Almost the Same' contest. They say these colored contact lenses are the real deal.</color>\n\n<color=#955300>Price:</color><color=red>-500</color>\n<color=#955300>Cooldown:</color><color=red>30 s</color>");
		CustomCore.RegisterCustomCardToColorfulCards(((ID)(ZombieImitater.PlantID)), 14);
	}
}
