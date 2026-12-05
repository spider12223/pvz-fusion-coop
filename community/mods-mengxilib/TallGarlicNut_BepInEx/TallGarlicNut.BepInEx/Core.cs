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

namespace TallGarlicNut.BepInEx;

[BepInPlugin("TallGarlicNut.BepInEx", "TallGarlicNut", "1.0.0")]
public class Core : BasePlugin
{
	private const int TALL_NUT_PLANT_ID = 1027;

	private const int GARLIC_PLANT_ID = 29;

	private const int GARLIC_NUT_PLANT_ID = 1278;

	private const int FERTILIZER_PLANT_ID = 1278;

	private const int PLANT_TOUGHNESS = 8000;

	private const float PLANT_COOLDOWN = 20f;

	private const int PLANT_SUN_COST = 250;

	public override void Load()
	{
		try
		{
			Log.LogInfo("TallGarlicNut: 开始加载插件...");
			RegisterHarmonyPatches();
			RegisterCustomTypes();
			RegisterCustomPlant();
			RegisterPlantAlmanac();
			RegisterFertilizerEvent();
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(28, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("TallGarlicNut: 插件加载完成，植物ID: ");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(TallGarlicNut.PlantID);
			}
			log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		}
		catch (Exception ex)
		{
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(24, 2, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("TallGarlicNut: 插件加载失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("\n");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.StackTrace);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler);
			throw;
		}
	}

	private void RegisterHarmonyPatches()
	{
		try
		{
			new HarmonyLib.Harmony("TallGarlicNut.BepInEx").PatchAll(System.Reflection.Assembly.GetExecutingAssembly());
			Log.LogInfo("TallGarlicNut: Harmony补丁已注册");
		}
		catch (Exception ex)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(30, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("TallGarlicNut: 注册Harmony补丁失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log.LogError(bepInExErrorLogInterpolatedStringHandler);
			throw;
		}
	}

	private void RegisterCustomTypes()
	{
		try
		{
			ClassInjector.RegisterTypeInIl2Cpp<TallGarlicNut>();
			Log.LogInfo("TallGarlicNut: 类型已注册到Il2Cpp");
		}
		catch (Exception ex)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(26, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("TallGarlicNut: 注册自定义类型失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log.LogError(bepInExErrorLogInterpolatedStringHandler);
			throw;
		}
	}

	private void RegisterCustomPlant()
	{
		try
		{
			AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "tallgarlicnut" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
			List<(int, int)> fusions = new List<(int, int)>
			{
				(1027, 29),
				(29, 1027)
			};
			CustomCore.RegisterCustomPlant<Garlic, TallGarlicNut>(TallGarlicNut.PlantID, assetBundle.GetAsset<GameObject>("TallGarlicNutPrefab"), assetBundle.GetAsset<GameObject>("TallGarlicNutPreview"), fusions, 0f, 1f, 0, 8000, 20f, 250);
			CustomCore.TypeMgrExtra.IsTallNut.Add((PlantType)TallGarlicNut.PlantID);
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(30, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("TallGarlicNut: 植物已注册，PlantID: ");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(TallGarlicNut.PlantID);
			}
			log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		}
		catch (Exception ex)
		{
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(26, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("TallGarlicNut: 注册自定义植物失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler);
			throw;
		}
	}

	private void RegisterPlantAlmanac()
	{
		try
		{
			string name = $"内鬼-蒜毒高坚果({TallGarlicNut.PlantID})";
			string description = BuildPlantDescription();
			CustomCore.AddPlantAlmanacStrings(TallGarlicNut.PlantID, name, description);
			Log.LogInfo("TallGarlicNut: 植物图鉴信息已注册");
		}
		catch (Exception ex)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(25, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("TallGarlicNut: 注册植物图鉴失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log.LogError(bepInExErrorLogInterpolatedStringHandler);
			throw;
		}
	}

	private string BuildPlantDescription()
	{
		return "护植神器？内鬼？谁说的清楚呢。\n\n<color=#3D1400>作者：</color><color=red>梧萱梦汐X、慕容孤晴</color>\n<color=#3D1400>韧性:</color><color=red>8000</color>\n<color=#3D1400>特点:</color><color=red>无法被搭梯子，免疫碾压与砸击(不防爆)，被啃咬时使啃咬者中毒10秒并赋予2点蒜值，随后换行。</color>\n<color=#3D1400>融合配方:</color><color=red>高坚果+大蒜/大蒜坚果+肥料</color>\n<color=#3D1400>专属技能:</color><color=red>①伪·父爱如山 ②真·父爱如山 ③感同身受 ④通敌叛国 ⑤片甲不留</color>\n\n<color=blue>伪·父爱如山:</color><color=red>概率使大蒜坚果失去换行效果，同时技能感同身受与真·父爱如山失效。(仅对大蒜坚果第一口啃咬生效，第二口啃咬时本技能失效)</color>\n\n<color=blue>真·父爱如山:</color><color=red>场上所有植物被啃咬时使啃咬者中毒10秒并赋予2点蒜值。</color>\n\n<color=blue>感同身受:</color><color=red>场上植物被啃咬时，内鬼-蒜毒高坚果将会受到15点伤害。</color>\n\n<color=blue>通敌叛国:</color><color=red>当自身血量处于不同阈值时触发不同效果。</color>\n<color=purple>7000-8000:</color><color=red>不定时随机召唤编号0~43的僵尸，无上限。</color>\n<color=purple>6000-7000:</color><color=red>不定时随机召唤编号47~72的僵尸，无上限。</color>\n<color=purple>5000-6000:</color><color=red>不定时随机召唤编号100~125的僵尸，无上限。</color>\n<color=purple>4000-5000:</color><color=red>不定时随机召唤编号200~217的僵尸，无上限。</color>\n<color=purple>3000-4000:</color><color=red>不定时随机召唤领袖僵尸，无上限。</color>\n<color=purple>2000-3000:</color><color=red>不定时随机召唤1~3级僵尸，无上限。</color>\n<color=purple>1000-2000:</color><color=red>不定时随机所有僵尸(含僵王及二创僵尸)，无上限。</color>\n<color=purple>1000血量以下:</color><color=red>概率献祭自身触发技能片甲不留。</color>\n\n<color=blue>片甲不留:</color><color=red>当自身血量归0(死亡/偷走/铲除)时触发，召唤一列究极黑橄榄大帅。</color>\n\n<color=#3D1400>这是究极云杉博士做出的第一个成品，它既能让植物提升生存空间，又能使防御系统一团乱麻。</color>";
	}

	private void RegisterFertilizerEvent()
	{
		try
		{
			CustomCore.RegisterCustomUseFertilizeOnPlantEvent((PlantType)1278, (PlantType)TallGarlicNut.PlantID);
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(53, 2, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("TallGarlicNut: 肥料使用事件已注册 - 大蒜坚果(ID:");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(1278);
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral(")+肥料→内鬼-蒜毒高坚果(ID:");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(TallGarlicNut.PlantID);
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral(")");
			}
			log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		}
		catch (Exception ex)
		{
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(25, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("TallGarlicNut: 注册肥料事件失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler);
			throw;
		}
	}
}
