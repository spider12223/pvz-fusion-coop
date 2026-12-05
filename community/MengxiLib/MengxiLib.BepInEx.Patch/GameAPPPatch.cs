using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem.Collections.Generic;
using MengxiLib.MelonLoader.ToolInterfaces;
using UnityEngine;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPriority(0)]
[HarmonyPatch(typeof(GameAPP))]
public static class GameAPPPatch
{
	[HarmonyPatch("Awake")]
	[HarmonyPostfix]
	public static void PostAwake()
	{
		InterfaceCreator.InitInstance();
	}

	[HarmonyPatch("Start")]
	[HarmonyPostfix]
	public static void PostStart(GameAPP __instance)
	{
		if (!PatchMgr.TravelData.load)
		{
			PatchMgr.TravelData.SetBuffArr();
			PatchMgr.TravelData.load = true;
		}
		((MonoBehaviour)(object)__instance).StartCoroutine(CoreTools.Init());
		EventListenr.Trigger(ListenerType.OnGameLaunch);
	}

	[HarmonyPatch("LoadResources")]
	[HarmonyPrefix]
	public static void Prefix()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_040c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_0431: Unknown result type (might be due to invalid IL or missing references)
		//IL_0536: Unknown result type (might be due to invalid IL or missing references)
		//IL_0547: Expected I4, but got Unknown
		//IL_0553: Unknown result type (might be due to invalid IL or missing references)
		//IL_0570: Unknown result type (might be due to invalid IL or missing references)
		//IL_0588: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d9: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (CustomCore.CustomSprites.Count > 0 && CustomCore.CustomSprites.Keys.DefaultIfEmpty().Max() + 1 >= GameAPP.spritePrefab.Length)
			{
				GameAPP.spritePrefab = new Il2CppReferenceArray<Sprite>((long)CustomCore.CustomSprites.Keys.Max() + 1L);
			}
		}
		catch (InvalidOperationException)
		{
		}
		foreach (System.Collections.Generic.KeyValuePair<PlantType, CustomPlantData> customPlant in CustomCore.CustomPlants)
		{
			GameAPP.resourcesManager.plantPrefabs[customPlant.Key] = customPlant.Value.Prefab;
			GameAPP.resourcesManager.plantPrefabs[customPlant.Key].tag = "Plant";
			if (!GameAPP.resourcesManager.allPlants.Contains(customPlant.Key))
			{
				GameAPP.resourcesManager.allPlants.Add(customPlant.Key);
			}
			if (customPlant.Value.PlantData != null)
			{
				PlantDataManager.PlantData_Default[customPlant.Key] = customPlant.Value.PlantData;
			}
			GameAPP.resourcesManager.plantPreviews[customPlant.Key] = customPlant.Value.Preview;
			GameAPP.resourcesManager.plantPreviews[customPlant.Key].tag = "Preview";
			if (!PlantDataManager.unlocked.ContainsKey(customPlant.Key))
			{
				PlantDataManager.unlocked.Add(customPlant.Key, value: false);
			}
		}
		foreach (var customFusion in CustomCore.CustomFusions)
		{
			MixData.AddOrderedRecipe((PlantType)customFusion.Item2, (PlantType)customFusion.Item3, (PlantType)customFusion.Item1);
		}
		foreach (System.Collections.Generic.KeyValuePair<ZombieType, (GameObject, Sprite, ZombieDataManager.ZombieData)> customZombie in CustomCore.CustomZombies)
		{
			if (!GameAPP.resourcesManager.allZombieTypes.Contains(customZombie.Key))
			{
				GameAPP.resourcesManager.allZombieTypes.Add(customZombie.Key);
			}
			GameAPP.resourcesManager.zombiePrefabs[customZombie.Key] = customZombie.Value.Item1;
			GameAPP.resourcesManager.zombiePrefabs[customZombie.Key].layer = LayerMask.NameToLayer("Zombie");
			GameAPP.resourcesManager.zombiePrefabs[customZombie.Key].tag = "Zombie";
			if (!InitZombieList.allowAllzombies.Contains(customZombie.Key))
			{
				InitZombieList.allowAllzombies.Add(customZombie.Key);
			}
			if (customZombie.Value.Item2 != null)
			{
				GameAPP.resourcesManager.zombieSprites[customZombie.Key] = customZombie.Value.Item2;
			}
		}
		foreach (System.Collections.Generic.KeyValuePair<BulletType, GameObject> customBullet in CustomCore.CustomBullets)
		{
			GameAPP.resourcesManager.bulletPrefabs[customBullet.Key] = customBullet.Value;
			if (!GameAPP.resourcesManager.allBullets.Contains(customBullet.Key))
			{
				GameAPP.resourcesManager.allBullets.Add(customBullet.Key);
			}
		}
		foreach (var (val2, list2) in CustomCore.CustomSkinBullet)
		{
			foreach (var (val3, gameObject) in list2)
			{
				if (gameObject == null)
				{
					continue;
				}
				foreach (Component component2 in GameAPP.resourcesManager.bulletPrefabs[val2].GetComponents<Component>())
				{
					if (gameObject != null && !gameObject.TryGetComponent(component2.GetIl2CppType(), out var component) && component == null)
					{
						gameObject.AddComponent(component2.GetIl2CppType());
					}
				}
				gameObject.GetComponent<Bullet>().theBulletType = val2;
				GameAPP.resourcesManager.bulletPrefabs[val3] = gameObject;
				if (!GameAPP.resourcesManager.allBullets.Contains(val3))
				{
					GameAPP.resourcesManager.allBullets.Add(val3);
				}
			}
		}
		foreach (System.Collections.Generic.KeyValuePair<ParticleType, GameObject> customParticle in CustomCore.CustomParticles)
		{
			GameAPP.resourcesManager.particlePrefabs[customParticle.Key] = customParticle.Value;
			if (!GameAPP.resourcesManager.allParticles.Contains(customParticle.Key))
			{
				GameAPP.resourcesManager.allParticles.Add(customParticle.Key);
			}
		}
		foreach (System.Collections.Generic.KeyValuePair<int, Sprite> customSprite in CustomCore.CustomSprites)
		{
			GameAPP.spritePrefab[customSprite.Key] = customSprite.Value;
		}
		System.Collections.Generic.Dictionary<(PlantType pt, BulletType oriBulletType, int), System.Collections.Generic.List<BulletType>> dictionary = CustomCore.CustomBulletsSkinID.ToDictionary((System.Collections.Generic.KeyValuePair<(PlantType pt, BulletType oriBulletType, int index), System.Collections.Generic.List<BulletType>> kvp) =>
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			Il2CppSystem.Collections.Generic.List<GameObject> value;
			return (pt: kvp.Key.pt, oriBulletType: kvp.Key.oriBulletType, kvp.Key.index + (GameAPP.resourcesManager._plantPrefabs.TryGetValue(kvp.Key.pt, out value) ? value.Count : 0));
		}, (System.Collections.Generic.KeyValuePair<(PlantType pt, BulletType oriBulletType, int index), System.Collections.Generic.List<BulletType>> kvp) => kvp.Value);
		CustomCore.CustomBulletsSkinID.Clear();
		foreach (System.Collections.Generic.KeyValuePair<(PlantType, BulletType, int), System.Collections.Generic.List<BulletType>> item in dictionary)
		{
			CustomCore.CustomBulletsSkinID[item.Key] = item.Value;
		}
		((MonoBehaviour)(object)GameAPP.Instance).StartCoroutine(PatchMgr.RegisterSkin());
	}

	[HarmonyPatch("LoadResources")]
	[HarmonyPostfix]
	public static void PostLoadResources()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		int num2 = 0;
		foreach (System.Collections.Generic.KeyValuePair<int, AudioClip> customSound in CustomCore.CustomSounds)
		{
			SoundType key = (SoundType)customSound.Key;
			if (GameAPP.soundManager.sounds.ContainsKey(key))
			{
				num++;
			}
			GameAPP.soundManager.sounds[key] = customSound.Value;
		}
		foreach (System.Collections.Generic.KeyValuePair<MusicType, AudioClip> customMusic in CustomCore.CustomMusics)
		{
			if (GameAPP.soundManager.musics.ContainsKey(customMusic.Key))
			{
				num2++;
			}
			GameAPP.soundManager.musics[customMusic.Key] = customMusic.Value;
			SoundManager.MusicNames[customMusic.Key] = ((object)customMusic.Key/*cast due to constrained. prefix*/).ToString();
		}
		if (num > 0 || num2 > 0)
		{
			CustomCore.Instance.Value.Log.LogWarning($"[共存保护] 音效/音乐注册覆盖了已存在的键（音效 {num} 个、音乐 {num2} 个）。" + "若同时装载了别的模组或另一个前置库，说明存在同名键；本库按「本库后写优先」处理。");
		}
	}
}
