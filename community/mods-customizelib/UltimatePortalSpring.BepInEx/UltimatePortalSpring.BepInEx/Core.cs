using Object = UnityEngine.Object;
using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using BepInEx;
using CustomizeLib.MelonLoader;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;
using UnityEngine.Rendering;

namespace UltimatePortalSpring.BepInEx;

[BepInPlugin("salmon.ultimateportalspring", "UltimatePortalSpring", "1.0")]
public class Core : CorePlugin
{
	public override void OnStart()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Invalid comparison between Unknown and I4
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		AssetBundle assetBundle = CustomCore.GetAssetBundle(Tools.GetAssembly(), "ultimateportalspring");
		CustomCore.RegisterCustomPlant<UltimateSpring, UltimatePortalSpring>(((ID)(UltimatePortalSpring.PlantID)), Extensions.GetAsset<GameObject>(assetBundle, "UltimatePortalSpringPrefab"), Extensions.GetAsset<GameObject>(assetBundle, "UltimatePortalSpringPreview"), GeneralExtensions.ToIntegerList<PlantType, PlantType>(new List<(PlantType, PlantType)> { ((PlantType)940, (PlantType)214) }), 0f, 0f, 300, 3000, 7.5f, 500);
		CustomCore.RegisterCustomPlantSkin<UltimateSpring, UltimatePortalSpring>(((ID)(UltimatePortalSpring.PlantID)), Extensions.GetAsset<GameObject>(assetBundle, "UltimatePortalSpringSkinPrefab"), Extensions.GetAsset<GameObject>(assetBundle, "UltimatePortalSpringSkinPreview"), GeneralExtensions.ToIntegerList<PlantType, PlantType>(new List<(PlantType, PlantType)> { ((PlantType)940, (PlantType)214) }), 0f, 0f, 300, 3000, 7.5f, 500, (List<(BulletType, List<GameObject>)>)null);
		CustomCore.AddPlantAlmanacStrings(((ID)(UltimatePortalSpring.PlantID)), "Ultimate Fire God Black Hole Shroom", "Launches a black hole full of spacetime power that keeps pulling zombies in and grants them teleport status.\n<color=#0000FF>Fan-made variant of the Ultimate Fire God Puff-shroom</color>\n\n<color=#3D1400>Art by: @林秋-AutumnLin</color>\n<color=#3D1400>Conversion recipe:</color><color=red>Buckethead ←→ Time-Space Fragment</color>\n<color=#3D1400>Toughness:</color><color=red>3000</color>\n<color=#3D1400>Damage:</color><color=red>300</color>\n<color=#3D1400>Target range:</color><color=red>4.5 tiles ahead</color>\n<color=#3D1400>Traits:</color><color=red>① Can be clicked to fire manually, damage ×2\n② While charging, extends the Ultimate black hole's duration by (1 + charge time ×10%) times; charge cap 30 s\n③ After firing, the black hole grows by (1 + charge time ×10%), max 400%\n④ After firing, rests 1.5 s, then launches an Ultimate black hole seed; on hit, creates an Ultimate black hole</color>\n<color=#3D1400>Ultimate black hole:</color><color=red>① Lasts 2.5 s; pulls zombies within a 1.5-tile radius, slowing them by 25%-80%, and keeps moving zombies toward the center; the farther away, the stronger the pull\n② Every 1 s, gives zombies in range 0.5 s of teleport status; deals 300 damage to Leader zombies\n③ Absorbs bullets of the Ultimate Time-Space Puff-shroom within a 1.5-tile radius; each absorbed bullet grows the hole by an extra 10%\n④ When it ends, it collapses, dealing 7200 ash damage within a 1.5-tile radius; if it has existed for 5 s, damage and radius ×5</color>\n<color=#3D1400>Buff 1:</color><color=red>Calm and composed: charge speed and charge cap ×3</color>\n<color=#3D1400>Buff 2:</color><color=red>Trying to swim in the fire sea: black hole pull effect doubled</color>\n\n<color=#3D1400>\"You once had a job. Why did you leave?\" the reporter asked. The Ultimate Fire God Black Hole Shroom replied, \"I really did love that job. I love gardening, sleeping in the flower beds, living with repaired plants. But I can't control the black hole on my head. As you can see, it pulls in everything nearby, and it ruined my job!\" The reporter, unhurried, handed over an application form. \"As it happens, I have another job here. It's not the one you like, but only you can do it.\" After that, the Lost Property Detective Agency welcomed its own 'Jerusalem.'</color>");
		CustomCore.RegisterCustomBullet<Bullet_springMelon>(((ID)(UltimatePortalSpring.BulletID)), Extensions.GetAsset<GameObject>(assetBundle, "Bullet_portalSpringMelon"));
		CustomCore.RegisterCustomParticle(((ID)(UltimatePortalSpring.BombID)), Extensions.GetAsset<GameObject>(assetBundle, "PortalBombCloud"));
		CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)940, (BucketType)11, ((ID)(UltimatePortalSpring.PlantID)));
		CustomCore.AddFusion(940, ((ID)(UltimatePortalSpring.PlantID)), 225);
		CustomCore.RegisterCustomUseItemOnPlantEvent(((ID)(UltimatePortalSpring.PlantID)), (BucketType)1, (PlantType)940);
		Extensions.GetAsset<GameObject>(assetBundle, "Doom_portal").AddComponent<PortalDoom>();
		CustomCore.RegisterCustomParticle(((ID)(UltimatePortalSpring.DoomID)), Extensions.GetAsset<GameObject>(assetBundle, "Doom_portal"));
		UltimatePortalSpring.target = Extensions.GetAsset<GameObject>(assetBundle, "target_portal");
		UltimatePortalSpring.hole = Extensions.GetAsset<GameObject>(assetBundle, "BlackHole_portal");
		UltimatePortalSpring.hole.AddComponent<PortalHole>();
		CustomCore.TypeMgrExtra.IsMagnetPlants.Add(((ID)(UltimatePortalSpring.PlantID)));
		CustomCore.TypeMgrExtra.IsFirePlant.Add(((ID)(UltimatePortalSpring.PlantID)));
		BucketType[] values = Enum.GetValues<BucketType>();
		foreach (BucketType val in values)
		{
			if ((int)val != 1)
			{
				CustomCore.RegisterCustomUseItemOnPlantEvent(((ID)(UltimatePortalSpring.PlantID)), val, (Action<Plant>)((Plant p) =>
				{
					p.Recover(500f, (DamageType)0, true, false);
				}));
			}
		}
		ClassInjector.RegisterTypeInIl2Cpp<UltimatePortalSpringConfig>();
		ClassInjector.RegisterTypeInIl2Cpp<UniqueUpgrade>();
	}

	public static void SetLayer(Transform transform, string layer)
	{
		SpriteRenderer component = ((Component)transform).GetComponent<SpriteRenderer>();
		if ((Object)(object)component != (Object)null)
		{
			((Renderer)component).sortingLayerName = layer;
		}
		SortingGroup component2 = ((Component)transform).GetComponent<SortingGroup>();
		if ((Object)(object)component2 != (Object)null)
		{
			component2.sortingLayerName = layer;
		}
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);
			SpriteRenderer component3 = ((Component)child).GetComponent<SpriteRenderer>();
			if ((Object)(object)component3 != (Object)null)
			{
				((Renderer)component3).sortingLayerName = layer;
			}
			SortingGroup component4 = ((Component)child).GetComponent<SortingGroup>();
			if ((Object)(object)component4 != (Object)null)
			{
				component4.sortingLayerName = layer;
			}
			SetLayer(child, layer);
		}
	}
}
