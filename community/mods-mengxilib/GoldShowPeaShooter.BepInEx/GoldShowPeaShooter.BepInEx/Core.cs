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

namespace GoldShowPeaShooter.BepInEx;

[BepInPlugin("goldshowpeashooter.bepinex", "GoldShowPeaShooter", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantId = 5159;

	public static readonly BulletType BulletTypeId = (BulletType)51591;

	public const int MaxHealth = 300;

	public const int SunCost = 1000;

	public const float CardCooldown = 60f;

	public const int PlantAttackDamage = 200;

	public const float AttackIntervalSeconds = 9.99f;

	public const float AttackIntervalStarGlimmerSeconds = 1.5f;

	public const int StarGlimmerRollPercent = 10;

	public const int BulletDamage = 2100000000;

	public const string AnimatorShootTriggerName = "shoot";

	public static ManualLogSource PluginLogger { get; private set; }

	public override void Load()
	{
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Expected I4, but got Unknown
		PluginLogger = Log;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<GoldShowPeaShooterBehaviour>();
		ClassInjector.RegisterTypeInIl2Cpp<GoldShowPeaShooterAnimBridge>();
		ClassInjector.RegisterTypeInIl2Cpp<GoldGodSnowPeaBulletDriver>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "goldshowpeashooter" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			Log.LogError("[GoldShowPeaShooter] 无法加载内嵌 AssetBundle：goldshowpeashooter");
			return;
		}
		GameObject gameObject = ResolvePlantPrefab(assetBundle);
		GameObject gameObject2 = ResolvePlantPreview(assetBundle);
		GameObject asset = assetBundle.GetAsset<GameObject>("Bullet_goldsnowPea");
		if (gameObject == null || gameObject2 == null)
		{
			Log.LogError("[GoldShowPeaShooter] AssetBundle 中需包含 GoldSnowPeashooterPrefab（或 GoldSnowPeaShooterPrefab）与 GoldSnowPeaShooterPreview");
			return;
		}
		if (asset == null)
		{
			Log.LogError("[GoldShowPeaShooter] AssetBundle 中需包含 Bullet_goldsnowPea");
			return;
		}
		CustomCore.RegisterCustomBullet<Bullet_snowPea>(BulletTypeId, asset);
		CustomCore.RegisterCustomPlant<SnowPeaShooter, GoldShowPeaShooterBehaviour>(5159, gameObject, gameObject2, new List<(int, int)>(), 9.99f, 0f, 200, 300, 60f, 1000);
		CustomCore.RegisterCustomCardToColorfulCards((PlantType)5159);
		CustomCore.AddPlantAlmanacStrings(5159, "神水滴射手", "<color=#3D1400>作者：</color><color=red>梧萱梦汐X</color>\n<color=#3D1400>阳光：</color><color=red>1000</color>\n<color=#3D1400>卡槽冷却：</color><color=red>60 秒</color>\n<color=#3D1400>韧性：</color><color=red>300</color>\n<color=#3D1400>面板攻击力：</color><color=red>200</color>\n\n<color=#3D1400>特点：</color><color=red>彩卡；全场仅能存在 1 株；\n每 9.99 秒发射 1 发神水滴，可无限穿透，造成 21 亿伤害并秒杀僵尸。</color>\n<color=#3D1400>星辉：</color><color=red>种植 " + 10 + "% 概率；星辉下每 " + 1.5f + " 秒发射 1 发（其余同本体）。</color>");
		ManualLogSource log = Log;
		bool isEnabled = true;
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(43, 2, ref isEnabled);
		if (isEnabled)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[GoldShowPeaShooter] 已加载 PlantID=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(5159);
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral(" BulletID=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted((int)BulletTypeId);
		}
		log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
	}

	private static GameObject ResolvePlantPrefab(AssetBundle ab)
	{
		return ab.GetAsset<GameObject>("GoldSnowPeashooterPrefab") ?? ab.GetAsset<GameObject>("GoldSnowPeaShooterPrefab");
	}

	private static GameObject ResolvePlantPreview(AssetBundle ab)
	{
		return ab.GetAsset<GameObject>("GoldSnowPeaShooterPreview") ?? ab.GetAsset<GameObject>("GoldSnowPeashooterPreview");
	}

	static Core()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
	}
}
