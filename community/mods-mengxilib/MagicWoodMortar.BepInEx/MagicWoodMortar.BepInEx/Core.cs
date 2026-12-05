using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using Il2CppInterop.Runtime.Injection;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace MagicWoodMortar.BepInEx;

public static class Core
{
	public const int PlantId = 5186;

	public const int MagicFlowerPlantId = 5185;

	public const int RedWoodMortarPlantId = 5143;

	public static readonly BulletType BulletTypeId = (BulletType)51861;

	public const int BaseAttackDamage = 80;

	public const int MaxHealth = 300;

	public const int SunCost = 175;

	public const int MaxMana = 120;

	public const int RightClickManaGain = 20;

	public const int LaserManaCostPerSecond = 20;

	public const int LaserDamagePerTick = 20;

	public const int LaserTicksPerSecond = 6;

	public const float LaserHitStunSeconds = 0.5f;

	public const float BulletHitStunSeconds = 0.5f;

	public const int SicknessAttackPenalty = 10;

	public const float SicknessDurationSeconds = 5f;

	public const float AttackIntervalSeconds = 1.5f;

	public const float DefaultFlightTime = 1.275f;

	public const float PrefabRootScaleMultiplier = 1.5f;

	public const string AnimatorSuperSkillTriggerName = "superskill";

	public static ManualLogSource PluginLogger { get; private set; } = null;

	public static GameObject LaserPrefab { get; private set; }

	public static void Register(BasePlugin host)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Expected I4, but got Unknown
		ManualLogSource manualLogSource = (PluginLogger = host.Log);
		ClassInjector.RegisterTypeInIl2Cpp<MagicWoodMortarBehaviour>();
		ClassInjector.RegisterTypeInIl2Cpp<MagicWoodMortarAnimBridge>();
		ClassInjector.RegisterTypeInIl2Cpp<MagicWoodMortarLaserController>();
		ClassInjector.RegisterTypeInIl2Cpp<MagicWoodMortarStiffStunState>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "magicwoodmortar" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			manualLogSource.LogError("[魔力迫击炮] 无法加载内嵌 AssetBundle：magicwoodmortar");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("Bullet_magicwoodmortar");
		if (asset == null)
		{
			manualLogSource.LogError("[魔力迫击炮] AssetBundle 中需包含 Bullet_magicwoodmortar");
			return;
		}
		CustomCore.RegisterCustomBullet<Bullet_cabbage>(BulletTypeId, asset);
		LaserPrefab = assetBundle.GetAsset<GameObject>("MagicWoodMortar_laser");
		if (LaserPrefab == null)
		{
			manualLogSource.LogWarning("[魔力迫击炮] AssetBundle 中未找到 MagicWoodMortar_laser，激光特效不可用");
		}
		GameObject asset2 = assetBundle.GetAsset<GameObject>("MagicWoodMortarPrefab");
		GameObject asset3 = assetBundle.GetAsset<GameObject>("MagicWoodMortarPreview");
		if (asset2 == null || asset3 == null)
		{
			manualLogSource.LogError("[魔力迫击炮] AssetBundle 中需包含 MagicWoodMortarPrefab、MagicWoodMortarPreview");
			return;
		}
		MulRootScale(asset2, 1.5f);
		MulRootScale(asset3, 1.5f);
		List<(int, int)> fusions = new List<(int, int)>
		{
			(5185, 5143),
			(5143, 5185)
		};
		CustomCore.RegisterCustomPlant<CabbageCannon, MagicWoodMortarBehaviour>(5186, asset2, asset3, fusions, 1.5f, 0f, 80, 300, 7.5f, 175);
		CustomCore.RegisterCustomCardToColorfulCards((PlantType)5186);
		CustomCore.CustomPlantClicks[(PlantType)5186] = OnPlantLeftClicked;
		CustomCore.AddPlantAlmanacStrings(5186, "魔力迫击炮", "<color=#3D1400>作者：</color><color=red>梧萱梦汐X、橙源是咸鱼</color>\n\n<color=#3D1400>韧性：</color><color=red>300</color>\n<color=#3D1400>价格：</color><color=red>175</color>\n<color=#3D1400>攻击：</color><color=red>80 / 1.5 秒</color>\n<color=#3D1400>融合配方：</color><color=red>魔力花 + 红木迫击炮</color>\n\n<color=#3D1400>特性</color>\n<color=red>①三行索敌发射迫击弹，命中施加 0.5 秒僵直；②魔力上限 120；③左键充盈发射穿透激光（每秒消耗 20 魔力，对命中敌人每秒 6 次 20 点伤害并僵直 0.5 秒），直至魔力耗尽；④右键补充 20 点魔力并获得一层魔力病。</color>\n\n<color=red>魔力病：攻击力下降 10 点，持续 5 秒。</color>");
		bool isEnabled = true;
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(32, 2, ref isEnabled);
		if (isEnabled)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[魔力迫击炮] 已注册，PlantID=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(5186);
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("，BulletType=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted((int)BulletTypeId);
		}
		manualLogSource.LogInfo(bepInExInfoLogInterpolatedStringHandler);
	}

	private static void OnPlantLeftClicked(Plant plant)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		try
		{
			CabbageCannon val = (CabbageCannon)(object)((plant is CabbageCannon) ? plant : null);
			if (!((UnityEngine.Object)(object)val == null) && (int)((Plant)val).thePlantType == 5186)
			{
				((Component)(object)val).GetComponent<MagicWoodMortarBehaviour>()?.TryStartLaser();
			}
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(13, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[魔力迫击炮] 左键技能：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	private static void MulRootScale(GameObject go, float factor)
	{
		go.transform.localScale *= factor;
	}

	static Core()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
	}
}
