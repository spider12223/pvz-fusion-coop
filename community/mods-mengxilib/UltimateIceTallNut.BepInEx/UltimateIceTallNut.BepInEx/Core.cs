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
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Injection;
using Il2CppSystem;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace UltimateIceTallNut.BepInEx;

[BepInPlugin("ultimateicetallnut.bepinex", "UltimateIceTallNut", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantId = 5150;

	public const int FusionIceTallNut = 1039;

	public const int FusionIceSuperGatling = 1165;

	public const float AttackVolleyIntervalSeconds = 2f;

	public const int RegisteredAttackDamage = 200;

	public const float PeriodicSeconds = 30f;

	public const int PeriodicSelfHeal = 4500;

	public const int DamageCapPerHit = 200;

	public const int FreezeHealPercentOfMaxHealth = 15;

	public const float UltimateDurationSeconds = 5f;

	public const float UltimateBurstIntervalSeconds = 0.02f;

	public const int UltimateBulletsPerBurst = 2;

	public const int UltimateTriggerSelfHeal = 1500;

	public const float PeaStaggerSeconds = 0.066f;

	public const int PeasPerVolley = 6;

	public const float UltimateTriggerChancePercent = 12f;

	public const float UltimateTriggerChanceWithRapidBurstPercent = 36f;

	public const int AttackDamageWithPrecisionShot = 400;

	public const UltiBuff TravelBuffRapidBurst = (UltiBuff)50;

	public const UltiBuff TravelBuffPrecisionShot = (UltiBuff)51;

	public const int TravelBuffSourcePlantId = 1165;

	public static int BuffRapidBurstId = 50;

	public static int BuffPrecisionShotId = 51;

	public const float AuraColdTickSeconds = 0.2f;

	public const float AuraColdDurationSeconds = 3f;

	public const int AuraColdLevel = 1;

	public const int IceBeanPlantId = 241;

	public static readonly BulletType ExtremeIceBulletType = (BulletType)97;

	public static ManualLogSource PluginLogger { get; private set; }

	public override void Load()
	{
		PluginLogger = Log;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<UltimateIceTallNutBehaviour>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "ultimateicetallnut" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			Log.LogError("[UltimateIceTallNut] 无法加载内嵌 AssetBundle：ultimateicetallnut");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("UltimateIceTallNutPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("UltimateIceTallNutPreview");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[UltimateIceTallNut] AssetBundle 中需包含 UltimateIceTallNutPrefab、UltimateIceTallNutPreview");
			return;
		}
		List<(int, int)> fusions = new List<(int, int)>
		{
			(1039, 1165),
			(1165, 1039)
		};
		CustomCore.RegisterCustomPlant<SuperSnowGatling, UltimateIceTallNutBehaviour>(5150, asset, asset2, fusions, 2f, 0f, 200, 96000, 60f, 500);
		CustomCore.AddPlantAlmanacStrings(5150, "究极高冰果", "<color=#3D1400>作者：</color><color=red>梧萱梦汐X</color>\n\n<color=#3D1400>阳光：</color><color=red>500</color>\n<color=#3D1400>卡槽冷却：</color><color=red>60 秒</color>\n<color=#3D1400>韧性：</color><color=red>96000</color>\n<color=#3D1400>攻击力：</color><color=red>200</color>\n<color=#3D1400>融合配方：</color><color=red>寒冰高坚果 + 寒冰超级机枪射手</color>\n<color=#3D1400>特点：</color><color=red>高坚果，免疫碾压，雪原冰植物，限伤 200；\n\n前方有僵尸时每 2 秒发射 6 发寒冰豌豆；若自身所在格周围 3×3 内有极冰寒豆，则改为发射极冰豆；每次攻击有 3% 概率进入 5 秒大招：向右连射大量子弹，并回复自身 1500 生命；\n\n在场时，为自身所在格周围 3×3 范围内的僵尸持续施加寒冷状态；\n\n每 30 秒为自身回复 4500 生命；\n\n受到寒冰菇全场冻结效果时，回复最大生命值的 15%。</color>\n\n<color=#3D1400>词条1：</color><color=red>极速爆发：每次攻击进入大招的概率乘以3。</color>\n<color=#3D1400>词条2：</color><color=red>精准射击：攻击力乘以2</color>");
		BindExistingTravelUltimateBuffs();
		ManualLogSource log = Log;
		bool isEnabled = true;
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(33, 1, ref isEnabled);
		if (isEnabled)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[UltimateIceTallNut] 已加载 PlantID=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(5150);
		}
		log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
	}

	private void BindExistingTravelUltimateBuffs()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			CustomCore.AddUltimatePlant((PlantType)5150);
			object buff = 50;
			object buff2 = 51;
			PlantType key = (PlantType)1165;
			if (TravelDictionary.PlantInfo.TryGetValue(key, out var value) && value.Item2 != null && value.Item3 != null)
			{
				buff = value.Item2;
				buff2 = value.Item3;
				ManualLogSource pluginLogger = PluginLogger;
				if (pluginLogger != null)
				{
					bool isEnabled = true;
					BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(43, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[UltimateIceTallNut] 已从 PlantID=");
						bepInExInfoLogInterpolatedStringHandler.AppendFormatted(1165);
						bepInExInfoLogInterpolatedStringHandler.AppendLiteral(" 继承旅行究极词条绑定");
					}
					pluginLogger.LogInfo(bepInExInfoLogInterpolatedStringHandler);
				}
			}
			EnsurePlantInfo((PlantType)5150, (PlantType)5150, buff, buff2, isStrongUltimate: true);
			AddCustomPlantInfoBuff((PlantType)5150, (BuffType)1, BuffRapidBurstId);
			AddCustomPlantInfoBuff((PlantType)5150, (BuffType)1, BuffPrecisionShotId);
			ManualLogSource log = Log;
			bool isEnabled2 = true;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler2 = new BepInExInfoLogInterpolatedStringHandler(44, 2, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExInfoLogInterpolatedStringHandler2.AppendLiteral("[UltimateIceTallNut] 已绑定原版旅行究极词条：极速爆发=");
				bepInExInfoLogInterpolatedStringHandler2.AppendFormatted(BuffRapidBurstId);
				bepInExInfoLogInterpolatedStringHandler2.AppendLiteral("，精准射击=");
				bepInExInfoLogInterpolatedStringHandler2.AppendFormatted(BuffPrecisionShotId);
			}
			log.LogInfo(bepInExInfoLogInterpolatedStringHandler2);
		}
		catch (System.Exception ex)
		{
			ManualLogSource log2 = Log;
			bool isEnabled3 = true;
			BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(34, 1, ref isEnabled3);
			if (isEnabled3)
			{
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[UltimateIceTallNut] 绑定原版旅行究极词条失败：");
				bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log2.LogWarning(bepInExWarningLogInterpolatedStringHandler);
		}
	}

	private static void EnsurePlantInfo(PlantType plantType, PlantType subType, object buff1, object buff2, bool isStrongUltimate)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		if (!TravelDictionary.PlantInfo.ContainsKey(plantType))
		{
			Il2CppSystem.ValueTuple<Il2CppSystem.Nullable<PlantType>, Il2CppSystem.Object, Il2CppSystem.Object, bool> valueTuple = new Il2CppSystem.ValueTuple<Il2CppSystem.Nullable<PlantType>, Il2CppSystem.Object, Il2CppSystem.Object, bool>();
			valueTuple.Item1 = new Il2CppSystem.Nullable<PlantType>(subType);
			valueTuple.Item4 = isStrongUltimate;
			TravelDictionary.PlantInfo.Add(plantType, valueTuple);
		}
		Il2CppSystem.ValueTuple<Il2CppSystem.Nullable<PlantType>, Il2CppSystem.Object, Il2CppSystem.Object, bool> valueTuple2 = TravelDictionary.PlantInfo[plantType];
		if (buff1 != null)
		{
			valueTuple2.Item2 = CoerceUltiBuffObject(buff1);
		}
		if (buff2 != null)
		{
			valueTuple2.Item3 = CoerceUltiBuffObject(buff2);
		}
		valueTuple2.Item4 = isStrongUltimate;
		TravelDictionary.PlantInfo[plantType] = valueTuple2;
		if (!TravelDictionary.allStrongUltimtePlant.Contains(plantType))
		{
			TravelDictionary.allStrongUltimtePlant.Add(plantType);
		}
	}

	private static Il2CppSystem.Object CoerceUltiBuffObject(object buff)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected I4, but got Unknown
		if (buff is Il2CppSystem.Object result)
		{
			return result;
		}
		int num = ((!(buff is UltiBuff)) ? System.Convert.ToInt32(buff) : ((int)(UltiBuff)buff));
		return Il2CppSystem.Enum.Parse(Il2CppType.From(typeof(UltiBuff)), num.ToString());
	}

	private static void AddCustomPlantInfoBuff(PlantType plantType, BuffType buffType, int buffId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		(BuffType, int) item = (buffType, buffId);
		if (CustomCore.CustomPlantInfo.TryGetValue(plantType, out List<(BuffType, int)> value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				if (value[i].Item1 == buffType && value[i].Item2 == buffId)
				{
					return;
				}
			}
			value.Add(item);
		}
		else
		{
			CustomCore.CustomPlantInfo.Add(plantType, new List<(BuffType, int)> { item });
		}
	}

	internal static bool HasRapidBurstTravelBuff()
	{
		try
		{
			return Lawnf.TravelUltimate((UltiBuff)50);
		}
		catch
		{
			return false;
		}
	}

	internal static bool HasPrecisionShotTravelBuff()
	{
		try
		{
			return Lawnf.TravelUltimate((UltiBuff)51);
		}
		catch
		{
			return false;
		}
	}

	internal static float GetUltimateTriggerChancePercent()
	{
		if (!HasRapidBurstTravelBuff())
		{
			return 12f;
		}
		return 36f;
	}

	internal static int GetVolleyAttackDamage()
	{
		if (!HasPrecisionShotTravelBuff())
		{
			return 200;
		}
		return 400;
	}

	internal static void HealAllUltimateIceOnGlobalFreeze()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)Board.Instance == null || Lawnf.GetAllPlants() == null)
			{
				return;
			}
			foreach (Plant allPlant in Lawnf.GetAllPlants())
			{
				if (!((UnityEngine.Object)(object)allPlant == null) && (int)allPlant.thePlantType == 5150 && allPlant.thePlantHealth < allPlant.thePlantMaxHealth)
				{
					int num = Mathf.Max(1, allPlant.thePlantMaxHealth * 15 / 100);
					allPlant.Recover((float)num, (DamageType)0, true, false);
				}
			}
		}
		catch (System.Exception ex)
		{
			ManualLogSource pluginLogger = PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(27, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[UltimateIceTallNut] 寒冰菇回血：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	static Core()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
	}
}
