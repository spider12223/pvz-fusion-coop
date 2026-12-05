using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace UltimateStarGatling.BepInEx;

internal static class HolyStarGatling
{
	internal const int PlantId = 8003;

	internal const int MaterialHolyStar = 311;

	internal const int MaterialSuperGatling = 1168;

	internal const int MaterialMeteorGatling = 5166;

	internal const int MaterialStarFruitEmperor = 909;

	internal const int BaseDamage = 300;

	internal const float AttackInterval = 1.5f;

	internal const int MaxHealth = 300;

	internal const float CardCooldown = 30f;

	internal const int SunCost = 300;

	internal const int BulletId = 249;

	internal const float MeteorProcChance = 0.03f;

	internal const float SatelliteInterval = 5f;

	internal const float SatelliteLifetime = 4f;

	internal const float SupernovaChargeCost = 1000f;

	internal const float SupernovaShield = 4000f;

	internal const float SupernovaDuration = 5f;

	internal const int SupernovaHits = 6;

	internal const float SupernovaAbsorbSeconds = 3f;

	internal const int SupernovaWaveCount = 100;

	internal const int SupernovaDamage = 1000000;

	internal const float SupernovaWaveInterval = 0.02f;

	internal const int SupernovaSuctionMax = 24;

	internal const float SupernovaSuctionSeconds = 0.35f;

	internal const float SuperChargeThreshold = 10000f;

	internal const float SuperChargeOverload = 100000f;

	internal const float SuperChargeTick = 0.02f;

	internal const float SuperChargeRadius = 2.5f;

	internal const float SuperChargeGainDivisor = 2000f;

	internal const float SuperChargeFxInterval = 0.25f;

	internal const float SuperChargeMaxBrightness = 4f;

	internal const float MeteorShowerAutoInterval = 10f;

	internal const int DefaultDamageCap = 1800;

	internal const int StarPowerCapLv1 = 3000;

	internal const int LightDamagePerLevel = 20;

	internal const float MagnetDamagePerLink = 0.05f;

	internal const float SatelliteFallbackScale = 0.32f;

	internal const float SatelliteOrbitRadius = 4.05f;

	internal const float SatelliteOrbitSpeed = 180f;

	internal const float SatelliteOrbitVerticalFactor = 1f;

	internal const float SatelliteCenterSpinSpeed = 60f;

	internal const float SatelliteRingSpinSpeed = -200f;

	internal const float AttackWarmupSeconds = 4f;

	internal const float SatelliteFadeInSeconds = 0.4f;

	internal const float ChargeTextDropFromArtTop = 0.45f;

	internal const float ChargeTextDropBelowNumber = 0.35f;

	internal const float ChargeTextFallbackArtTop = 2f;

	internal static readonly Vector2 ChargeTextBoxSize = new Vector2(200f, 50f);

	internal const float DefaultChargeTextWorldFontSize = 2.5f;

	internal const int MaxRevives = 1;

	internal static MelonPreferences_Entry<float> ChargeTextWorldFontSizeConfig;

	internal static MelonPreferences_Entry<float> ChargeTextWorldLiftConfig;

	internal static MelonPreferences_Entry<float> ChargeTextWorldShiftXConfig;

	internal static MelonPreferences_Entry<bool> ShowChargeTextConfig;

	internal const float CellWidth = 1.35f;

	internal const float SatelliteExplodeOffsetCells = 3f;

	internal static readonly bool VerboseSatellite = false;

	internal const float SatelliteContactRadius = 1f;

	internal const float SatelliteContactInterval = 0.02f;

	internal const float SatelliteContactRatio = 0.3f;

	internal const float SatelliteExplodeRadius = 2f;

	internal const int SatelliteSplitBullets = 5;

	internal const UltiBuff BuffMeteorShower = (UltiBuff)8;

	internal const UltiBuff BuffStarPower = (UltiBuff)9;

	internal const string LogTag = "[终焉·撰星极帝机枪射手]";

	internal static readonly bool VerboseRuntimeLog = false;

	internal static float ChargeTextWorldFontSize
	{
		get
		{
			try
			{
				float num = ((ChargeTextWorldFontSizeConfig == null) ? 2.5f : ChargeTextWorldFontSizeConfig.Value);
				return (num > 0.05f) ? num : 2.5f;
			}
			catch
			{
				return 2.5f;
			}
		}
	}

	internal static float ChargeTextWorldLift
	{
		get
		{
			try
			{
				return (ChargeTextWorldLiftConfig == null) ? 0f : ChargeTextWorldLiftConfig.Value;
			}
			catch
			{
				return 0f;
			}
		}
	}

	internal static float ChargeTextWorldShiftX
	{
		get
		{
			try
			{
				return (ChargeTextWorldShiftXConfig == null) ? 0f : ChargeTextWorldShiftXConfig.Value;
			}
			catch
			{
				return 0f;
			}
		}
	}

