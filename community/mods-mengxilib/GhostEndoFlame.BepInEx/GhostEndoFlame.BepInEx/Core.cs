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

namespace GhostEndoFlame.BepInEx;

[BepInPlugin("ghostendoflame.bepinex", "GhostEndoFlame", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantID = 5117;

	public const int FusionA = 254;

	public const int FusionB = 1317;

	public const int BaseMaxHealth = 1000;

	public static AssetBundle AssetBundle;

	public static GameObject PlantPrefab;

	public static GameObject PlantPreview;

	public override void Load()
	{
		try
		{
			HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		}
		catch (Exception t)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(32, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[GhostEndoFlame] Harmony 初始化失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(t);
			}
			log.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
		try
		{
			ClassInjector.RegisterTypeInIl2Cpp<GhostEndoFlameComponent>();
		}
		catch (Exception t2)
		{
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler2 = new BepInExErrorLogInterpolatedStringHandler(33, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler2.AppendLiteral("[GhostEndoFlame] 注册 Il2Cpp 类型失败: ");
				bepInExErrorLogInterpolatedStringHandler2.AppendFormatted(t2);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler2);
		}
		try
		{
			LoadAssetsAndRegister();
		}
		catch (Exception t3)
		{
			ManualLogSource log3 = Log;
			bool isEnabled3 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler3 = new BepInExErrorLogInterpolatedStringHandler(43, 1, ref isEnabled3);
			if (isEnabled3)
			{
				bepInExErrorLogInterpolatedStringHandler3.AppendLiteral("[GhostEndoFlame] LoadAssetsAndRegister 失败: ");
				bepInExErrorLogInterpolatedStringHandler3.AppendFormatted(t3);
			}
			log3.LogError(bepInExErrorLogInterpolatedStringHandler3);
		}
	}

	private void LoadAssetsAndRegister()
	{
		AssetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "ghostendoflame" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (AssetBundle == null)
		{
			Log.LogError("[GhostEndoFlame] AssetBundle 为 null，终止加载");
			return;
		}
		PlantPrefab = AssetBundle.GetAsset<GameObject>("GhostEndoFlamePrefab");
		PlantPreview = AssetBundle.GetAsset<GameObject>("GhostEndoFlamePreview");
		if (PlantPrefab == null || PlantPreview == null)
		{
			Log.LogError("[GhostEndoFlame] 读取 AssetBundle prefab 失败，请检查资源名：GhostEndoFlamePrefab/GhostEndoFlamePreview");
			return;
		}
		List<(int, int)> fusions = new List<(int, int)>
		{
			(254, 1317),
			(1317, 254)
		};
		CustomCore.RegisterCustomPlant<EndoFlame, GhostEndoFlameComponent>(5117, PlantPrefab, PlantPreview, fusions, 0f, 0f, 0, 1000, 0f, 0);
		AddAlmanacStrings();
		Log.LogInfo("[GhostEndoFlame] 插件加载完成");
	}

	private void AddAlmanacStrings()
	{
		try
		{
			CustomCore.AddPlantAlmanacStrings(5117, "幽冥火红莲", "凝聚万鬼之幽魂，塑千幽\n<color=#3D1400>作者：</color><color=red>梧萱梦汐X、墨乌鸽</color>\n<color=#3D1400>融合配方：</color><color=red>火红莲+毁灭辣椒</color>\n<color=#3D1400>血量：</color><color=red>1000</color>\n\n<color=#3D1400>特点：</color>\n<color=purple>①幽炎反噬：（子弹储伤）</color>\n每吸收<color=red>6</color>发植物/僵尸的子弹，产生一次伤害为<color=red>（3×吸收子弹的总伤害）</color>的全屏毁灭菇爆炸；\n\n<color=purple>②幽魂摄魄：（吸血）</color>\n每五秒挥动镰刀，鬼爪显现，汲取自身<color=red>5×5</color>范围内的僵尸<color=red>500+0.2%血量</color>，并为幽冥火红莲回复对应血量；\n\n<color=purple>③万魂归宗：（韧性汲取）</color>\n自身<color=red>5×5</color>范围内有僵尸或植物死亡，吸收其<color=red>80%</color>的最大血量，以此来提升其自身韧性上限（上限<color=red>100000</color>）；当韧性上限达到<color=red>80000</color>时获得防碾压能力；\n\n<color=purple>④冥火爆裂：（韧性伤害）</color>\n自身释放的毁灭菇爆炸对<color=red>全场僵尸</color>额外附带自身目前韧性上限<color=red>10%</color>的伤害；\n\n<color=purple>⑤血池同源：（消耗生命值）</color>\n限伤8000，当自身血量大于<color=red>10000</color>时，当自身周围<color=red>3×3</color>范围内若有植物未满血且未碾压，则消耗自身生命值为其恢复血量。\n\n宝开语：在这片草坪大地上，有着许多僵尸和植物，他们认为：我们死后会变成星星去外太空玩呢！可惜的是没有人告诉他们，其实他们的灵魂都被鬼火飘飘给抢走了。");
		}
		catch (Exception t)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(28, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[GhostEndoFlame] 添加图鉴字符串失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(t);
			}
			log.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}
}
