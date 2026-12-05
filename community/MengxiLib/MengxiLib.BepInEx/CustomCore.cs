using Lawnf = Il2Cpp.Lawnf;
using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using Il2CppAlmanacData;
using BepInEx;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using Il2CppCore;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using Il2CppSystem;
using MengxiLib.MelonLoader.Ext.SystemExt;
using MengxiLib.MelonLoader.ExtensionData.Basic;
using MengxiLib.MelonLoader.ExtensionData.Unity;
using MengxiLib.MelonLoader.Extra.PlantExtra.IPlantEvent;
using MengxiLib.MelonLoader.LoadEvent;
using MengxiLib.MelonLoader.Patch;
using MengxiLib.MelonLoader.UnmanagedTools;
using UnityEngine;

namespace MengxiLib.MelonLoader;

[BepInPlugin("mengxi.pvz.lib", "MengxiPVZLib", "4.0.5")]
public class CustomCore : BasePlugin
{
	public static class TypeMgrExtra
	{
		public static List<PlantType> BigNut { get; } = new List<PlantType>();

		public static List<ZombieType> BigZombie { get; } = new List<ZombieType>();

		public static List<PlantType> DoubleBoxPlants { get; } = new List<PlantType>();

		public static List<ZombieType> EliteZombie { get; } = new List<ZombieType>();

		public static List<ZombieType> DriverZombie { get; } = new List<ZombieType>();

		public static List<PlantType> FlyingPlants { get; } = new List<PlantType>();

		public static List<ZombieType> IsAirZombie { get; } = new List<ZombieType>();

		public static List<PlantType> IsCaltrop { get; } = new List<PlantType>();

		public static List<PlantType> IsCustomPlant { get; } = new List<PlantType>();

		public static List<PlantType> IsFirePlant { get; } = new List<PlantType>();

		public static List<PlantType> IsIcePlant { get; } = new List<PlantType>();

		public static List<PlantType> IsMagnetPlants { get; } = new List<PlantType>();

		public static List<PlantType> IsNut { get; } = new List<PlantType>();

		public static List<PlantType> IsPlantern { get; } = new List<PlantType>();

		public static List<PlantType> IsPot { get; } = new List<PlantType>();

		public static List<PlantType> IsPotatoMine { get; } = new List<PlantType>();

		public static List<PlantType> IsPuff { get; } = new List<PlantType>();

		public static List<PlantType> IsPumpkin { get; } = new List<PlantType>();

		public static List<PlantType> IsSmallRangeLantern { get; } = new List<PlantType>();

		public static List<PlantType> IsSpecialPlant { get; } = new List<PlantType>();

		public static List<PlantType> IsSpickRock { get; } = new List<PlantType>();

		public static List<PlantType> IsTallNut { get; } = new List<PlantType>();

		public static List<PlantType> IsTangkelp { get; } = new List<PlantType>();

		public static List<PlantType> IsWaterPlant { get; } = new List<PlantType>();

		public static List<ZombieType> NotRandomBungiZombie { get; } = new List<ZombieType>();

		public static List<ZombieType> NotRandomZombie { get; } = new List<ZombieType>();

		public static List<ZombieType> UltimateZombie { get; } = new List<ZombieType>();

		public static List<PlantType> UmbrellaPlants { get; } = new List<PlantType>();

		public static List<ZombieType> UselessHypnoZombie { get; } = new List<ZombieType>();

		public static List<ZombieType> WaterZombie { get; } = new List<ZombieType>();

		public static List<PlantType> UncrashablePlants { get; } = new List<PlantType>();

		public static Dictionary<PlantType, CardLevel> LevelPlants { get; } = new Dictionary<PlantType, CardLevel>();
	}

	public static class TypeMgrExtraSkin
	{
		public static Dictionary<PlantType, int> BigNut { get; } = new Dictionary<PlantType, int>();

		public static Dictionary<ZombieType, int> BigZombie { get; } = new Dictionary<ZombieType, int>();

		public static Dictionary<PlantType, int> DoubleBoxPlants { get; } = new Dictionary<PlantType, int>();

		public static Dictionary<ZombieType, int> EliteZombie { get; } = new Dictionary<ZombieType, int>();

		public static Dictionary<PlantType, int> FlyingPlants { get; } = new Dictionary<PlantType, int>();

		public static Dictionary<ZombieType, int> IsAirZombie { get; } = new Dictionary<ZombieType, int>();

		public static Dictionary<PlantType, int> IsCaltrop { get; } = new Dictionary<PlantType, int>();

		public static Dictionary<PlantType, int> IsCustomPlant { get; } = new Dictionary<PlantType, int>();

		public static Dictionary<PlantType, int> IsFirePlant { get; } = new Dictionary<PlantType, int>();

		public static Dictionary<PlantType, int> IsIcePlant { get; } = new Dictionary<PlantType, int>();

		public static Dictionary<PlantType, int> IsMagnetPlants { get; } = new Dictionary<PlantType, int>();

		public static Dictionary<PlantType, int> IsNut { get; } = new Dictionary<PlantType, int>();

		public static Dictionary<PlantType, int> IsPlantern { get; } = new Dictionary<PlantType, int>();

		public static Dictionary<PlantType, int> IsPot { get; } = new Dictionary<PlantType, int>();

		public static Dictionary<PlantType, int> IsPotatoMine { get; } = new Dictionary<PlantType, int>();

		public static Dictionary<PlantType, int> IsPuff { get; } = new Dictionary<PlantType, int>();

		public static Dictionary<PlantType, int> IsPumpkin { get; } = new Dictionary<PlantType, int>();

		public static Dictionary<PlantType, int> IsSmallRangeLantern { get; } = new Dictionary<PlantType, int>();

		public static Dictionary<PlantType, int> IsSpecialPlant { get; } = new Dictionary<PlantType, int>();

		public static Dictionary<PlantType, int> IsSpickRock { get; } = new Dictionary<PlantType, int>();

		public static Dictionary<PlantType, int> IsTallNut { get; } = new Dictionary<PlantType, int>();

		public static Dictionary<PlantType, int> IsTangkelp { get; } = new Dictionary<PlantType, int>();

		public static Dictionary<PlantType, int> IsWaterPlant { get; } = new Dictionary<PlantType, int>();

		public static Dictionary<ZombieType, int> NotRandomBungiZombie { get; } = new Dictionary<ZombieType, int>();

		public static Dictionary<ZombieType, int> NotRandomZombie { get; } = new Dictionary<ZombieType, int>();

		public static Dictionary<ZombieType, int> UltimateZombie { get; } = new Dictionary<ZombieType, int>();

		public static Dictionary<PlantType, int> UmbrellaPlants { get; } = new Dictionary<PlantType, int>();

		public static Dictionary<ZombieType, int> UselessHypnoZombie { get; } = new Dictionary<ZombieType, int>();

		public static Dictionary<ZombieType, int> WaterZombie { get; } = new Dictionary<ZombieType, int>();
	}

	public static class TypeMgrExtraSkinBackup
	{
		public static Dictionary<PlantType, int> BigNut { get; } = new Dictionary<PlantType, int>();

		public static Dictionary<ZombieType, int> BigZombie { get; } = new Dictionary<ZombieType, int>();

		public static Dictionary<PlantType, int> DoubleBoxPlants { get; } = new Dictionary<PlantType, int>();

		public static Dictionary<ZombieType, int> EliteZombie { get; } = new Dictionary<ZombieType, int>();

		public static Dictionary<PlantType, int> FlyingPlants { get; } = new Dictionary<PlantType, int>();

		public static Dictionary<ZombieType, int> IsAirZombie { get; } = new Dictionary<ZombieType, int>();

		public static Dictionary<PlantType, int> IsCaltrop { get; } = new Dictionary<PlantType, int>();

		public static Dictionary<PlantType, int> IsCustomPlant { get; } = new Dictionary<PlantType, int>();

		public static Dictionary<PlantType, int> IsFirePlant { get; } = new Dictionary<PlantType, int>();

		public static Dictionary<PlantType, int> IsIcePlant { get; } = new Dictionary<PlantType, int>();

		public static Dictionary<PlantType, int> IsMagnetPlants { get; } = new Dictionary<PlantType, int>();

		public static Dictionary<PlantType, int> IsNut { get; } = new Dictionary<PlantType, int>();

		public static Dictionary<PlantType, int> IsPlantern { get; } = new Dictionary<PlantType, int>();

