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
using MengxiLib.MelonLoader;
using UnityEngine;

namespace UltimateDevourChomper.BepInEx;

[BepInPlugin("ultimatedevourchomper.bepinex", "究极幽噬战神", "1.0.0")]
public class Core : BasePlugin
{
	public const string PluginGuid = "ultimatedevourchomper.bepinex";

	public const string PluginName = "究极幽噬战神";

	public const string PluginVersion = "1.0.0";

	public const int PlantID = 5252;

	public const string AssetBundleName = "ultimatedevourchomper";

	public const string PrefabName = "UltimateDevourChomperPrefab";

	public const string PreviewName = "UltimateDevourChomperPreview";

	public const string LaserPrefabName = "DevourLaser";

	public const int Toughness = 16000;

	public const int SunCost = 2500;

	public const float Cooldown = 30f;

	public const int DamageLimit = 1600;

	public const int BiteDamage = 1500;

	public const float AttackInterval = 1.75f;

	public const float BiteRange = 1.5f;

	public const float BiteBackReach = 0.7f;

	internal static readonly EffectType CurseEffect = (EffectType)103;

	public const float NativeSearchOffset = 1f;

	public const long MaxHealthMultiplier = 6L;

	public const float HealthDecayPerSecond = 1600f;

	public const int LaserBaseDamage = 1000;

	public const int LaserDamagePerZombie = 500;

	public const float LaserVisualDuration = 0.5f;

	public const float LaserMaxLength = 12f;

	public const float LaserKnockbackMinor = 0.25f;

	public const float LaserKnockbackMajor = 1.5f;

	public const int MaxDevourStacks = 485;

	public const float DevourCooldown = 40f;

	public const int LeaderDevourDamage = 8000;

	public const float DevourHealMultiplier = 6f;

	public const float RageMultiplier = 10f;

	public const float RageDamageWindow = 1f;

	public const int CraterReviveKills = 60;

	public const float CraterLifetime = 90f;

	public const string CraterResourceName = "Crater";

	public const string AlmanacAuthor = "梧萱梦汐X、挽星EX、尘埃_Enai、肾蕨石Pterolithos";

	internal static readonly bool VerboseLog = false;

	internal new static ManualLogSource Log;

	internal static bool Initialized;

	internal static void Verbose(string message)
	{
		if (VerboseLog)
		{
			Log?.LogInfo(message);
		}
	}

