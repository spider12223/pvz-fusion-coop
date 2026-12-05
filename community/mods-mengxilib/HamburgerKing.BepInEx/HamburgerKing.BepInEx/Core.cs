using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using BepInEx;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace HamburgerKing.BepInEx;

[BepInPlugin("hamburgerking.bepinex", "HamburgerKing", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantId = 5172;

	public const int MaxHealth = 32000;

	public const int SunCost = 600;

	public const float CardCooldown = 7.5f;

	public const int AttackDamage = 888;

	public const int DamageCapPerHit = 1000;

	public const float AttackIntervalSeconds = 1.5f;

	public const float BigSunIntervalSeconds = 5f;

	public const int AttackRoundCount = 6;

	public const float AttackRoundIntervalSeconds = 0.1f;

	public const int StarGlimmerRollPercent = 10;

	public const string AnimatorShootTriggerName = "shoot";

	public static readonly BulletType[] RandomBulletTypes;

	public static ManualLogSource PluginLogger { get; private set; }

	public override void Load()
	{
		PluginLogger = Log;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<HamburgerKingBehaviour>();
		ClassInjector.RegisterTypeInIl2Cpp<HamburgerKingAnimBridge>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "hamburgerking" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			Log.LogError("[HamburgerKing] 无法加载内嵌 AssetBundle：hamburgerking");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("HamburgerKingPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("HamburgerKingPreview");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[HamburgerKing] AssetBundle 中需包含 HamburgerKingPrefab、HamburgerKingPreview");
			return;
		}
		CustomCore.RegisterCustomPlant<Hamburger, HamburgerKingBehaviour>(5172, asset, asset2, new List<(int, int)>(), 1.5f, 0f, 888, 32000, 7.5f, 600);
		try
		{
			CustomCore.RegisterCustomCardToColorfulCards((PlantType)5172);
		}
		catch (Exception ex)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(23, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[HamburgerKing] 彩卡注册警告：");
				bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
		}
		RegisterTypeTags();
		CustomCore.AddPlantAlmanacStrings(5172, "汉堡王", "<color=#3D1400>作者：</color><color=red>梧萱梦汐X</color>\n\n<color=#3D1400>韧性：</color><color=red>32000</color>\n<color=#3D1400>阳光：</color><color=red>600</color>\n<color=#3D1400>卡槽冷却：</color><color=red>7.5 秒</color>\n<color=#3D1400>伤害：</color><color=red>888</color>\n\n<color=#3D1400>特点：</color><color=red>彩卡，高坚果类，限伤 1000，每 5 秒生产 1 枚大阳光，种植 " + 10 + "% 概率星辉；\n每次攻击散射 6 轮随机类型子弹（黄油、豌豆、冰瓜、大阳光、仙人掌、西瓜）；\n星辉状态下子弹无限穿透。</color>");
		ManualLogSource log2 = Log;
		bool isEnabled2 = true;
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(28, 1, ref isEnabled2);
		if (isEnabled2)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[HamburgerKing] 已加载 PlantID=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(5172);
		}
		log2.LogInfo(bepInExInfoLogInterpolatedStringHandler);
	}

	private static void RegisterTypeTags()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		PlantType item = (PlantType)5172;
		if (!CustomCore.TypeMgrExtra.IsNut.Contains(item))
		{
			CustomCore.TypeMgrExtra.IsNut.Add(item);
		}
		if (!CustomCore.TypeMgrExtra.IsTallNut.Contains(item))
		{
			CustomCore.TypeMgrExtra.IsTallNut.Add(item);
		}
	}

	static Core()
	{
		BulletType[] array = new BulletType[] { (BulletType)55, (BulletType)0, (BulletType)60, (BulletType)165, (BulletType)37, (BulletType)59 }; // data read from the original DLL
		RandomBulletTypes = array;
	}
}