		public static Dictionary<PlantType, int> IsPot { get; } = new Dictionary<PlantType, int>();

		public static Dictionary<PlantType, int> IsPotatoMine { get; } = new Dictionary<PlantType, int>();

		public static Dictionary<PlantType, int> IsPuff { get; } = new Dictionary<PlantType, int>();

		public static Dictionary<PlantType, int> IsPumpkin { get; } = new Dictionary<PlantType, int>();

		public static Dictionary<PlantType, int> IsSmallRangeLantern { get; } = new Dictionary<PlantType, int>();

		public static Dictionary<PlantType, int> IsSpecialPlant { get; } = new Dictionary<PlantType, int>();

		public static Dictionary<PlantType, int> IsSpickRock { get; } = new Dictionary<PlantType, int>();

		public static Dictionary<PlantType, int> IsTallNut { get; } = new Dictionary<PlantType, int>();

		public static Dictionary<PlantType, int> IsTangkelp { get; } = new Dictionary<PlantType, int>();

		public static Dictionary<PlantType, int> IsWaterPlant { get; } = new Dictionary<PlantType, int>();

		public static Dictionary<ZombieType, int> NotRandomBungiZombie { get; } = new Dictionary<ZombieType, int>();

		public static Dictionary<ZombieType, int> NotRandomZombie { get; } = new Dictionary<ZombieType, int>();

		public static Dictionary<ZombieType, int> UltimateZombie { get; } = new Dictionary<ZombieType, int>();

		public static Dictionary<PlantType, int> UmbrellaPlants { get; } = new Dictionary<PlantType, int>();

		public static Dictionary<ZombieType, int> UselessHypnoZombie { get; } = new Dictionary<ZombieType, int>();

		public static Dictionary<ZombieType, int> WaterZombie { get; } = new Dictionary<ZombieType, int>();
	}

	public const string PluginGuid = "mengxi.pvz.lib";

	private static bool _baseBuffConstraintChecked;

	public static List<CheckCardState> checkBehaviours = new List<CheckCardState>();

	public static int CustomBuffStartID = 17500;

	public static int CustomBulletSkinStartID = 2750;

	public static int RegisteredSkinBulletCount = 0;

	public static int CustomCherryStartID = 2000;

	public static ManualLogSource CLogger => CoreData.Logger?.Value;

	public static System.Lazy<CustomCore> Instance => new System.Lazy<CustomCore>(CoreData.Instance?.Value);

	public static Dictionary<int, (PlantType, string, System.Func<bool>, int)> CustomAdvancedBuffs { get; } = new Dictionary<int, (PlantType, string, System.Func<bool>, int)>();

	public static Dictionary<BulletType, GameObject> CustomBullets { get; } = new Dictionary<BulletType, GameObject>();

	public static Dictionary<int, (string, ZombieType, System.Func<bool>)> CustomDebuffs { get; } = new Dictionary<int, (string, ZombieType, System.Func<bool>)>();

	public static List<(int, int, int)> CustomFusions { get; } = new List<(int, int, int)>();

	public static List<CustomLevelData> CustomLevels { get; } = new List<CustomLevelData>();

	public static Dictionary<ParticleType, GameObject> CustomParticles { get; } = new Dictionary<ParticleType, GameObject>();

	public static Dictionary<PlantType, System.Action<Plant>> CustomPlantClicks { get; } = new Dictionary<PlantType, System.Action<Plant>>();

	public static Dictionary<PlantType, CustomPlantData> CustomPlants { get; } = new Dictionary<PlantType, CustomPlantData>();

	public static Dictionary<PlantType, List<CustomPlantData>> CustomPlantsSkin { get; } = new Dictionary<PlantType, List<CustomPlantData>>();

	public static Dictionary<PlantType, bool> CustomPlantsSkinActive { get; } = new Dictionary<PlantType, bool>();

	public static List<PlantType> CustomPlantTypes { get; } = new List<PlantType>();

	public static Dictionary<int, Sprite> CustomSprites { get; } = new Dictionary<int, Sprite>();

	public static Dictionary<int, (PlantType, string, int)> CustomUltimateBuffs { get; } = new Dictionary<int, (PlantType, string, int)>();

	public static Dictionary<(PlantType, BucketType), System.Action<Plant>> CustomUseItems { get; } = new Dictionary<(PlantType, BucketType), System.Action<Plant>>();

	public static Dictionary<PlantType, System.Action<Plant>> CustomUseFertilize { get; } = new Dictionary<PlantType, System.Action<Plant>>();

	public static Dictionary<PlantType, (List<System.Func<Transform?>>, int)> CustomCards { get; } = new Dictionary<PlantType, (List<System.Func<Transform>>, int)>();

	public static Dictionary<PlantType, (List<System.Func<Transform?>>, int)> CustomNormalCards { get; } = new Dictionary<PlantType, (List<System.Func<Transform>>, int)>();

	public static Dictionary<ZombieType, (GameObject, Sprite, ZombieDataManager.ZombieData)> CustomZombies { get; } = new Dictionary<ZombieType, (GameObject, Sprite, ZombieDataManager.ZombieData)>();

	public static List<ZombieType> CustomZombieTypes { get; } = new List<ZombieType>();

	public static Dictionary<PlantType, PlantAlmanac> PlantsAlmanac { get; } = new Dictionary<PlantType, PlantAlmanac>();

	public static Dictionary<PlantType, (string, string)?> PlantsSkinAlmanac { get; } = new Dictionary<PlantType, (string, string)?>();

	public static Dictionary<PlantType, (System.Func<Plant, int>, System.Action<Plant>, int)> SuperSkills { get; } = new Dictionary<PlantType, (System.Func<Plant, int>, System.Action<Plant>, int)>();

	public static Dictionary<ZombieType, (string?, string?, ZombieInfo?)> ZombiesAlmanac { get; } = new Dictionary<ZombieType, (string, string, ZombieInfo)>();

	public static Dictionary<(PlantType, PlantType, PlantType), (List<System.Action<Plant?, Plant?, Plant?>>, List<System.Action<Plant?, Plant?, Plant?>>)> CustomMixBombFusions { get; } = new Dictionary<(PlantType, PlantType, PlantType), (List<System.Action<Plant, Plant, Plant>>, List<System.Action<Plant, Plant, Plant>>)>();

	public static Dictionary<int, System.Action<Bullet>> CustomBulletMovingWay { get; } = new Dictionary<int, System.Action<Bullet>>();

	public static Dictionary<(BuffType, int), (int, int)> CustomBuffsLevel { get; } = new Dictionary<(BuffType, int), (int, int)>();

	public static Dictionary<(BuffType, int), int> CustomBuffIDMapping { get; } = new Dictionary<(BuffType, int), int>();

	public static List<PlantType> CustomUltimatePlants { get; } = new List<PlantType>();

	public static Dictionary<(BuffType, int), BuffBgType> CustomBuffsBg { get; } = new Dictionary<(BuffType, int), BuffBgType>();

	public static Dictionary<int, (PlantType, string, int)> CustomUnlockBuffs { get; } = new Dictionary<int, (PlantType, string, int)>();

	public static Dictionary<PlantType, int> CustomStrongUltimatePlants { get; } = new Dictionary<PlantType, int>();

	public static Dictionary<(PlantType, PlantType), List<(System.Action<Plant>, System.Func<Plant, bool>, CustomClickCardOnPlant)>> CustomClickCardOnPlantEvents { get; } = new Dictionary<(PlantType, PlantType), List<(System.Action<Plant>, System.Func<Plant, bool>, CustomClickCardOnPlant)>>();

	public static Dictionary<PlantType, List<int>> CustomStrongUltimatePlantBuffs { get; } = new Dictionary<PlantType, List<int>>();

	public static Dictionary<PlantType, (System.Func<bool>?, System.Action?, System.Action?)> CustomBanMix { get; } = new Dictionary<PlantType, (System.Func<bool>, System.Action, System.Action)>();

	public static Dictionary<(PlantType, PlantType), List<System.Action<Plant>>> CustomOnMixEvent { get; } = new Dictionary<(PlantType, PlantType), List<System.Action<Plant>>>();

	public static Dictionary<CherryBombType, GameObject> CustomCherrys { get; } = new Dictionary<CherryBombType, GameObject>();

	public static Dictionary<PlantType, List<(BuffType, int)>> CustomPlantInfo { get; } = new Dictionary<PlantType, List<(BuffType, int)>>();

