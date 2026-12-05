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

namespace SunDoomShroom.BepInEx;

[BepInPlugin("sundoomshroom.bepinex", "SunDoomShroom", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantId = 5162;

	public const int DoomShroomId = 11;

	public const int TwinSunflowerId = 1033;

	public const int ExplosionAshDamage = 5400;

	public const int DoomExplosionParticleId = 98;

	public const int DoomExplosionSoundId = 41;

	public const float DoomExplosionSoundVolume = 1.8f;

	public const int BigSunItemType = 1;

	public const int MaxHealth = 300;

	public const int SunCost = 400;

	public const float CardCooldown = 80f;

	public static ManualLogSource PluginLogger { get; private set; }

	public override void Load()
	{
		PluginLogger = Log;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<SunDoomShroomBehaviour>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "sundoomshroom" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			Log.LogError("[SunDoomShroom] 无法加载内嵌 AssetBundle：sundoomshroom");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("SunDoomShroomPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("SunDoomShroomPreview");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[SunDoomShroom] AssetBundle 中需包含 SunDoomShroomPrefab、SunDoomShroomPreview");
			return;
		}
		List<(int, int)> fusions = new List<(int, int)>
		{
			(11, 1033),
			(1033, 11)
		};
		CustomCore.RegisterCustomPlant<DoomShroom, SunDoomShroomBehaviour>(5162, asset, asset2, fusions, 1.5f, 0f, 5400, 300, 80f, 400);
		CustomCore.AddPlantAlmanacStrings(5162, "阳光毁灭菇", "<color=#3D1400>作者：</color><color=red>梧萱梦汐X</color>\n\n<color=#3D1400>阳光：</color><color=red>400</color>\n<color=#3D1400>卡槽冷却：</color><color=red>80 秒</color>\n<color=#3D1400>韧性：</color><color=red>300</color>\n<color=#3D1400>融合：</color><color=red>毁灭菇 + 双子向日葵</color>\n\n<color=#3D1400>特点：</color><color=red>爆炸对全场僵尸造成 5400 的灰烬伤害，并在每个僵尸位置掉落大阳光，同时使场上各产光类植物的阳光生产间隔缩短一半。</color>");
		ManualLogSource log = Log;
		bool isEnabled = true;
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(28, 1, ref isEnabled);
		if (isEnabled)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[SunDoomShroom] 已加载 PlantID=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(5162);
		}
		log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
	}
}