	internal static bool ShowChargeTextEnabled
	{
		get
		{
			try
			{
				return ShowChargeTextConfig == null || ShowChargeTextConfig.Value;
			}
			catch
			{
				return true;
			}
		}
	}

	internal static void LogInfo(string msg)
	{
		try
		{
			Core.PluginLogger?.LogInfo(msg);
		}
		catch
		{
		}
	}

	internal static void LogWarn(string msg)
	{
		try
		{
			Core.PluginLogger?.LogWarning(msg);
		}
		catch
		{
		}
	}

	internal static void LogVerbose(string msg)
	{
		if (VerboseRuntimeLog)
		{
			LogInfo(msg);
		}
	}

	internal static void Install(AssetBundle ab)
	{
		if (ab == null)
		{
			LogWarn("[终焉·撰星极帝机枪射手] 无法加载 AssetBundle：ultimateholystargatling");
			return;
		}
		GameObject asset = ab.GetAsset<GameObject>("UltimateHolyStarGatlingPrefab");
		GameObject asset2 = ab.GetAsset<GameObject>("UltimateHolyStarGatlingPreview");
		if (asset == null || asset2 == null)
		{
			LogWarn("[终焉·撰星极帝机枪射手] AssetBundle 需包含 UltimateHolyStarGatlingPrefab / UltimateHolyStarGatlingPreview");
			return;
		}
		EnsureAxis(asset);
		List<(int, int)> fusions = new List<(int, int)>
		{
			(311, 1168),
			(1168, 311),
			(5166, 909),
			(909, 5166)
		};
		try
		{
			CustomCore.RegisterCustomPlant<SuperSnowGatling, HolyStarGatlingBehaviour>(8003, asset, asset2, fusions, 1.5f, 0f, 300, 300, 30f, 300);
		}
		catch (System.Exception ex)
		{
			LogWarn("[终焉·撰星极帝机枪射手] 注册植物失败：" + ex.Message);
			return;
		}
		RegisterMagnet();
		RegisterAlmanac();
		BindTravelBuffs();
		LogInfo("[终焉·撰星极帝机枪射手] 已加载 PlantID=" + 8003 + "，子弹=" + 249 + "（Bullet_star_holy）");
	}

	private static void RegisterMagnet()
	{
		try
		{
			if (!CustomCore.TypeMgrExtra.IsMagnetPlants.Contains((PlantType)8003))
			{
				CustomCore.TypeMgrExtra.IsMagnetPlants.Add((PlantType)8003);
			}
		}
		catch (System.Exception ex)
		{
			LogWarn("[终焉·撰星极帝机枪射手] 注册磁力植物失败：" + ex.Message);
		}
	}