	public static Dictionary<(BuffType, int), int> CustomBuffCost { get; } = new Dictionary<(BuffType, int), int>();

	public static Dictionary<string, AssetBundle> LoadedAssetBundles { get; } = new Dictionary<string, AssetBundle>();

	public static Dictionary<(PlantType, int), Dictionary<BulletType, List<BulletType>>> CustomBulletSkinReplace { get; } = new Dictionary<(PlantType, int), Dictionary<BulletType, List<BulletType>>>();

	public static Dictionary<(PlantType pt, BulletType oriBulletType, int index), List<BulletType>> CustomBulletsSkinID { get; } = new Dictionary<(PlantType, BulletType, int), List<BulletType>>();

	public static Dictionary<BulletType, List<(BulletType, GameObject?)>> CustomSkinBullet { get; } = new Dictionary<BulletType, List<(BulletType, GameObject)>>();

	public static Dictionary<PlantType, int> CustomSkinIndex { get; } = new Dictionary<PlantType, int>();

	public static Dictionary<PlantType, bool> EnableSkin { get; } = new Dictionary<PlantType, bool>();

	public static Dictionary<PlantType, List<int>> CustomPlantSkinIndex { get; } = new Dictionary<PlantType, List<int>>();

	public static List<AssetBundle> LoadedSkinAssetBundle { get; } = new List<AssetBundle>();

	public static Dictionary<PlantType, string> CustomPlantNames { get; } = new Dictionary<PlantType, string>();

	public static Dictionary<ZombieType, string> CustomZombieNames { get; } = new Dictionary<ZombieType, string>();

	public static Dictionary<(BuffType, int), string> CustomBuffText { get; } = new Dictionary<(BuffType, int), string>();

	public static Dictionary<(BuffType, int), PlantType> CustomBuffIcon { get; } = new Dictionary<(BuffType, int), PlantType>();

	public static Dictionary<int, AudioClip> CustomSounds { get; } = new Dictionary<int, AudioClip>();

	public static Dictionary<(BuffType, int), (string, PlantType, ZombieType)> CustomBuffs { get; } = new Dictionary<(BuffType, int), (string, PlantType, ZombieType)>();

	public static Dictionary<(BuffType, int), (AlmanacBuffType, PlantType, ZombieType)> CustomAlmanacBuffType { get; } = new Dictionary<(BuffType, int), (AlmanacBuffType, PlantType, ZombieType)>();

	public static Dictionary<Il2CppSystem.Type, string> CustomEndlessSaveData { get; } = new Dictionary<Il2CppSystem.Type, string>();

	public static Dictionary<PlantType, (PlantType? subType, object buff1, object buff2, bool isStrongUltimate)> CustomPlantInfos { get; } = new Dictionary<PlantType, (PlantType?, object, object, bool)>();

	public static Dictionary<MusicType, AudioClip> CustomMusics { get; } = new Dictionary<MusicType, AudioClip>();

	public static Dictionary<EffectType, System.Func<Entity, float, float, object>> CustomEffects { get; } = new Dictionary<EffectType, System.Func<Entity, float, float, object>>();

	public static Dictionary<BulletHitFilter, (bool igonreTeam, System.Func<Zombie, bool> func)> CustomBulletHitFilter { get; } = new Dictionary<BulletHitFilter, (bool, System.Func<Zombie, bool>)>();

