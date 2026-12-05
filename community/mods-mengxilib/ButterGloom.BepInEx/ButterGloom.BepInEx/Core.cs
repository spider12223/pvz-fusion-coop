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

namespace ButterGloom.BepInEx;

[BepInPlugin("buttergloom.bepinex", "ButterGloom", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantId = 5158;

	public const int FusionGloomShroomId = 1070;

	public const int FusionKernelPultId = 28;

	public const int MaxHealth = 300;

	public const int SunCost = 500;

	public const float CardCooldown = 30f;

	public const int AttackDamage = 200;

	public const float AttackIntervalSeconds = 1.5f;

	public const float MeleeDetectRadius = 5f;

	public const int GloomParticleId = 37;

	public const int StarGlimmerRollPercent = 10;

	public const int BulletAreaGridRange = 2;

	public const int BulletAreaGridRangeStar = 3;

	public const int GloomMaxRow = 2;

	public const int GloomMaxRowStar = 3;

	public const float MeleeDetectRadiusStar = 7f;

	public const int GloomSpraySoundId = 1;

	public const float GloomSpraySoundVolume = 0.5f;

	public const float GloomSpraySoundPitch = 1f;

	public const float EightWayBulletSpeedMultiplier = 1.5f;

	public static ManualLogSource PluginLogger { get; private set; }

	public override void Load()
	{
		PluginLogger = Log;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<ButterGloomBehaviour>();
		ClassInjector.RegisterTypeInIl2Cpp<ButterGloomAnimBridge>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "buttergloom" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			Log.LogError("[ButterGloom] 无法加载内嵌 AssetBundle：buttergloom");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("ButterGloomPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("ButterGloomPreview");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[ButterGloom] AssetBundle 中需包含 ButterGloomPrefab、ButterGloomPreview");
			return;
		}
		List<(int, int)> fusions = new List<(int, int)>
		{
			(1070, 28),
			(28, 1070)
		};
		CustomCore.RegisterCustomPlant<GloomShroom, ButterGloomBehaviour>(5158, asset, asset2, fusions, 1.5f, 0f, 200, 300, 30f, 500);
		CustomCore.AddPlantAlmanacStrings(5158, "黄油忧郁菇", "<color=#3D1400>作者：</color><color=red>梧萱梦汐X</color>\n<color=#3D1400>阳光：</color><color=red>500</color>\n<color=#3D1400>卡槽冷却：</color><color=red>30 秒</color>\n<color=#3D1400>韧性：</color><color=red>300</color>\n<color=#3D1400>伤害：</color><color=red>200</color>\n<color=#3D1400>融合配方：</color><color=red>忧郁菇 + 玉米投手</color>\n\n<color=#3D1400>特点：</color><color=red>自身周围 5×5 有僵尸时向周围喷射四次烟雾；\n每次喷射烟雾的同时向八个方向直线发射子弹，50% 为玉米弹、50% 为黄油弹。</color>\n<color=#3D1400>星辉：</color><color=red>种植 " + 10 + "% 概率为星辉；星辉下索敌范围为 7×7，\n玉米弹与黄油弹无限穿透。</color>");
		ManualLogSource log = Log;
		bool isEnabled = true;
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(26, 1, ref isEnabled);
		if (isEnabled)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[ButterGloom] 已加载 PlantID=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(5158);
		}
		log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
	}
}