	private static void BindTravelBuffs()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			CustomCore.AddUltimatePlant((PlantType)8003);
			object buff = (object)(UltiBuff)8;
			object buff2 = (object)(UltiBuff)9;
			PlantType key = (PlantType)5166;
			if (TravelDictionary.PlantInfo.TryGetValue(key, out var value) && value.Item2 != null && value.Item3 != null)
			{
				buff = value.Item2;
				buff2 = value.Item3;
			}
			EnsurePlantInfo((PlantType)8003, (PlantType)8003, buff, buff2);
			AddCustomPlantInfoBuff((PlantType)8003, (BuffType)2, 8);
			AddCustomPlantInfoBuff((PlantType)8003, (BuffType)2, 9);
		}
		catch (System.Exception ex)
		{
			LogWarn("[终焉·撰星极帝机枪射手] 绑定旅行究极词条失败：" + ex.Message);
		}
	}

	private static void EnsurePlantInfo(PlantType plantType, PlantType subType, object buff1, object buff2)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		if (!TravelDictionary.PlantInfo.ContainsKey(plantType))
		{
			Il2CppSystem.ValueTuple<Il2CppSystem.Nullable<PlantType>, Il2CppSystem.Object, Il2CppSystem.Object, bool> valueTuple = new Il2CppSystem.ValueTuple<Il2CppSystem.Nullable<PlantType>, Il2CppSystem.Object, Il2CppSystem.Object, bool>();
			valueTuple.Item1 = new Il2CppSystem.Nullable<PlantType>(subType);
			TravelDictionary.PlantInfo.Add(plantType, valueTuple);
		}
		Il2CppSystem.ValueTuple<Il2CppSystem.Nullable<PlantType>, Il2CppSystem.Object, Il2CppSystem.Object, bool> valueTuple2 = TravelDictionary.PlantInfo[plantType];
		if (buff1 != null)
		{
			valueTuple2.Item2 = CoerceUltiBuff(buff1);
		}
		if (buff2 != null)
		{
			valueTuple2.Item3 = CoerceUltiBuff(buff2);
		}
		valueTuple2.Item4 = true;
		TravelDictionary.PlantInfo[plantType] = valueTuple2;
		if (!TravelDictionary.allStrongUltimtePlant.Contains(plantType))
		{
			TravelDictionary.allStrongUltimtePlant.Add(plantType);
		}
	}

	private static Il2CppSystem.Object CoerceUltiBuff(object buff)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (buff is Il2CppSystem.Object result)
		{
			return result;
		}
		int num = ((!(buff is UltiBuff val)) ? System.Convert.ToInt32(buff) : ((int)val));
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

	private static void EnsureAxis(GameObject root)
	{
		try
		{
			if (!(root == null) && !(root.transform.Find("axis") != null))
			{
				GameObject gameObject = new GameObject("axis");
				gameObject.transform.SetParent(root.transform, worldPositionStays: false);
				gameObject.transform.localPosition = Vector3.zero;
				LogInfo("[终焉·撰星极帝机枪射手] 预制体缺少 axis 子物体，已补建空节点");
			}
		}
		catch (System.Exception ex)
		{
			LogWarn("[终焉·撰星极帝机枪射手] 补建 axis 失败：" + ex.Message);
		}
	}

	private static void RegisterAlmanac()
	{
		string description = "<color=#3D1400>作者：</color><color=red>梧萱梦汐X、橙源是咸鱼</color>\n<color=#3D1400>融合配方：</color><color=red>究极星辰大帝 + 超级机枪射手 / 终极流星大帝机枪射手 + 究极杨桃大帝</color>\n<color=#3D1400>阳光：</color><color=red>" + 300 + "</color>\n<color=#3D1400>卡槽冷却：</color><color=red>" + 30f + " 秒</color>\n<color=#3D1400>韧性：</color><color=red>" + 300 + "</color>\n<color=#3D1400>伤害：</color><color=red>" + 300 + "×6/" + 1.5f + "秒</color>\n<color=#3D1400>索敌范围：</color><color=red>全场</color>\n\n<color=#3D1400>特点：</color>\n<color=red>①无论场上是否有敌人都会持续攻击（无敌人的情况下不会触发大招）；每 " + 5f + " 秒在自身位置召唤一颗究极星辰大帝同款卫星：卫星绕本体半径 3 格环绕自转，接触敌人造成 30% 攻击力的持续伤害并分裂 5 发星星，4 秒后在前方 3 格爆炸（爆炸伤害 = 期间累积的接触伤害）。</color>\n<color=red>②每次攻击有 2% 概率触发大招：5 秒内每 0.02 秒散射 3 发伤害 " + 300 + " 的极帝星星。</color>\n<color=red>③与究极星辰大帝一样受光照与磁力系统加强（每级光照 +" + 20 + "、每点磁力链接 +" + 5 + "%），无词条时伤害上限 " + 1800 + "；词条「众星之力」1 级：伤害×2 且上限 " + 3000 + "；2 级及以上：伤害×3 并取消上限；词条「流星雨」：每 " + 10f + " 秒自动开启一次大招。</color>\n<color=red>④攻击命中敌人时有 " + 3 + "% 概率召唤究极流星并释放一颗卫星。</color>\n<color=red>⑤在场时，大帝星星与极帝星星穿过火炬会获得加强（每颗子弹仅过火一次）：</color>\n<color=red>毁灭火炬：命中赋予余烬并造成 3×3 范围溅射；寒冰火炬：命中赋予寒冷与冰冻值并附带当前生命 3% 伤害；三线火炬：伤害×3；樱桃火炬：命中触发樱桃爆炸；普通火炬：伤害×2；火爆树桩：伤害×2 并赋予辣椒红温；超级火炬树桩：伤害×4 并赋予辣椒红温；究极火爆树桩：伤害×6 并赋予辣椒红温、子弹转为樱桃窝瓜子弹；魅惑火炬树桩：击杀生成魅惑僵尸；蒜毒树桩：命中赋予 5 层蒜毒并附加蒜毒值×100 伤害。</color>\n<color=red>⑥命中敌人积累 1 点充能（无上限）；点击本体消耗 " + 1000 + " 点充能释放一次超新星爆炸，期间为全场植物提供防碾压与 " + 4000 + " 护盾；充能达到 " + 10000 + " 时进入超充能（本体亮度提升、每 0.02 秒对周围 " + 2.5f + " 格内同/邻行僵尸造成一次伤害，且每 0.02 秒额外获得当前充能的 1/2000），充能达到 " + 100000 + " 时自动释放一次同样的过载湮灭并清空充能。</color>\n<color=red>⑦第 1 次死亡（非铲除）后化作一颗究极流星重返战场，并重置全部状态。</color>";
		try
		{
			CustomCore.AddPlantAlmanacStrings(8003, "终焉·撰星极帝机枪射手", description);
		}
		catch (System.Exception ex)
		{
			LogWarn("[终焉·撰星极帝机枪射手] 写入图鉴失败：" + ex.Message);
		}
	}
}
