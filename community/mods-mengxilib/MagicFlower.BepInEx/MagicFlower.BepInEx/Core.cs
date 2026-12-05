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

namespace MagicFlower.BepInEx;

public static class Core
{
	public const int PlantId = 5185;

	public static readonly BulletType BulletTypeId = (BulletType)51851;

	public const int BaseAttackDamage = 150;

	public const int MaxHealth = 300;

	public const int SunCost = 150;

	public const int MaxMana = 40;

	public const int ClickManaCost = 20;

	public const int LowManaReplenishAmount = 20;

	public const int SicknessAttackPenalty = 10;

	public const float ManaRegenIntervalSeconds = 1.5f;

	public const float SicknessDurationSeconds = 5f;

	public const float DefaultFlightTime = 1.275f;

	public const float PrefabRootScaleMultiplier = 1.1f;

	public static ManualLogSource PluginLogger { get; private set; } = null;

	public static void Register(BasePlugin host)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Expected I4, but got Unknown
		ManualLogSource manualLogSource = (PluginLogger = host.Log);
		ClassInjector.RegisterTypeInIl2Cpp<MagicFlowerBehaviour>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "magicflower" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			manualLogSource.LogError("[魔力花] 无法加载内嵌 AssetBundle：magicflower");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("Bullet_magicflower");
		if (asset == null)
		{
			manualLogSource.LogError("[魔力花] AssetBundle 中需包含 Bullet_magicflower");
			return;
		}
		CustomCore.RegisterCustomBullet<Bullet_cabbage>(BulletTypeId, asset);
		GameObject asset2 = assetBundle.GetAsset<GameObject>("MagicFlowerPrefab");
		GameObject asset3 = assetBundle.GetAsset<GameObject>("MagicFlowerPreview");
		if (asset2 == null || asset3 == null)
		{
			manualLogSource.LogError("[魔力花] AssetBundle 中需包含 MagicFlowerPrefab、MagicFlowerPreview");
			return;
		}
		MulRootScale(asset2, 1.1f);
		MulRootScale(asset3, 1.1f);
		List<(int, int)> fusions = new List<(int, int)>();
		CustomCore.RegisterCustomPlant<CabbageCannon, MagicFlowerBehaviour>(5185, asset2, asset3, fusions, 1.5f, 0f, 150, 300, 7.5f, 150);
		CustomCore.RegisterCustomCardToColorfulCards((PlantType)5185);
		CustomCore.CustomPlantClicks[(PlantType)5185] = OnPlantClicked;
		CustomCore.AddPlantAlmanacStrings(5185, "魔力花", "<color=#3D1400>作者：</color><color=red>梧萱梦汐X、橙源是咸鱼</color>\n\n<color=#3D1400>韧性：</color><color=red>300</color>\n<color=#3D1400>价格：</color><color=red>150</color>\n<color=#3D1400>攻击：</color><color=red>150</color>\n\n<color=#3D1400>特性</color>\n<color=red>具有40点魔力上限，点击消耗20点魔力发射一枚魔力星（迫击类子弹），魔力小于20点时点击会补充20点魔力，但会使该植物获得一层的魔力病，魔力每1.5秒补充1点，魔力出场时为满状态</color>\n\n<color=red>魔力病：使植物的攻击力下降10点，持续5秒</color>\n\n<color=#3D1400>宝开语</color>\n<color=red>魔力花的周围总是堆满魔力药水，听说他是某位商人的供货商，实际上里面装的是因为魔力花晕魔力病而吐出来的花蜜，相比于正常的魔力药水效果大打折扣，作为饮料却极为畅销</color>");
		bool isEnabled = true;
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(30, 2, ref isEnabled);
		if (isEnabled)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[魔力花] 已注册，PlantID=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(5185);
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("，BulletType=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted((int)BulletTypeId);
		}
		manualLogSource.LogInfo(bepInExInfoLogInterpolatedStringHandler);
	}

	private static void OnPlantClicked(Plant plant)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		try
		{
			CabbageCannon val = (CabbageCannon)(object)((plant is CabbageCannon) ? plant : null);
			if ((UnityEngine.Object)(object)val == null || (int)((Plant)val).thePlantType != 5185)
			{
				return;
			}
			MagicFlowerBehaviour component = ((Component)(object)val).GetComponent<MagicFlowerBehaviour>();
			if (component == null)
			{
				return;
			}
			if (component.Mana >= 20)
			{
				if (!((UnityEngine.Object)(object)MagicFlowerPatches.FindNearestZombieInRow(val) == null) && component.TryConsumeMana(20))
				{
					if ((UnityEngine.Object)(object)MagicFlowerPatches.FireOneMortarBullet(val) == null)
					{
						component.AddMana(20);
					}
					((Plant)val).UpdateText();
				}
			}
			else
			{
				component.AddMana(20);
				component.AddMagicSickness();
				((Plant)val).UpdateText();
			}
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(11, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[魔力花] 点击技能：");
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