	public static void AddPlantAlmanacStrings(int id, string name, string description)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		string name2 = name;
		if (!Regex.Match(name, "\\(\\d+\\)$").Success)
		{
			name2 = $"{name}({id})";
		}
		PlantsAlmanac.Add((PlantType)id, new PlantAlmanac
		{
			name = name2,
			info = description,
			plantType = (PlantType)id
		});
		string value = Regex.Replace(name, "[\\(（].*[\\)）]", "");
		CustomPlantNames.Add((PlantType)id, value);
	}

	public static void AddPlantAlmanacStrings(PlantType plantType, string name, string info, string introduce, int cost)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected I4, but got Unknown
		string name2 = name;
		if (!Regex.Match(name, "\\(\\d+\\)$").Success)
		{
			name2 = $"{name}({(int)plantType})";
		}
		PlantsAlmanac.Add(plantType, new PlantAlmanac
		{
			name = name2,
			info = info,
			introduce = introduce,
			cost = cost.ToString(),
			plantType = plantType
		});
		string value = Regex.Replace(name, "[\\(（].*[\\)）]", "");
		CustomPlantNames.Add(plantType, value);
	}

	public static void AddZombieAlmanacStrings(int id, string name, string description)
	{
		string item = name;
		if (!Regex.Match(name, "\\(\\d+\\)$").Success)
		{
			item = $"{name}({id})";
		}
		ZombiesAlmanac.Add((ZombieType)id, (item, description, null));
		string value = Regex.Replace(name, "[\\(（].*[\\)）]", "");
		CustomZombieNames.Add((ZombieType)id, value);
	}

	public static void AddZombieAlmanacStrings(int id, ZombieInfo info)
	{
		if (!Regex.Match(info.name, "\\(\\d+\\)$").Success)
		{
			info.name = $"{info.name}({id})";
		}
		ZombiesAlmanac.Add((ZombieType)id, (null, null, info));
		string value = Regex.Replace(info.name, "[\\(（].*[\\)）]", "");
		CustomZombieNames.Add((ZombieType)id, value);
	}

	public static AssetBundle GetAssetBundle(Assembly assembly, string name)
	{
		try
		{
			bool isEnabled = true;
			if (LoadedAssetBundles.TryGetValue(name, out AssetBundle value))
			{
				ManualLogSource log = Instance.Value.Log;
				log.LogInfo("Successfully load AssetBundle " + name + ".");
				return value;
			}
			using Stream stream = assembly.GetManifestResourceStream(assembly.FullName.Split(",")[0] + "." + name) ?? assembly.GetManifestResourceStream(name);
			using MemoryStream memoryStream = new MemoryStream();
			stream.CopyTo(memoryStream);
			AssetBundle assetBundle = AssetBundle.LoadFromMemory(memoryStream.ToArray());
			System.ArgumentNullException.ThrowIfNull(assetBundle, "ab");
			ManualLogSource log2 = Instance.Value.Log;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(31, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("Successfully load AssetBundle ");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(name);
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral(".");
			}
			log2.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			LoadedAssetBundles.Add(name, assetBundle);
			return assetBundle;
		}
		catch (System.Exception value2)
		{
			throw new System.ArgumentException($"Failed to load {name} \n{value2}");
		}
	}

	public static AssetBundle GetAssetBundle(string name)
	{
		return GetAssetBundle(System.Reflection.Assembly.GetCallingAssembly(), name);
	}

	public static AssetBundle GetAssetBundleFromPath(string path, string name)
	{
		try
		{
			bool isEnabled = true;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler;
			if (LoadedAssetBundles.TryGetValue(name, out AssetBundle value))
			{
				ManualLogSource log = Instance.Value.Log;
				bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(31, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral("Successfully load AssetBundle ");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(name);
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral(".");
				}
				log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
				return value;
			}
			AssetBundleCreateRequest assetBundleCreateRequest = AssetBundle.LoadFromFileAsync(path);
			ManualLogSource log2 = Instance.Value.Log;
			bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(31, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("Successfully load AssetBundle ");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(name);
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral(".");
			}
			log2.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			LoadedAssetBundles.Add(name, assetBundleCreateRequest.assetBundle);
			return assetBundleCreateRequest.assetBundle;
		}
		catch (System.Exception value2)
		{
			throw new System.ArgumentException($"Failed to load {name} \n{value2}");
		}
	}

	public static void PlaySound(AudioClip audio, float volume = 1f)
	{
		GameObject gameObject = new GameObject("SoundPlayer");
		AudioSource audioSource = gameObject.AddComponent<AudioSource>();
		gameObject.AddComponent<SoundCtrl>();
		audioSource.clip = audio;
		audioSource.volume = volume * GameAPP.config.gameSoundVolume;
		GameAPP.music.PlayOneShot(audio, volume);
	}

	public static void RegisterCustomSound(AudioClip audio, int soundID)
	{
		if (!CustomSounds.ContainsKey(soundID))
		{
			CustomSounds.Add(soundID, audio);
			return;
		}
		ManualLogSource log = Instance.Value.Log;
		bool isEnabled = true;
		BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(19, 1, ref isEnabled);
		if (isEnabled)
		{
			bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Duplicate sound id ");
			bepInExErrorLogInterpolatedStringHandler.AppendFormatted(soundID);
		}
		log.LogError(bepInExErrorLogInterpolatedStringHandler);
	}

	[System.Obsolete("This method is for the old version implementation. For the new version, please use CustomCore.RegisterCustomBuff(BuffConfig)")]
	public static int RegisterCustomBuff(string text, BuffType buffType, System.Func<bool> canUnlock, int cost, PlantType plantType = (PlantType)(-1), int level = 1, BuffBgType bg = default(BuffBgType))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return RegisterCustomBuff(text, buffType, canUnlock, cost, (PlantType)(-1), addProbability: false, plantType, level, bg);
	}

	[System.Obsolete("This method is for the old version implementation. For the new version, please use CustomCore.RegisterCustomBuff(BuffConfig)")]
	public static int RegisterCustomBuff(string text, BuffType buffType, System.Func<bool> canUnlock, int cost, PlantType infoType, bool addProbability, PlantType plantType = (PlantType)(-1), int level = 1, BuffBgType bg = default(BuffBgType))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return RegisterCustomBuff(text, buffType, canUnlock, cost, plantType, level, bg, (ZombieType)0, -1, infoType, addProbability);
	}

	[System.Obsolete("This method is for the old version implementation. For the new version, please use CustomCore.RegisterCustomBuff(BuffConfig)")]
	public static int RegisterCustomDebuff(string text, System.Func<bool> unlock = null, ZombieType zombieType = (ZombieType)0, int level = 1, BuffBgType bg = default(BuffBgType))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return RegisterCustomBuff(text, (BuffType)3, unlock, 0, (PlantType)(-1), level, bg, zombieType, -1, (PlantType)(-1));
	}

	[System.Obsolete("This method is only for internal implementation. For external calls, please use CustomCore.RegisterCustomBuff(BuffConfig)")]
	public static int RegisterCustomBuff(string text, BuffType buffType, System.Func<bool> canUnlock, int cost, PlantType icon, int level, BuffBgType bgType = default(BuffBgType), ZombieType zombieType = (ZombieType)0, int buffID = -1, PlantType plantType = (PlantType)(-1), bool addProbability = false, AlmanacBuffType almanac = AlmanacBuffType.Default)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected I4, but got Unknown
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Invalid comparison between Unknown and I4
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Invalid comparison between Unknown and I4
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Invalid comparison between Unknown and I4
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		CoreTools.InitBuffDic();
		int num = -1;
		switch ((int)buffType)
		{
		case 1:
			num = CustomBuffStartID + CustomAdvancedBuffs.Count;
			if (buffID != -1)
			{
				num = buffID;
			}
			CustomAdvancedBuffs.Add(num, (icon, text, canUnlock, cost));
			TravelDictionary.advancedBuffsText.Add((AdvBuff)num, text);
			TravelDictionary.AdvBuffPlantPairs.Add((AdvBuff)num, icon);
			break;
		case 2:
			num = CustomBuffStartID + CustomUltimateBuffs.Count;
			if (buffID != -1)
			{
				num = buffID;
			}
			CustomUltimateBuffs.Add(num, (icon, text, cost));
			TravelDictionary.ultimateBuffsText.Add((UltiBuff)num, text);
			break;
		case 3:
			num = CustomBuffStartID + CustomDebuffs.Count;
			if (buffID != -1)
			{
				num = buffID;
			}
			CustomDebuffs.Add(num, (text, zombieType, canUnlock));
			TravelDictionary.debuffData.Add((TravelDebuff)num, new Il2CppSystem.ValueTuple<string, ZombieType>(text, zombieType));
			TravelHelper.LeaderAppear.Add((TravelDebuff)num);
			break;
		case 0:
			num = CustomBuffStartID + CustomUnlockBuffs.Count;
			if (buffID != -1)
			{
				num = buffID;
			}
			CustomUnlockBuffs.Add(num, (icon, text, cost));
			TravelDictionary.unlocksText.Add((TravelUnlocks)num, text);
			break;
		}
		TravelBuffCompat.EnsureCapacityForBuff(buffType, num);
		CustomBuffCost.Add((buffType, num), cost);
		CustomBuffText.Add((buffType, num), text);
		if ((int)buffType != 3)
		{
			CustomBuffIcon.Add((buffType, num), icon);
		}
		if (buffID != -1 && !CustomBuffIDMapping.ContainsKey((buffType, buffID)))
		{
			CustomBuffIDMapping.Add((buffType, num), buffID);
		}
		if (level != 1)
		{
			CustomBuffsLevel.Add((buffType, num), (CustomBuffsLevel.Count, level));
		}
		if (!CustomBuffsBg.ContainsKey((buffType, num)))
		{
			CustomBuffsBg.Add((buffType, num), bgType);
		}
		if (((int)plantType != -1) & addProbability)
		{
			if (CustomPlantInfo.ContainsKey(plantType))
			{
				CustomPlantInfo[plantType].Add((buffType, num));
			}
			else
			{
				CustomPlantInfo.Add(plantType, new List<(BuffType, int)> { (buffType, num) });
			}
		}
		CustomBuffs.Add((buffType, num), (text, icon, zombieType));
		if (almanac != AlmanacBuffType.Default)
		{
			if ((int)buffType != 3)
			{
				SetCustomBuffAlmanacType(buffType, num, almanac, icon);
			}
			else
			{
				SetCustomBuffAlmanacType(buffType, num, almanac, zombieType);
			}
		}
		return num;
	}

	public static int RegisterCustomBuff(BuffConfig config)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		return RegisterCustomBuff(config.desc, config.type, config.unlock, config.cost, config.iconPlant, config.maxLevel, config.backGround, config.iconZombie, config.ID.HasValue ? config.ID.Value : (-1), config.lockPlantType, config.probably, config.almanac);
	}

	public static void SetCustomBuffAlmanacType(BuffType buffType, int id, AlmanacBuffType type, PlantType icon)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		CustomAlmanacBuffType.AddOrUpdateValue((buffType, id), (type, icon, (ZombieType)(-1)));
	}

	public static void SetCustomBuffAlmanacType(BuffType buffType, int id, AlmanacBuffType type, ZombieType icon)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		CustomAlmanacBuffType.AddOrUpdateValue((buffType, id), (type, (PlantType)(-1), icon));
	}

	public static void RegisterCustomBullet<TBullet>(BulletType id, GameObject bulletPrefab) where TBullet : Bullet
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if (!CustomBullets.ContainsKey(id))
		{
			((Bullet)bulletPrefab.AddComponent<TBullet>()).theBulletType = id;
			CustomBullets.Add(id, bulletPrefab);
			return;
		}
		ManualLogSource log = Instance.Value.Log;
		bool isEnabled = true;
		BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(21, 1, ref isEnabled);
		if (isEnabled)
		{
			bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Duplicate Bullet ID: ");
			bepInExErrorLogInterpolatedStringHandler.AppendFormatted<BulletType>(id);
		}
		log.LogError(bepInExErrorLogInterpolatedStringHandler);
	}

	public static void RegisterCustomBullet<TBase, TBullet>(BulletType id, GameObject bulletPrefab) where TBase : Bullet where TBullet : MonoBehaviour
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (!CustomBullets.ContainsKey(id))
		{
			((Bullet)bulletPrefab.AddComponent<TBase>()).theBulletType = id;
			bulletPrefab.AddComponent<TBullet>();
			CustomBullets.Add(id, bulletPrefab);
			return;
		}
		ManualLogSource log = Instance.Value.Log;
		bool isEnabled = true;
		BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(21, 1, ref isEnabled);
		if (isEnabled)
		{
			bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Duplicate Bullet ID: ");
			bepInExErrorLogInterpolatedStringHandler.AppendFormatted<BulletType>(id);
		}
		log.LogError(bepInExErrorLogInterpolatedStringHandler);
	}

	public static int RegisterCustomLevel(CustomLevelData ldata)
	{
		int result = (ldata.ID = CustomLevels.Count);
		CustomLevels.Add(ldata);
		return result;
	}

	public static void RegisterCustomParticle(ParticleType id, GameObject particle)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		CustomParticles.Add(id, particle);
	}

	public static void RegisterCustomPlant<TBase, TClass>([NotNull] int id, [NotNull] GameObject prefab, [NotNull] GameObject preview, List<(int, int)> fusions, float attackInterval, float produceInterval, int attackDamage, int maxHealth, float cd, int sun) where TBase : Plant where TClass : MonoBehaviour
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected Obj, but got Unknown
		((Plant)prefab.AddComponent<TBase>()).thePlantType = (PlantType)id;
		prefab.AddComponent<TClass>();
		if (!CustomPlantTypes.Contains((PlantType)id))
		{
			CustomPlantTypes.Add((PlantType)id);
			CustomPlants.Add((PlantType)id, new CustomPlantData
			{
				ID = id,
				Prefab = prefab,
				Preview = preview,
				PlantData = new PlantDataManager.PlantData
				{
					attackDamage = attackDamage,
					thePlantType = (PlantType)id,
					attackInterval = attackInterval,
					produceInterval = produceInterval,
					maxHealth = maxHealth,
					cd = cd,
					cost = sun
				}
			});
			{
				foreach (var fusion in fusions)
				{
					AddFusion(id, fusion.Item1, fusion.Item2);
				}
				return;
			}
		}
		ManualLogSource log = Instance.Value.Log;
		bool isEnabled = true;
		BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(20, 1, ref isEnabled);
		if (isEnabled)
		{
			bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Duplicate Plant ID: ");
			bepInExErrorLogInterpolatedStringHandler.AppendFormatted(id);
		}
		log.LogError(bepInExErrorLogInterpolatedStringHandler);
	}

	public static void RegisterCustomPlant<TBase>([NotNull] int id, [NotNull] GameObject prefab, [NotNull] GameObject preview, List<(int, int)> fusions, float attackInterval, float produceInterval, int attackDamage, int maxHealth, float cd, int sun) where TBase : Plant
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected Obj, but got Unknown
		((Plant)prefab.AddComponent<TBase>()).thePlantType = (PlantType)id;
		if (!CustomPlantTypes.Contains((PlantType)id))
		{
			CustomPlantTypes.Add((PlantType)id);
			CustomPlants.Add((PlantType)id, new CustomPlantData
			{
				ID = id,
				Prefab = prefab,
				Preview = preview,
				PlantData = new PlantDataManager.PlantData
				{
					attackDamage = attackDamage,
					thePlantType = (PlantType)id,
					attackInterval = attackInterval,
					produceInterval = produceInterval,
					maxHealth = maxHealth,
					cd = cd,
					cost = sun
				}
			});
			{
				foreach (var fusion in fusions)
				{
					AddFusion(id, fusion.Item1, fusion.Item2);
				}
				return;
			}
		}
		ManualLogSource log = Instance.Value.Log;
		bool isEnabled = true;
		BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(20, 1, ref isEnabled);
		if (isEnabled)
		{
			bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Duplicate Plant ID: ");
			bepInExErrorLogInterpolatedStringHandler.AppendFormatted(id);
		}
		log.LogError(bepInExErrorLogInterpolatedStringHandler);
	}

	public static void SetBulletSkinList([NotNull] int id, List<(BulletType, List<GameObject?>)>? bulletSkinList = null)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		if (bulletSkinList == null)
		{
			return;
		}
		int num = ((!CustomSkinIndex.TryGetValue((PlantType)id, out var value)) ? 1 : (value + 1));
		foreach (var bulletSkin in bulletSkinList)
		{
			var (val, _) = bulletSkin;
			foreach (GameObject item in bulletSkin.Item2)
			{
				BulletType val2 = (BulletType)(CustomBulletSkinStartID + RegisteredSkinBulletCount);
				if (!CustomSkinBullet.ContainsKey(val))
				{
					CustomSkinBullet.Add(val, new List<(BulletType, GameObject)> { (val2, item) });
				}
				else
				{
					CustomSkinBullet[val].Add((val2, item));
				}
				if (!CustomBulletsSkinID.ContainsKey(((PlantType)id, val, num)))
				{
					CustomBulletsSkinID.Add(((PlantType)id, val, num), new List<BulletType> { val2 });
				}
				else
				{
					CustomBulletsSkinID[((PlantType)id, val, num)].Add(val2);
				}
				RegisteredSkinBulletCount++;
			}
		}
		CustomSkinIndex[(PlantType)id] = num;
	}

	public static void RegisterCustomPlantSkin<TBase, TClass>([NotNull] int id, [NotNull] GameObject prefab, [NotNull] GameObject preview, List<(int, int)> fusions, float attackInterval, float produceInterval, int attackDamage, int maxHealth, float cd, int sun, List<(BulletType, List<GameObject?>)>? bulletSkinList = null) where TBase : Plant where TClass : MonoBehaviour
	{
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Expected Obj, but got Unknown
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Expected Obj, but got Unknown
		SetBulletSkinList(id, bulletSkinList);
		prefab.tag = "Plant";
		preview.tag = "Preview";
		((Plant)prefab.AddComponent<TBase>()).thePlantType = (PlantType)id;
		prefab.AddComponent<TClass>();
		if (!CustomPlantsSkinActive.ContainsKey((PlantType)id))
		{
			CustomPlantsSkinActive.Add((PlantType)id, value: false);
		}
		if (!CustomPlantsSkin.ContainsKey((PlantType)id))
		{
			CustomPlantsSkin.Add((PlantType)id, new List<CustomPlantData>
			{
				new CustomPlantData
				{
					ID = id,
					Prefab = prefab,
					Preview = preview,
					PlantData = new PlantDataManager.PlantData
					{
						attackDamage = attackDamage,
						thePlantType = (PlantType)id,
						attackInterval = attackInterval,
						produceInterval = produceInterval,
						maxHealth = maxHealth,
						cd = cd,
						cost = sun
					},
					BulletList = bulletSkinList
				}
			});
		}
		else
		{
			CustomPlantsSkin[(PlantType)id].Add(new CustomPlantData
			{
				ID = id,
				Prefab = prefab,
				Preview = preview,
				PlantData = new PlantDataManager.PlantData
				{
					attackDamage = attackDamage,
					thePlantType = (PlantType)id,
					attackInterval = attackInterval,
					produceInterval = produceInterval,
					maxHealth = maxHealth,
					cd = cd,
					cost = sun
				},
				BulletList = bulletSkinList
			});
		}
		foreach (var fusion in fusions)
		{
			AddFusion(id, fusion.Item1, fusion.Item2);
		}
	}

	public static void RegisterCustomPlantSkin<TBase>([NotNull] int id, [NotNull] GameObject prefab, [NotNull] GameObject preview, List<(int, int)> fusions, float attackInterval, float produceInterval, int attackDamage, int maxHealth, float cd, int sun, List<(BulletType, List<GameObject?>)>? bulletSkinList = null) where TBase : Plant
	{
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Expected Obj, but got Unknown
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected Obj, but got Unknown
		SetBulletSkinList(id, bulletSkinList);
		prefab.tag = "Plant";
		preview.tag = "Preview";
		((Plant)prefab.AddComponent<TBase>()).thePlantType = (PlantType)id;
		CustomPlantsSkinActive.Add((PlantType)id, value: false);
		if (!CustomPlantsSkin.ContainsKey((PlantType)id))
		{
			CustomPlantsSkin.Add((PlantType)id, new List<CustomPlantData>
			{
				new CustomPlantData
				{
					ID = id,
					Prefab = prefab,
					Preview = preview,
					PlantData = new PlantDataManager.PlantData
					{
						attackDamage = attackDamage,
						thePlantType = (PlantType)id,
						attackInterval = attackInterval,
						produceInterval = produceInterval,
						maxHealth = maxHealth,
						cd = cd,
						cost = sun
					},
					BulletList = bulletSkinList
				}
			});
		}
		else
		{
			CustomPlantsSkin[(PlantType)id].Add(new CustomPlantData
			{
				ID = id,
				Prefab = prefab,
				Preview = preview,
				PlantData = new PlantDataManager.PlantData
				{
					attackDamage = attackDamage,
					thePlantType = (PlantType)id,
					attackInterval = attackInterval,
					produceInterval = produceInterval,
					maxHealth = maxHealth,
					cd = cd,
					cost = sun
				},
				BulletList = bulletSkinList
			});
		}
		foreach (var fusion in fusions)
		{
			AddFusion(id, fusion.Item1, fusion.Item2);
		}
	}

	public static void RegisterCustomPlantSkin<TBase>([NotNull] int id, [NotNull] GameObject prefab, [NotNull] GameObject preview, System.Action<TBase> ctor, List<(BulletType, List<GameObject?>)>? bulletSkinList = null) where TBase : Plant
	{
		SetBulletSkinList(id, bulletSkinList);
		prefab.tag = "Plant";
		preview.tag = "Preview";
		((Plant)prefab.AddComponent<TBase>()).thePlantType = (PlantType)id;
		ctor(prefab.GetComponent<TBase>());
		CustomPlantsSkinActive.Add((PlantType)id, value: false);
		if (!CustomPlantsSkin.ContainsKey((PlantType)id))
		{
			CustomPlantsSkin.Add((PlantType)id, new List<CustomPlantData>
			{
				new CustomPlantData
				{
					ID = id,
					Prefab = prefab,
					Preview = preview,
					PlantData = null,
					BulletList = bulletSkinList
				}
			});
		}
		else
		{
			CustomPlantsSkin[(PlantType)id].Add(new CustomPlantData
			{
				ID = id,
				Prefab = prefab,
				Preview = preview,
				PlantData = null,
				BulletList = bulletSkinList
			});
		}
	}

	public static void RegisterCustomPlantSkin<TBase, TClass>([NotNull] int id, [NotNull] GameObject prefab, [NotNull] GameObject preview, System.Action<TBase> ctor, List<(BulletType, List<GameObject?>)>? bulletSkinList = null) where TBase : Plant where TClass : MonoBehaviour
	{
		SetBulletSkinList(id, bulletSkinList);
		prefab.tag = "Plant";
		preview.tag = "Preview";
		((Plant)prefab.AddComponent<TBase>()).thePlantType = (PlantType)id;
		prefab.AddComponent<TClass>();
		ctor(prefab.GetComponent<TBase>());
		CustomPlantsSkinActive.Add((PlantType)id, value: false);
		if (!CustomPlantsSkin.ContainsKey((PlantType)id))
		{
			CustomPlantsSkin.Add((PlantType)id, new List<CustomPlantData>
			{
				new CustomPlantData
				{
					ID = id,
					Prefab = prefab,
					Preview = preview,
					PlantData = null,
					BulletList = bulletSkinList
				}
			});
		}
		else
		{
			CustomPlantsSkin[(PlantType)id].Add(new CustomPlantData
			{
				ID = id,
				Prefab = prefab,
				Preview = preview,
				PlantData = null,
				BulletList = bulletSkinList
			});
		}
	}

	public static void RegisterCustomSkinBullet(BulletType origin, BulletType bulletType, GameObject bullet)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		if (CustomSkinBullet.ContainsKey(origin))
		{
			CustomSkinBullet[origin].Add((bulletType, bullet));
		}
		else
		{
			CustomSkinBullet.Add(origin, new List<(BulletType, GameObject)> { (bulletType, bullet) });
		}
		GameAPP.resourcesManager.bulletPrefabs[bulletType] = bullet;
		if (!GameAPP.resourcesManager.allBullets.Contains(bulletType))
		{
			GameAPP.resourcesManager.allBullets.Add(bulletType);
		}
		RegisteredSkinBulletCount++;
	}

	public static void RegisterCustomSprite(int id, Sprite sprite)
	{
		CustomSprites.Add(id, sprite);
	}

	public static void RegisterCustomUseItemOnPlantEvent([NotNull] PlantType id, [NotNull] BucketType bucketType, [NotNull] System.Action<Plant> callback)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		CustomUseItems.Add((id, bucketType), callback);
	}

	public static void RegisterCustomUseItemOnPlantEvent([NotNull] PlantType id, [NotNull] BucketType bucketType, [NotNull] PlantType newPlant)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		CustomUseItems.Add((id, bucketType), (Plant p) =>
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			p.Die((Plant.DieReason)0);
			CreatePlant.Instance.SetPlant(p.thePlantColumn, p.thePlantRow, newPlant, (Plant)null, default(Vector2), false, true, (Plant)null);
		});
	}

	public static void RegisterCustomUseFertilizeOnPlantEvent([NotNull] PlantType id, [NotNull] System.Action<Plant> callback)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		CustomUseFertilize.Add(id, callback);
	}

	public static void RegisterCustomUseFertilizeOnPlantEvent([NotNull] PlantType id, [NotNull] PlantType newPlant)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		CustomUseFertilize.Add(id, (Plant p) =>
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			p.Die((Plant.DieReason)0);
			CreatePlant.Instance.SetPlant(p.thePlantColumn, p.thePlantRow, newPlant, (Plant)null, default(Vector2), false, true, (Plant)null);
		});
	}

	public static void RegisterCustomCard([NotNull] PlantType thePlantType, [NotNull] List<System.Func<Transform?>> parent, int repeatTime = 1)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (!CustomCards.ContainsKey(thePlantType))
		{
			CustomCards.Add(thePlantType, (parent, repeatTime));
			return;
		}
		foreach (System.Func<Transform> item in parent)
		{
			CustomCards[thePlantType].Item1.Add(item);
		}
	}

	public static void RegisterCustomCard([NotNull] PlantType thePlantType, int repeatTime = 1)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (!CustomCards.ContainsKey(thePlantType))
		{
			CustomCards.Add(thePlantType, (new List<System.Func<Transform>>
			{
				() => Utils.GetNormalCardParent()
			}, repeatTime));
		}
		else
		{
			CustomCards[thePlantType].Item1.Add(() => Utils.GetNormalCardParent());
		}
	}

	public static void RegisterCustomCardToColorfulCards([NotNull] PlantType thePlantType, int repeatTime = 1)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		RegisterCustomCard(thePlantType, new List<System.Func<Transform>>
		{
			() => Utils.GetColorfulCardParent()
		}, repeatTime);
	}

	public static void RegisterCustomNormalCard([NotNull] PlantType thePlantType, List<System.Func<Transform?>> parent, int repeatTime = 1)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (!CustomNormalCards.ContainsKey(thePlantType))
		{
			CustomNormalCards.Add(thePlantType, (parent, repeatTime));
			return;
		}
		foreach (System.Func<Transform> item in parent)
		{
			CustomNormalCards[thePlantType].Item1.Add(item);
		}
	}

	public static void RegisterCustomNormalCard([NotNull] PlantType thePlantType, int repeatTime = 1)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (!CustomNormalCards.ContainsKey(thePlantType))
		{
			CustomNormalCards.Add(thePlantType, (new List<System.Func<Transform>>
			{
				() => Utils.GetNormalCardParent()
			}, repeatTime));
		}
		else
		{
			CustomNormalCards[thePlantType].Item1.Add(() => Utils.GetNormalCardParent());
		}
	}

	public static void RegisterCustomZombie<TBase, TClass>(ZombieType id, GameObject zombie, Sprite preview, int theAttackDamage, int theMaxHealth, int theFirstArmorMaxHealth, int theSecondArmorMaxHealth) where TBase : Zombie where TClass : MonoBehaviour
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		((Zombie)zombie.AddComponent<TBase>()).theZombieType = id;
		zombie.AddComponent<TClass>();
		if (!CustomZombieTypes.Contains(id))
		{
			CustomZombieTypes.Add(id);
			CustomZombies.Add(id, (zombie, preview, new ZombieDataManager.ZombieData
			{
				theAttackDamage = theAttackDamage,
				theFirstArmorMaxHealth = theFirstArmorMaxHealth,
				theMaxHealth = theMaxHealth,
				theSecondArmorMaxHealth = theSecondArmorMaxHealth
			}));
			return;
		}
		ManualLogSource log = Instance.Value.Log;
		bool isEnabled = true;
		BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(22, 1, ref isEnabled);
		if (isEnabled)
		{
			bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Duplicate ZombieType: ");
			bepInExErrorLogInterpolatedStringHandler.AppendFormatted<ZombieType>(id);
		}
		log.LogError(bepInExErrorLogInterpolatedStringHandler);
	}

	public static void RegisterCustomZombie<TBase>(ZombieType id, GameObject zombie, Sprite preview, int theAttackDamage, int theMaxHealth, int theFirstArmorMaxHealth, int theSecondArmorMaxHealth) where TBase : Zombie
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected Obj, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		((Zombie)zombie.AddComponent<TBase>()).theZombieType = id;
		if (!CustomZombieTypes.Contains(id))
		{
			CustomZombieTypes.Add(id);
			CustomZombies.Add(id, (zombie, preview, new ZombieDataManager.ZombieData
			{
				theAttackDamage = theAttackDamage,
				theFirstArmorMaxHealth = theFirstArmorMaxHealth,
				theMaxHealth = theMaxHealth,
				theSecondArmorMaxHealth = theSecondArmorMaxHealth
			}));
			return;
		}
		ManualLogSource log = Instance.Value.Log;
		bool isEnabled = true;
		BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(22, 1, ref isEnabled);
		if (isEnabled)
		{
			bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Duplicate ZombieType: ");
			bepInExErrorLogInterpolatedStringHandler.AppendFormatted<ZombieType>(id);
		}
		log.LogError(bepInExErrorLogInterpolatedStringHandler);
	}

	public static void RegisterCustomZombie<TBase, TClass>(ZombieType id, GameObject zombie, Sprite preview, ZombieDataManager.ZombieData data) where TBase : Zombie where TClass : MonoBehaviour
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		((Zombie)zombie.AddComponent<TBase>()).theZombieType = id;
		zombie.AddComponent<TClass>();
		if (!CustomZombieTypes.Contains(id))
		{
			CustomZombieTypes.Add(id);
			CustomZombies.Add(id, (zombie, preview, data));
			return;
		}
		ManualLogSource log = Instance.Value.Log;
		bool isEnabled = true;
		BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(22, 1, ref isEnabled);
		if (isEnabled)
		{
			bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Duplicate ZombieType: ");
			bepInExErrorLogInterpolatedStringHandler.AppendFormatted<ZombieType>(id);
		}
		log.LogError(bepInExErrorLogInterpolatedStringHandler);
	}

	public static void RegisterCustomZombie<TBase>(ZombieType id, GameObject zombie, Sprite preview, ZombieDataManager.ZombieData data) where TBase : Zombie
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		((Zombie)zombie.AddComponent<TBase>()).theZombieType = id;
		if (!CustomZombieTypes.Contains(id))
		{
			CustomZombieTypes.Add(id);
			CustomZombies.Add(id, (zombie, preview, data));
			return;
		}
		ManualLogSource log = Instance.Value.Log;
		bool isEnabled = true;
		BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(22, 1, ref isEnabled);
		if (isEnabled)
		{
			bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Duplicate ZombieType: ");
			bepInExErrorLogInterpolatedStringHandler.AppendFormatted<ZombieType>(id);
		}
		log.LogError(bepInExErrorLogInterpolatedStringHandler);
	}

	public static void RegisterSuperSkill([NotNull] int id, [NotNull] System.Func<Plant, int> cost, [NotNull] System.Action<Plant> skill, [NotNull] int defaultCost = 1000)
	{
		SuperSkills.Add((PlantType)id, (cost, skill, defaultCost));
	}

	public static void AddUltimatePlant([NotNull] PlantType plantType)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		CustomUltimatePlants.Add(plantType);
	}

	public static void RegisterCustomStrongUltimatePlant([NotNull] PlantType plantType, [NotNull] int id)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		if (!TravelDictionary.allStrongUltimtePlant.Contains(plantType))
		{
			TravelDictionary.allStrongUltimtePlant.Add(plantType);
		}
		if (!TravelDictionary.PlantInfo.ContainsKey(plantType))
		{
			TravelDictionary.PlantInfo.DictionarySetItem<PlantType, Il2CppSystem.ValueTuple<Il2CppSystem.Nullable<PlantType>, Il2CppSystem.Object, Il2CppSystem.Object, bool>>(plantType, new Il2CppSystem.ValueTuple<Il2CppSystem.Nullable<PlantType>, Il2CppSystem.Object, Il2CppSystem.Object, bool>(new Il2CppSystem.Nullable<PlantType>(plantType), null, null, item4: true));
		}
		else
		{
			TravelDictionary.PlantInfo.DictionaryGetItem<PlantType, Il2CppSystem.ValueTuple<Il2CppSystem.Nullable<PlantType>, Il2CppSystem.Object, Il2CppSystem.Object, bool>>(plantType).Item4 = true;
		}
		if (!CustomStrongUltimatePlants.ContainsKey(plantType))
		{
			CustomStrongUltimatePlants.Add(plantType, id);
			return;
		}
		ManualLogSource cLogger = CLogger;
		bool isEnabled = true;
		BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(32, 1, ref isEnabled);
		if (isEnabled)
		{
			bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Duplicate strong ultimate type: ");
			bepInExErrorLogInterpolatedStringHandler.AppendFormatted<PlantType>(plantType);
		}
		cLogger.LogError(bepInExErrorLogInterpolatedStringHandler);
	}

	public static void RegisterCustomMixBombFusion([NotNull] PlantType left, [NotNull] PlantType center, [NotNull] PlantType right, [NotNull] List<System.Action<Plant, Plant, Plant>> actions, [NotNull] List<System.Action<Plant, Plant, Plant>> failActions)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		if (CustomMixBombFusions.ContainsKey((left, center, right)))
		{
			foreach (System.Action<Plant, Plant, Plant> action in actions)
			{
				CustomMixBombFusions[(left, center, right)].Item1.Add(action);
			}
			{
				foreach (System.Action<Plant, Plant, Plant> failAction in failActions)
				{
					CustomMixBombFusions[(left, center, right)].Item2.Add(failAction);
				}
				return;
			}
		}
		CustomMixBombFusions.Add((left, center, right), (actions, failActions));
	}

	public static void RegisterCustomMixBombFusion([NotNull] PlantType left, [NotNull] PlantType center, [NotNull] PlantType right, [NotNull] System.Action<Plant, Plant, Plant> action, [NotNull] System.Action<Plant, Plant, Plant> failAction)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (CustomMixBombFusions.ContainsKey((left, center, right)))
		{
			CustomMixBombFusions[(left, center, right)].Item1.Add(action);
			CustomMixBombFusions[(left, center, right)].Item2.Add(failAction);
			return;
		}
		CustomMixBombFusions.Add((left, center, right), (new List<System.Action<Plant, Plant, Plant>> { action }, new List<System.Action<Plant, Plant, Plant>> { failAction }));
	}

	public static void RegisterCustomMixBombFusion([NotNull] PlantType left, [NotNull] PlantType center, [NotNull] PlantType right, [NotNull] System.Action<Plant, Plant, Plant> action, [NotNull] string failMessage = "")
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		RegisterCustomMixBombFusion(left, center, right, action, (Plant p1, Plant p2, Plant p3) =>
		{
			if (failMessage != "" && InGameText.Instance != null)
			{
				InGameText.Instance.ShowText(failMessage, 5f, false, -400f);
			}
		});
	}

	public static void RegisterCustomMixBombFusion([NotNull] PlantType left, [NotNull] PlantType center, [NotNull] PlantType right, [NotNull] PlantType target, [NotNull] string failMessage = "")
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		RegisterCustomMixBombFusion(left, center, right, (System.Action<Plant, Plant, Plant>)((Plant p1, Plant p2, Plant p3) =>
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			Lawnf.SetDroppedCard((Vector2)((Entity)p2).axis.transform.position, target, 0);
			p1.Die((Plant.DieReason)0);
			p2.Die((Plant.DieReason)0);
			p3.Die((Plant.DieReason)0);
			GameAPP.PlaySound(125, 0.5f, 1f);
		}), (System.Action<Plant, Plant, Plant>)((Plant p1, Plant p2, Plant p3) =>
		{
			if (failMessage != "" && InGameText.Instance != null)
			{
				InGameText.Instance.ShowText(failMessage, 5f, false, -400f);
			}
		}));
	}

	public static void RegisterCustomMixBombFusion([NotNull] PlantType left, [NotNull] PlantType center, [NotNull] PlantType right, [NotNull] PlantType target, [NotNull] System.Action<Plant, Plant, Plant> failAction)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		RegisterCustomMixBombFusion(left, center, right, (System.Action<Plant, Plant, Plant>)((Plant p1, Plant p2, Plant p3) =>
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			Lawnf.SetDroppedCard((Vector2)((Entity)p2).axis.transform.position, target, 0);
			p1.Die((Plant.DieReason)0);
			p2.Die((Plant.DieReason)0);
			p3.Die((Plant.DieReason)0);
		}), failAction);
	}

	public static void AddFusion(int target, int item1, int item2)
	{
		CustomFusions.Add((target, item1, item2));
	}

	public static void AddFusion(PlantType target, PlantType item1, PlantType item2)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected I4, but got Unknown
		//IL_000d: Expected I4, but got Unknown
		//IL_000d: Expected I4, but got Unknown
		CustomFusions.Add(((int)target, (int)item1, (int)item2));
	}

	public static void RegisterCustomBulletMovingWay(int id, System.Action<Bullet> action)
	{
		CustomBulletMovingWay.Add(id, action);
	}

	public static void RegisterCustomCherry(CherryBombType id, [NotNull] GameObject prefab)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		RegisterCustomParticle((ParticleType)(CustomCherryStartID + id), prefab);
		CustomCherrys.Add(id, prefab);
	}

	public static void RegisterCustomCherry<T>(CherryBombType id, [NotNull] GameObject prefab) where T : MonoBehaviour
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (!ClassInjector.IsTypeRegisteredInIl2Cpp<T>())
		{
			ClassInjector.RegisterTypeInIl2Cpp<T>();
		}
		prefab.AddComponent<T>();
		RegisterCustomParticle((ParticleType)(CustomCherryStartID + id), prefab);
		CustomCherrys.Add(id, prefab);
	}

	public static void RegisterCustomClickCardOnPlantEvent([NotNull] PlantType plantType, [NotNull] PlantType cardType, [NotNull] System.Action<Plant> action, System.Func<Plant, bool> canClick = null, [NotNull] CustomClickCardOnPlant onPlant = default(CustomClickCardOnPlant))
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (CustomClickCardOnPlantEvents.ContainsKey((plantType, cardType)))
		{
			CustomClickCardOnPlantEvents[(plantType, cardType)].Add((action, canClick, onPlant));
			return;
		}
		CustomClickCardOnPlantEvents.Add((plantType, cardType), new List<(System.Action<Plant>, System.Func<Plant, bool>, CustomClickCardOnPlant)> { (action, canClick, onPlant) });
	}

	public static void RegisterCustomBanMix([NotNull] PlantType plantType, System.Func<bool>? func = null, System.Action? success = null, System.Action? fail = null)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (!CustomBanMix.ContainsKey(plantType))
		{
			CustomBanMix.Add(plantType, (func, success, fail));
			return;
		}
		ManualLogSource cLogger = CLogger;
		bool isEnabled = true;
		BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(30, 1, ref isEnabled);
		if (isEnabled)
		{
			bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Duplicate ban mix plant type: ");
			bepInExErrorLogInterpolatedStringHandler.AppendFormatted<PlantType>(plantType);
		}
		cLogger.LogError(bepInExErrorLogInterpolatedStringHandler);
	}

	public static void RegisterCustomOnMixEvent(PlantType baseType, PlantType newType, List<System.Action<Plant>> actions)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (!CustomOnMixEvent.ContainsKey((baseType, newType)))
		{
			CustomOnMixEvent.Add((baseType, newType), actions);
			return;
		}
		foreach (System.Action<Plant> action in actions)
		{
			CustomOnMixEvent[(baseType, newType)].Add(action);
		}
	}

	public static void RegisterCustomOnMixEvent(PlantType baseType, PlantType newType, System.Action<Plant> action)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		RegisterCustomOnMixEvent(baseType, newType, new List<System.Action<Plant>> { action });
	}

	public static void RegisterCustomPlantInfo(PlantType ultiType, PlantType? subType, object buff1, object buff2, bool isStrongUltimate)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		CustomPlantInfos.Add(ultiType, (subType, buff1, buff2, isStrongUltimate));
	}

	public static void AddPlantName(PlantType plantType, string name)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		CustomPlantNames.Add(plantType, name);
	}

	public static void AddZombieName(ZombieType zombieType, string name)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		CustomZombieNames.Add(zombieType, name);
	}

	public static void RegisterCustomMusic(int musicType, [NotNull] AudioClip clip)
	{
		CustomMusics.Add((MusicType)musicType, clip);
	}

	public static void RegisterCustomEffect<T>(EffectType effectType, System.Func<Entity, float, float, T> cons) where T : BaseEffect
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		RegisterCustomEffectType(effectType, (System.Func<Entity, float, float, object>)(object)cons);
	}

	public static void RegisterCustomEffectType(EffectType effectType, System.Func<Entity, float, float, object> cons)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		CustomEffects.Add(effectType, cons);
	}

	public static void RegisterCustomBulletHitFilter(BulletHitFilter filter, System.Func<Zombie, bool> func, bool igonreTeam = true)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		CustomBulletHitFilter.AddErrorIfDup(filter, (igonreTeam, func), $"Duplicate BulletHitFilter ID: {filter}");
	}

	private static void DiagnoseBaseBuffConstraint()
	{
		if (_baseBuffConstraintChecked)
		{
			return;
		}
		_baseBuffConstraintChecked = true;
		try
		{
			System.Type[] array = System.Type.GetType("BaseBuff`1, Assembly-CSharp")?.GetGenericArguments();
			if (array != null && array.Length != 0)
			{
				System.Type[] genericParameterConstraints = array[0].GetGenericParameterConstraints();
				if (genericParameterConstraints != null && genericParameterConstraints.Length != 0 && !genericParameterConstraints[0].IsAssignableFrom(typeof(AdvBuff)))
				{
					CLogger.LogWarning("[已知问题 · 非插件缺陷] 检测到 4.0 游戏 interop 的泛型约束异常：BaseBuff<T> 的 T 被约束为 " + genericParameterConstraints[0].FullName + "，而 AdvBuff / TravelDebuff / InvestBuff 这三个词条枚举实际派生自 System.Enum。枚举是密封值类型，永远无法满足该约束，因此 BaseBuff<AdvBuff> 等实例化在运行时必然失败。只要有插件在启动期枚举 Assembly-CSharp 的类型（本次最先触发的是 UnityExplorer），日志就会出现大量 TypeLoadException: ... 'BaseBuff`1[T]' violates the constraint of type parameter 'T'。这是游戏 interop 生成侧的缺陷，与 MengxiLib 及各二创插件无关，无需改动插件代码。");
				}
			}
		}
		catch
		{
		}
	}

	public override void Load()
	{
		DiagnoseBaseBuffConstraint();
		ClassInjector.RegisterTypeInIl2Cpp<CustomPlantMonoBehaviour>();
		ClassInjector.RegisterTypeInIl2Cpp<SelectCustomPlants>();
		ClassInjector.RegisterTypeInIl2Cpp<CheckCardState>();
		ClassInjector.RegisterTypeInIl2Cpp<ExtensionDataComponent>();
		ClassInjector.RegisterTypeInIl2Cpp<DataComponent>();
		ClassInjector.RegisterTypeInIl2Cpp<PositionRecorder>();
		ClassInjector.RegisterTypeInIl2Cpp<EmptyDie>();
		ClassInjector.RegisterTypeInIl2Cpp<InterfaceBehaviour>();
		ClassInjector.RegisterTypeInIl2Cpp<CustomHealthText>();
		ClassInjector.RegisterTypeInIl2Cpp<SaveMaterial>();
		ClassInjector.RegisterTypeInIl2Cpp<MouseBehaviour>();
		SkinBehaviourMgr.Init();
		HarmonyLib.Harmony harmony = HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		InitCoreData();
		MapValue.InitDatas();
		PatchMgr.TravelData.RegisterTypes();
		CoreOnLoad.OnLoad();
		LogPatchedMethodCount(harmony);
	}

	public static void LogPatchedMethodCount(HarmonyLib.Harmony harmony)
	{
		try
		{
			int num = 0;
			foreach (MethodBase patchedMethod in harmony.GetPatchedMethods())
			{
				_ = patchedMethod;
				num++;
			}
			ManualLogSource log = Instance.Value.Log;
			bool isEnabled = true;
			BepInExInfoLogInterpolatedStringHandler bepInExMessageLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(21, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExMessageLogInterpolatedStringHandler.AppendLiteral("HarmonyLib.Harmony 补丁已注册，共 ");
				bepInExMessageLogInterpolatedStringHandler.AppendFormatted(num);
				bepInExMessageLogInterpolatedStringHandler.AppendLiteral(" 个方法。");
			}
			log.LogMessage(bepInExMessageLogInterpolatedStringHandler);
		}
		catch (System.Exception ex)
		{
			Instance.Value.Log.LogWarning("HarmonyLib.Harmony 补丁计数失败：" + ex.Message);
		}
	}

	public void InitCoreData()
	{
		CoreData.Instance = new System.Lazy<CustomCore>(this);
		CoreData.Logger = new System.Lazy<ManualLogSource>(Log);
		CoreData.Harmony = new System.Lazy<HarmonyLib.Harmony>(new HarmonyLib.Harmony("mengxi.pvz.lib"));
	}

	public override bool Unload()
	{
		ObjectPinner.Release();
		return true;
	}
}
