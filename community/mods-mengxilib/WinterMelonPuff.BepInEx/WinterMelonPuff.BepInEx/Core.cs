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

namespace WinterMelonPuff.BepInEx;

[BepInPlugin("inf75.wintermelonpuff", "WinterMelonPuff", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantID = 5112;

	public static readonly BulletType BulletID = (BulletType)2912;

	public override void Load()
	{
		try
		{
			ClassInjector.RegisterTypeInIl2Cpp<WinterMelonPuffComponent>();
			ClassInjector.RegisterTypeInIl2Cpp<WinterMelonPuffBullet>();
		}
		catch (Exception t)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(31, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[WinterMelonPuff] IL2CPP类型注册失败：");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(t);
			}
			log.LogError(bepInExErrorLogInterpolatedStringHandler);
			return;
		}
		try
		{
			new HarmonyLib.Harmony("inf75.wintermelonpuff").PatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		}
		catch (Exception t2)
		{
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler2 = new BepInExErrorLogInterpolatedStringHandler(32, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler2.AppendLiteral("[WinterMelonPuff] Harmony补丁注册失败：");
				bepInExErrorLogInterpolatedStringHandler2.AppendFormatted(t2);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler2);
			return;
		}
		try
		{
			RegisterPlantAndBullet();
			Log.LogInfo("[WinterMelonPuff] 插件加载完成");
		}
		catch (Exception t3)
		{
			ManualLogSource log3 = Log;
			bool isEnabled3 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler3 = new BepInExErrorLogInterpolatedStringHandler(23, 1, ref isEnabled3);
			if (isEnabled3)
			{
				bepInExErrorLogInterpolatedStringHandler3.AppendLiteral("[WinterMelonPuff] 注册失败：");
				bepInExErrorLogInterpolatedStringHandler3.AppendFormatted(t3);
			}
			log3.LogError(bepInExErrorLogInterpolatedStringHandler3);
		}
	}

	private void RegisterPlantAndBullet()
	{
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Expected I4, but got Unknown
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "wintermelonpuff" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			throw new Exception("无法加载 AssetBundle：wintermelonpuff（请确认资源文件已嵌入工程）");
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("WinterMelonPuffPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("WinterMelonPuffPreview");
		GameObject asset3 = assetBundle.GetAsset<GameObject>("Bullet_wintermelon_small");
		if (asset == null || asset2 == null)
		{
			throw new Exception("AssetBundle 中缺少 WinterMelonPuffPrefab / WinterMelonPuffPreview");
		}
		if (asset3 == null)
		{
			throw new Exception("AssetBundle 中缺少 Bullet_wintermelon_small");
		}
		CustomCore.RegisterCustomBullet<Bullet_melon_small, WinterMelonPuffBullet>(BulletID, asset3);
		List<(int, int)> fusions = new List<(int, int)>
		{
			(1280, 10),
			(10, 1280),
			(1116, 6),
			(6, 1116),
			(1036, 32),
			(32, 1036)
		};
		CustomCore.RegisterCustomPlant<MelonPuff, WinterMelonPuffComponent>(5112, asset, asset2, fusions, 3f, 0f, 80, 300, 20f, 350);
		try
		{
			CustomCore.TypeMgrExtra.IsPuff.Add((PlantType)5112);
		}
		catch
		{
		}
		try
		{
			CustomCore.TypeMgrExtra.IsIcePlant.Add((PlantType)5112);
		}
		catch
		{
		}
		CustomCore.AddPlantAlmanacStrings(5112, "冰西瓜小投手", "<color=#3D1400>冰西瓜小投手</color>\n<color=#3D1400>作者：</color><color=red>梧萱梦汐X、碧蓝天空</color>\n<color=#3D1400>融合配方：</color><color=red>西瓜小投手+寒冰菇、冰瓜+小喷菇、寒冰小蘑菇+西瓜投手</color>\n<color=#3D1400>特点：</color><color=red>投掷的小冰西瓜为对单伤害，对命中僵尸施加减速和 50 冻结值，攻击被缩小的僵尸时伤害翻倍。</color>");
		ManualLogSource log = Log;
		bool isEnabled = true;
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(42, 2, ref isEnabled);
		if (isEnabled)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[WinterMelonPuff] 注册完成 PlantID=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(5112);
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral(", BulletID=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted((int)BulletID);
		}
		log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
	}

	static Core()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
	}
}