	public override void Load()
	{
		Log = base.Log;
		ManualLogSource log = Log;
		bool isEnabled = true;
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(9, 1, ref isEnabled);
		if (isEnabled)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted("究极幽噬战神");
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("] 开始加载……");
		}
		log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		try
		{
			HarmonyLib.Harmony harmony = HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
			try
			{
				List<string> list = new List<string>();
				foreach (MethodBase patchedMethod in harmony.GetPatchedMethods())
				{
					list.Add(((patchedMethod.DeclaringType != null) ? patchedMethod.DeclaringType.Name : "?") + "." + patchedMethod.Name);
				}
				list.Sort();
				Log.LogInfo($"[{"究极幽噬战神"}] Harmony 补丁已注册，共 {list.Count} 个方法：" + string.Join(", ", list.ToArray()));
			}
			catch (Exception ex)
			{
				ManualLogSource log2 = Log;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(11, 2, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted("究极幽噬战神");
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("] 列补丁清单失败：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log2.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
		catch (Exception t)
		{
			ManualLogSource log3 = Log;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(18, 2, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted("究极幽噬战神");
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("] Harmony 补丁注册失败：");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(t);
			}
			log3.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
		try
		{
			ClassInjector.RegisterTypeInIl2Cpp<DevourChomperComponent>();
			ClassInjector.RegisterTypeInIl2Cpp<DevourLaserView>();
			ClassInjector.RegisterTypeInIl2Cpp<DevourCrater>();
			Verbose("[究极幽噬战神] 3 个注入型组件已注册进 IL2CPP");
		}
		catch (Exception t2)
		{
			ManualLogSource log4 = Log;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(22, 2, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted("究极幽噬战神");
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("] ClassInjector 注册失败：");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(t2);
			}
			log4.LogError(bepInExErrorLogInterpolatedStringHandler);
			return;
		}
		try
		{
			AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "ultimatedevourchomper");
			if (assetBundle == null)
			{
				ManualLogSource log5 = Log;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(21, 2, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted("究极幽噬战神");
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("] AssetBundle 加载失败（");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted("ultimatedevourchomper");
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("）");
				}
				log5.LogError(bepInExErrorLogInterpolatedStringHandler);
				return;
			}
			GameObject asset = assetBundle.GetAsset<GameObject>("UltimateDevourChomperPrefab");
			GameObject asset2 = assetBundle.GetAsset<GameObject>("UltimateDevourChomperPreview");
			if (asset == null)
			{
				ManualLogSource log6 = Log;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(10, 2, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted("究极幽噬战神");
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("] 找不到预制体 ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted("UltimateDevourChomperPrefab");
				}
				log6.LogError(bepInExErrorLogInterpolatedStringHandler);
				return;
			}
			if (asset2 == null)
			{
				ManualLogSource log7 = Log;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(21, 2, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted("究极幽噬战神");
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("] 找不到预览图 ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted("UltimateDevourChomperPreview");
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("（图鉴缩略图可能空白）");
				}
				log7.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
			DevourChomperAssets.EnsureAxis(asset);
			asset.tag = "Plant";
			if (asset2 != null)
			{
				asset2.tag = "Preview";
			}
			DevourChomperAssets.Prefab = asset;
			DevourChomperAssets.Preview = asset2;
			DevourChomperAssets.LaserPrefab = assetBundle.GetAsset<GameObject>("DevourLaser");
			if (DevourChomperAssets.LaserPrefab == null)
			{
				ManualLogSource log8 = Log;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(23, 2, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted("究极幽噬战神");
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("] 找不到音波预制体 ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted("DevourLaser");
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("（音波将退化为无视觉）");
				}
				log8.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
			try
			{
				Shader shader = Shader.Find("Sprites/Default");
				if (shader != null)
				{
					DevourChomperAssets.LaserMaterial = new Material(shader);
				}
			}
			catch
			{
			}
			if (DevourChomperAssets.LaserMaterial == null)
			{
				try
				{
					DevourChomperAssets.LaserMaterial = assetBundle.GetAsset<Material>("Sprites-Default");
				}
				catch
				{
				}
			}
			Log.LogInfo("[究极幽噬战神] 音波光束材质：" + ((DevourChomperAssets.LaserMaterial != null) ? DevourChomperAssets.LaserMaterial.name : "★未取到（光束将不可见）"));
			CustomCore.RegisterCustomPlant<UltimateChomper, DevourChomperComponent>(5252, asset, asset2, new List<(int, int)>(), 1.75f, 0f, 1500, 16000, 30f, 2500);
			DevourChomperAssets.WireShootPoints(asset);
			RegisterTraits();
			RegisterMysteryRedCard();
			CustomCore.AddPlantAlmanacStrings(5252, "究极幽噬战神", BuildAlmanacText());
			Verbose("[究极幽噬战神] 植物注册完成，解锁表登记将在 GameAPP.Awake 之后执行");
			Initialized = true;
			ManualLogSource log9 = Log;
			bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(15, 2, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted("究极幽噬战神");
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("] 注册完成，植物 ID: ");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(5252);
			}
			log9.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		}
		catch (Exception t3)
		{
			ManualLogSource log10 = Log;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(8, 2, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted("究极幽噬战神");
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("] 加载异常：");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(t3);
			}
			log10.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}

	private void RegisterMysteryRedCard()
	{
		try
		{
			if (!TypeMgr.RedPlant.Contains((PlantType)5252))
			{
				TypeMgr.RedPlant.Add((PlantType)5252);
			}
			Verbose($"[{"究极幽噬战神"}] 已登记为神秘模式红卡（RedPlant 含 {5252}）");
		}
		catch (Exception ex)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(17, 2, ref isEnabled);
			if (isEnabled)
			{
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[");
				bepInExWarningLogInterpolatedStringHandler.AppendFormatted("究极幽噬战神");
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("] RedPlant 登记失败：");
				bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
		}
	}

	private void RegisterTraits()
	{
		bool isEnabled = true;
		try
		{
			if (!CustomCore.TypeMgrExtra.IsNut.Contains((PlantType)5252))
			{
				CustomCore.TypeMgrExtra.IsNut.Add((PlantType)5252);
			}
			Verbose($"[{"究极幽噬战神"}] 已登记为坚果类（CustomCore.TypeMgrExtra.IsNut 含 {5252}）");
		}
		catch (Exception ex)
		{
			ManualLogSource log = Log;
			BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(14, 2, ref isEnabled);
			if (isEnabled)
			{
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[");
				bepInExWarningLogInterpolatedStringHandler.AppendFormatted("究极幽噬战神");
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("] IsNut 标记失败：");
				bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
		}
		try
		{
			CustomCore.TypeMgrExtra.IsTallNut.Add((PlantType)5252);
		}
		catch (Exception ex2)
		{
			ManualLogSource log2 = Log;
			BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(18, 2, ref isEnabled);
			if (isEnabled)
			{
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[");
				bepInExWarningLogInterpolatedStringHandler.AppendFormatted("究极幽噬战神");
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("] IsTallNut 标记失败：");
				bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex2.Message);
			}
			log2.LogWarning(bepInExWarningLogInterpolatedStringHandler);
		}
		try
		{
			CustomCore.TypeMgrExtra.UncrashablePlants.Add((PlantType)5252);
		}
		catch (Exception ex3)
		{
			ManualLogSource log3 = Log;
			BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(26, 2, ref isEnabled);
			if (isEnabled)
			{
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[");
				bepInExWarningLogInterpolatedStringHandler.AppendFormatted("究极幽噬战神");
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("] UncrashablePlants 标记失败：");
				bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex3.Message);
			}
			log3.LogWarning(bepInExWarningLogInterpolatedStringHandler);
		}
		try
		{
			CustomCore.RegisterCustomPlantInfo((PlantType)5252, null, null, null, isStrongUltimate: true);
		}
		catch (Exception ex4)
		{
			ManualLogSource log4 = Log;
			BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(10, 2, ref isEnabled);
			if (isEnabled)
			{
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[");
				bepInExWarningLogInterpolatedStringHandler.AppendFormatted("究极幽噬战神");
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("] 强究登记失败：");
				bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex4.Message);
			}
			log4.LogWarning(bepInExWarningLogInterpolatedStringHandler);
		}
	}

	private static string BuildAlmanacText()
	{
		return "从深渊里长出来的大嘴花。它吞下的东西不会消失，只是换了个地方继续存在。\n\n<color=#3D1400>作者：</color><color=red>梧萱梦汐X、挽星EX、尘埃_Enai、肾蕨石Pterolithos</color>\n" + $"<color=#3D1400>阳光：</color><color=red>{2500}</color>\n" + $"<color=#3D1400>韧性：</color><color=red>{16000}</color>\n" + $"<color=#3D1400>限伤：</color><color=red>{1600}</color>\n" + $"<color=#3D1400>伤害：</color><color=red>啃咬 {1500}/{1.75f} 秒</color>\n" + "<color=#3D1400>特性：</color><color=red>高大</color>\n<color=#3D1400>使用条件：</color><color=red>神秘模式（红卡）</color>\n\n<color=#3D1400>特点：</color>\n<color=red>" + $"血量上限为 {6L} 倍韧性；超过韧性的部分以 10% 韧性/秒的速率流失。\n" + "免疫樱桃与小丑的爆炸伤害，不会被施加冰封、冻结与诅咒。\n啃咬前方 2 格内的所有僵尸，附加其韧性 (5+0.5×吞噬层数)% 的伤害，随后回复等量血量，并吐出音波冲击波。\n" + $"\u3000\u3000音波冲击波：基础 {1000} 伤害，每次攻击附加 {500}×本行僵尸数；" + "无限穿透、无视防具与护甲；对受击僵尸造成轻微击退，对首只受击僵尸造成大幅击退。\n" + $"吞食：可吞食巨型僵尸；对领袖僵尸造成 50% 韧性伤害，并回复 {6f} 倍韧性血量、" + $"获得 1 层吞噬层数；吞噬释放的冲击波对本行所有僵尸造成吞噬。触发后冷却 {40f} 秒。\n" + "不死：受到致死伤害时进入不死状态，并触发「狂暴」——伤害与攻速变为十倍，且每秒最多受到一次伤害。\n" + $"死亡后留下幽匿弹坑；本行弹坑上方累计死亡 {60} 只僵尸后复活，" + $"弹坑在存在 {90f} 秒后消失。\n\n" + "<color=#3D1400>宝开语：</color>据《深渊植物图鉴》记载，究极幽噬战神从不「吃」东西——它只是把食物请到一个更安静的地方长谈。至今没有任何一棵植物活着回来讲述谈话内容，但它们都再也没有饿过。守则第 0 条：喂食时请勿直视那张嘴，尤其是当它开始微笑的时候。</color>";
	}

	static Core()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
	}
}
