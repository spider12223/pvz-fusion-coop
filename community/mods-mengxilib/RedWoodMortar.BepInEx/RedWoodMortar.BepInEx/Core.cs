using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using System.Reflection;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using Il2CppInterop.Runtime.Injection;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace RedWoodMortar.BepInEx;

public static class Core
{
	public const int PlantId = 5143;

	public static readonly BulletType BulletTypeId = (BulletType)51431;

	public const float AttackIntervalSeconds = 1.5f;

	public const float HitStunSeconds = 0.5f;

	public const float StiffStunToughnessLossRatio = 0.2f;

	public const float PrefabRootScaleMultiplier = 1.5f;

	public const float DefaultFlightTime = 1.275f;

	public static ManualLogSource PluginLogger { get; private set; }

	public static void Register(BasePlugin host)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Expected I4, but got Unknown
		ManualLogSource manualLogSource = (PluginLogger = host.Log);
		ClassInjector.RegisterTypeInIl2Cpp<RedWoodMortarBehaviour>();
		ClassInjector.RegisterTypeInIl2Cpp<RedWoodMortarStiffStunState>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "redwoodmortar" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			manualLogSource.LogError("[红木迫击炮] 无法加载内嵌 AssetBundle：redwoodmortar");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("Bullet_redwoodmortar");
		if (asset == null)
		{
			manualLogSource.LogError("[红木迫击炮] AssetBundle 中需包含 Bullet_redwoodmortar");
			return;
		}
		CustomCore.RegisterCustomBullet<Bullet_cabbage>(BulletTypeId, asset);
		GameObject asset2 = assetBundle.GetAsset<GameObject>("RedwoodMortarPrefab");
		GameObject asset3 = assetBundle.GetAsset<GameObject>("RedwoodMortarPreview");
		if (asset2 == null || asset3 == null)
		{
			manualLogSource.LogError("[红木迫击炮] AssetBundle 中需包含 RedwoodMortarPrefab、RedwoodMortarPreview");
			return;
		}
		MulRootScale(asset2, 1.5f);
		List<(int, int)> fusions = new List<(int, int)>();
		CustomCore.RegisterCustomPlant<CabbageCannon, RedWoodMortarBehaviour>(5143, asset2, asset3, fusions, 1.5f, 0f, 80, 300, 7.5f, 175);
		CustomCore.RegisterCustomCardToColorfulCards((PlantType)5143);
		CustomCore.AddPlantAlmanacStrings(5143, "红木迫击炮", "<color=#3D1400>作者：</color><color=red>梧萱梦汐X、橙源是咸鱼</color>\n\n<color=#3D1400>阳光：</color><color=red>175</color>\n<color=#3D1400>卡槽冷却：</color><color=red>7.5 秒</color>\n<color=#3D1400>韧性：</color><color=red>300</color>\n<color=#3D1400>伤害：</color><color=red>80 / 1.5 秒（每次 1 发）</color>\n<color=#3D1400>特点：</color><color=red>彩卡。①索敌：本行及上下共三行前方最近僵尸\n②发射子弹（每次 1 发，三行内最近僵尸）；③子弹命中施加僵直（约 0.5 秒，不叠加；眩晕中损失韧性超 20% 或到时苏醒）</color>");
		bool isEnabled = true;
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(32, 2, ref isEnabled);
		if (isEnabled)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[红木迫击炮] 已注册，PlantID=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(5143);
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("，BulletType=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted((int)BulletTypeId);
		}
		manualLogSource.LogInfo(bepInExInfoLogInterpolatedStringHandler);
	}

	private static void MulRootScale(GameObject go, float factor)
	{
		go.transform.localScale *= factor;
	}

	static Core()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
	}
}
