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

namespace BambooWoodMortar.BepInEx;

public static class Core
{
	public const int PlantId = 5149;

	public const int JungleBambooPlantId = 5118;

	public const int RedWoodMortarPlantId = 5143;

	public static readonly BulletType NormalBulletType = (BulletType)51491;

	public static readonly BulletType HeavyBulletType = (BulletType)51492;

	public const float AttackIntervalSeconds = 1.5f;

	public const float NormalHitStunSeconds = 0.75f;

	public const float HeavyHitStunSeconds = 30f;

	public const float StiffStunToughnessLossRatio = 0.2f;

	public const int HeavyBulletDamage = 1000;

	public const int ClickHeavyHealthCost = 1000;

	public const float HealIntervalSeconds = 20f;

	public const int HealAmount = 500;

	public const int AttacksPerPeriodicHeavy = 15;

	public const float PrefabRootScaleMultiplier = 1.5f;

	public const float DefaultFlightTime = 1.275f;

	public static ManualLogSource PluginLogger { get; private set; }

	public static void Register(BasePlugin host)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Expected I4, but got Unknown
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Expected I4, but got Unknown
		ManualLogSource manualLogSource = (PluginLogger = host.Log);
		ClassInjector.RegisterTypeInIl2Cpp<BambooWoodMortarBehaviour>();
		ClassInjector.RegisterTypeInIl2Cpp<BambooWoodMortarStiffStunState>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "bamboowoodmortar" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			manualLogSource.LogError("[丛竹迫击炮] 无法加载内嵌 AssetBundle：bamboowoodmortar");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("Bullet_bamboowoodmortar");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("Bullet_bamboowoodmortar2");
		if (asset == null || asset2 == null)
		{
			manualLogSource.LogError("[丛竹迫击炮] AssetBundle 中需包含 Bullet_bamboowoodmortar、Bullet_bamboowoodmortar2");
			return;
		}
		CustomCore.RegisterCustomBullet<Bullet_cabbage>(NormalBulletType, asset);
		CustomCore.RegisterCustomBullet<Bullet_cabbage>(HeavyBulletType, asset2);
		GameObject asset3 = assetBundle.GetAsset<GameObject>("BamboowoodMortarPrefab");
		GameObject asset4 = assetBundle.GetAsset<GameObject>("BamboowoodMortarPreview");
		if (asset3 == null || asset4 == null)
		{
			manualLogSource.LogError("[丛竹迫击炮] AssetBundle 中需包含 BamboowoodMortarPrefab、BamboowoodMortarPreview");
			return;
		}
		MulRootScale(asset3, 1.5f);
		List<(int, int)> fusions = new List<(int, int)>
		{
			(5118, 5143),
			(5143, 5118)
		};
		CustomCore.RegisterCustomPlant<CabbageCannon, BambooWoodMortarBehaviour>(5149, asset3, asset4, fusions, 1.5f, 0f, 100, 6000, 7.5f, 175);
		CustomCore.RegisterCustomCardToColorfulCards((PlantType)5149);
		CustomCore.CustomPlantClicks[(PlantType)5149] = OnPlantClicked;
		CustomCore.AddPlantAlmanacStrings(5149, "丛竹迫击炮", "<color=#3D1400>作者：</color><color=red>梧萱梦汐X、橙源是咸鱼</color>\n\n<color=#3D1400>阳光：</color><color=red>175</color>\n<color=#3D1400>卡槽冷却：</color><color=red>7.5 秒</color>\n<color=#3D1400>韧性：</color><color=red>6000</color>\n<color=#3D1400>伤害：</color><color=red>100 / 1.5 秒</color>\n<color=#3D1400>融合配方：</color><color=red>丛林竹 + 红木迫击炮</color>\n<color=#3D1400>特点：</color><color=red>①子弹命中施加僵直（普通弹 0.75 秒、竹甲重弹 30 秒；同档重新计时，短僵直不打断长僵直；僵直中损失韧性超 20% 或到时苏醒）；②每 20 秒回复 500 韧性；③点击植物消耗 1000 生命值发射一枚竹甲重弹（三行内有目标时）；④每攻击 15 次自动发射一枚竹甲重弹；⑤竹甲重弹 1000 伤害。</color>");
		bool isEnabled = true;
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(31, 3, ref isEnabled);
		if (isEnabled)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[丛竹迫击炮] 已注册，PlantID=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(5149);
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("，普通弹=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted((int)NormalBulletType);
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("，竹甲重弹=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted((int)HeavyBulletType);
		}
		manualLogSource.LogInfo(bepInExInfoLogInterpolatedStringHandler);
	}

	private static void OnPlantClicked(Plant plant)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		try
		{
			CabbageCannon val = (CabbageCannon)(object)((plant is CabbageCannon) ? plant : null);
			if (!((UnityEngine.Object)(object)val == null) && (int)((Plant)val).thePlantType == 5149 && ((Plant)val).thePlantHealth >= 1000 && !((UnityEngine.Object)(object)BambooWoodMortarPatches.FindNearestZombieIn3Rows(val) == null))
			{
				((Plant)val).thePlantHealth = ((Plant)val).thePlantHealth - 1000;
				((Plant)val).UpdateText();
				if ((UnityEngine.Object)(object)BambooWoodMortarPatches.FireMortarBullet(val, useHeavyShell: true) == null)
				{
					((Plant)val).thePlantHealth = ((Plant)val).thePlantHealth + 1000;
					((Plant)val).UpdateText();
				}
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
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[丛竹迫击炮] 点击技能：");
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
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}
}
