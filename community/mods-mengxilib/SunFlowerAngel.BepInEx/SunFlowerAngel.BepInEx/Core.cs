using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace SunFlowerAngel.BepInEx;

[BepInPlugin("sunflowerangel.bepinex", "SunFlowerAngel", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantId = 5141;

	public const float PlantLingerSeconds = 2f;

	public const int BurstCellSunCount = 12;

	public const float SkyDropIntervalSeconds = 10f;

	public const int MediumSunItemType = 1;

	public const float PrefabRootScaleMultiplier = 0.6f;

	public const string PlantMusicClipAssetName = "sunflowerangelmusic";

	public const float PlantMusicLifetimeSeconds = 8f;

	public static AudioClip PlantMusicClip { get; private set; }

	public static ManualLogSource PluginLogger { get; private set; }

	public override void Load()
	{
		PluginLogger = Log;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<SunFlowerAngelBehaviour>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "sunflowerangel" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			Log.LogError("[SunFlowerAngel] 无法加载内嵌 AssetBundle：sunflowerangel");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("SunflowerAngelPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("SunflowerAngelPreview");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[SunFlowerAngel] AssetBundle 中需包含 SunflowerAngelPrefab、SunflowerAngelPreview");
			return;
		}
		PlantMusicClip = assetBundle.GetAsset<AudioClip>("sunflowerangelmusic");
		if (PlantMusicClip == null)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(54, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[SunFlowerAngel] AssetBundle 中未找到 AudioClip：");
				bepInExWarningLogInterpolatedStringHandler.AppendFormatted("sunflowerangelmusic");
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("（种植音效将不播放）");
			}
			log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
		}
		MulRootScale(asset, 0.6f);
		MulRootScale(asset2, 0.6f);
		List<(int, int)> fusions = new List<(int, int)>();
		CustomCore.RegisterCustomPlant<SunFlower, SunFlowerAngelBehaviour>(5141, asset, asset2, fusions, 0f, 0f, 0, 300, 80f, 388);
		CustomCore.RegisterCustomCardToColorfulCards((PlantType)5141);
		CustomCore.AddPlantAlmanacStrings(5141, "天使向日葵", "<color=#3D1400>作者：</color><color=red>梧萱梦汐X</color>\n\n<color=#3D1400>阳光：</color><color=red>388</color>\n<color=#3D1400>卡槽冷却：</color><color=red>80 秒</color>\n<color=#3D1400>特点：</color><color=red>彩卡。种植后消失，生产 600 阳光；之后本局每 10 秒从天空随机位置掉落 50 阳光，可叠加。</color>");
		ManualLogSource log2 = Log;
		bool isEnabled2 = true;
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(29, 1, ref isEnabled2);
		if (isEnabled2)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[SunFlowerAngel] 已加载，PlantID=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(5141);
		}
		log2.LogInfo(bepInExInfoLogInterpolatedStringHandler);
	}

	private static void MulRootScale(GameObject go, float factor)
	{
		go.transform.localScale *= factor;
	}

	public static void TryPlayPlantMusicDetached()
	{
		try
		{
			AudioClip plantMusicClip = PlantMusicClip;
			if (!(plantMusicClip == null))
			{
				float num = 1f;
				try
				{
					num = Mathf.Clamp01(GameAPP.config.gameSoundVolume);
				}
				catch
				{
					num = 1f;
				}
				GameObject gameObject = new GameObject("SunFlowerAngel_PlantMusic");
				AudioSource audioSource = gameObject.AddComponent<AudioSource>();
				audioSource.playOnAwake = false;
				audioSource.spatialBlend = 0f;
				audioSource.clip = plantMusicClip;
				audioSource.volume = num;
				audioSource.Play();
				UnityEngine.Object.Destroy(gameObject, 8f);
			}
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(22, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[SunFlowerAngel] 种植音效：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}
}
