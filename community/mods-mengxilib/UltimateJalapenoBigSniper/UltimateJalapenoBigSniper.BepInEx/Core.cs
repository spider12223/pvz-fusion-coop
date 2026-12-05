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
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace UltimateJalapenoBigSniper.BepInEx;

[BepInPlugin("UltimateJalapenoBigSniper.BepInEx", "UltimateJalapenoBigSniper", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantID = 5124;

	private const int LaserTurretUltimateId = 946;

	private const int ObsidianJalapenoUltimateId = 977;

	private const int Toughness = 64000;

	public const int BaseAttackDamage = 1000;

	private const float AttackInterval = 0.6f;

	public const float SearchMaxAngle = 45f;

	public const int EnergyMax = 10;

	public const int EnergyStart = 1;

	public const int EnergyGainEveryZombieDeaths = 300;

	public const int EnergyCostPerCast = 1;

	public const float Trait1ReductionDurationSeconds = 30f;

	public const float Trait2DurationSeconds = 30f;

	public const int Trait2NeedLowToughPlantCount = 10;

	public const float Trait2LowToughRatio = 0.3f;

	public static int Trait1ID = -1;

	public static int Trait2ID = -1;

	public static GameObject LaserPrefabAsset;

	public override void Load()
	{
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<UltimateJalapenoBigSniperComponent>();
		Assembly executingAssembly = System.Reflection.Assembly.GetExecutingAssembly();
		AssetBundle assetBundle = null;
		try
		{
			assetBundle = CustomCore.GetAssetBundle(executingAssembly, "ultimatejalapenobigsniper" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		}
		catch
		{
		}
		if (assetBundle == null)
		{
			Log.LogError("[UltimateJalapenoBigSniper] AssetBundle 加载失败：未找到 embedded resource ultimatejalapenobigsniper");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("UltimateJalapenoBigSniperPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("UltimateJalapenoBigSniperPreview");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[UltimateJalapenoBigSniper] AssetBundle 中缺少 UltimateJalapenoBigSniperPrefab/UltimateJalapenoBigSniperPreview");
			return;
		}
		try
		{
			Il2CppArrayBase<UltimateBigSniper> componentsInChildren = asset.GetComponentsInChildren<UltimateBigSniper>(includeInactive: true);
			GameObject gameObject = (LaserPrefabAsset = assetBundle.GetAsset<GameObject>("UltimateJalapenoBigSniper_laser"));
			if (gameObject != null && componentsInChildren != null)
			{
				foreach (UltimateBigSniper item in componentsInChildren)
				{
					if (!((UnityEngine.Object)(object)item == null))
					{
						item.laserPrefab = gameObject;
					}
				}
			}
			try
			{
				Il2CppArrayBase<UltimateBigSniper> il2CppArrayBase = ((asset2 != null) ? asset2.GetComponentsInChildren<UltimateBigSniper>(includeInactive: true) : null);
				if (gameObject != null && il2CppArrayBase != null)
				{
					foreach (UltimateBigSniper item2 in il2CppArrayBase)
					{
						if (!((UnityEngine.Object)(object)item2 == null))
						{
							item2.laserPrefab = gameObject;
						}
					}
				}
			}
			catch
			{
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(61, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[UltimateJalapenoBigSniper] 绑定 laserPrefab 失败（不影响加载，但可能影响激光）：");
				bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
		}
		CustomCore.RegisterCustomPlant<UltimateBigSniper, UltimateJalapenoBigSniperComponent>(5124, asset, asset2, new List<(int, int)>
		{
			(946, 977),
			(977, 946)
		}, 0.6f, 0f, 1000, 64000, 0f, 0);
		if (!CustomCore.TypeMgrExtra.DoubleBoxPlants.Contains((PlantType)5124))
		{
			CustomCore.TypeMgrExtra.DoubleBoxPlants.Add((PlantType)5124);
		}
		try
		{
			CustomCore.AddUltimatePlant((PlantType)5124);
		}
		catch
		{
		}
		RegisterCustomTraits();
		RegisterAlmanac();
		Log.LogInfo("[UltimateJalapenoBigSniper] 终极强化黑曜石炮台（5124）加载完成");
	}

	private void RegisterCustomTraits()
	{
		try
		{
			Trait1ID = BuffCompat.RegisterCustomBuff("极致黑曜石：每次攻击附带大幅度击退；消耗能量后自身获得30秒无敌（免疫所有僵尸伤害）。", (BuffType)2, () => true, 0, (PlantType)5124, 1, BuffBgType.Day, (ZombieType)(-1), 756124, (PlantType)(-1), addProbability: false);
			Trait2ID = BuffCompat.RegisterCustomBuff("祭旗狂战士：每次攻击时有1%概率获得1点充能。", (BuffType)2, () => true, 0, (PlantType)5124, 1, BuffBgType.Day, (ZombieType)(-1), 756125, (PlantType)(-1), addProbability: false);
		}
		catch (Exception ex)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(35, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[UltimateJalapenoBigSniper] 注册词条失败：");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log.LogError(bepInExErrorLogInterpolatedStringHandler);
			Trait1ID = -1;
			Trait2ID = -1;
		}
	}

	private void RegisterAlmanac()
	{
		try
		{
			string name = "终极强化黑曜石炮台";
			string[] array = new string[5] { "<color=#3D1400>作者：</color><color=red>梧萱梦汐X、小机光</color>\n<color=#3D1400>韧性：</color><color=red>64000</color>\n<color=#3D1400>伤害：</color><color=red>1000×5/3秒</color>\n", null, null, null, null };
			int num = 1;
			array[num] = $"<color=#3D1400>索敌范围：</color><color=red>水平±{45f:0.#}°</color>\n";
			array[2] = "\n<color=#3D1400>融合配方：</color><color=red>究极激光炮台 + 究极黑曜石辣椒菇</color>\n\n<color=#3D1400>特点：</color>\n<color=red>①两格植物，无法被承伤，限伤1点。</color>\n\n<color=red>②发射激光，无限穿透，可对空；每次射击时若自身血量>2000，会扣血1000；伤害射速与血量成反比。</color>\n\n";
			int num2 = 3;
			array[num2] = $"<color=red>③出场充能：1，最高{10}点；场上每死亡{300}只僵尸获得1点充能；每次手动点击消耗{1}点充能。</color>\n";
			array[4] = "\n<color=red>④主动技：消耗1点充能，在每行释放一次火爆辣椒效果（不受减伤影响）并释放一次寒冰菇效果；并为全场植物回复各自50%最大韧性，同时全场植物获得3秒无敌与防碾压。</color>\n\n<color=red>⑤解场：当场上任意植物将因受伤死亡时，自动消耗1点充能将其保留为1血，并立刻触发一次“主动技”。</color>\n\n<color=#3D1400>词条1：</color><color=red>极致黑曜石（每次攻击附带大幅度击退；消耗能量后自身获得30秒无敌，免疫所有僵尸伤害）</color>\n<color=#3D1400>词条2：</color><color=red>祭旗狂战士（每次攻击时有1%概率获得1点充能）</color>\n";
			string description = string.Concat(array);
			CustomCore.AddPlantAlmanacStrings(5124, name, description);
		}
		catch (Exception ex)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(35, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[UltimateJalapenoBigSniper] 注册图鉴失败：");
				bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
		}
	}
}
