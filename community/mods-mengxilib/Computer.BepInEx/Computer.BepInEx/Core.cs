using Il2Cpp;
using MelonLoader;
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

namespace Computer.BepInEx;

[BepInPlugin("computer.bepinex", "Computer", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantId = 5161;

	public const int SunCost = 99999;

	public const float CardCooldown = 120f;

	public const int MaxHealth = 4000;

	public const float PlantLingerSeconds = 115f;

	public const float ProduceIntervalSeconds = 1f;

	public const int MediumSunItemType = 1;

	public const string MusicClipAssetName = "computermusic";

	public static AudioClip PlantMusicClip { get; private set; }

	public static ManualLogSource PluginLogger { get; private set; }

	public override void Load()
	{
		PluginLogger = Log;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<ComputerBehaviour>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "computer" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			Log.LogError("[Computer] 无法加载内嵌 AssetBundle：computer");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("ComputerPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("ComputerPreview");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[Computer] AssetBundle 中需包含 ComputerPrefab、ComputerPreview");
			return;
		}
		PlantMusicClip = assetBundle.GetAsset<AudioClip>("computermusic");
		if (PlantMusicClip == null)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(38, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[Computer] AssetBundle 中未找到 AudioClip：");
				bepInExWarningLogInterpolatedStringHandler.AppendFormatted("computermusic");
			}
			log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
		}
		List<(int, int)> fusions = new List<(int, int)>();
		CustomCore.RegisterCustomPlant<SunFlower, ComputerBehaviour>(5161, asset, asset2, fusions, 0f, 1f, 0, 4000, 120f, 99999);
		CustomCore.RegisterCustomCardToColorfulCards((PlantType)5161);
		CustomCore.AddPlantAlmanacStrings(5161, "呼叫网管", "<color=#3D1400>作者：</color><color=red>梧萱梦汐X</color>\n\n<color=#3D1400>阳光：</color><color=red>" + 99999 + "</color>\n<color=#3D1400>卡槽冷却：</color><color=red>2 分钟</color>\n<color=#3D1400>韧性：</color><color=red>4000</color>\n\n<color=#3D1400>特点：</color><color=red>彩卡；在场 1 分 55 秒后消失。在场期间全场僵尸停止移动，每秒生产 1 枚大阳光。</color>");
		ManualLogSource log2 = Log;
		bool isEnabled2 = true;
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(23, 1, ref isEnabled2);
		if (isEnabled2)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[Computer] 已加载 PlantID=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(5161);
		}
		log2.LogInfo(bepInExInfoLogInterpolatedStringHandler);
	}
}
