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

namespace WinterCabbageMelon.BepInEx;

[BepInPlugin("inf75.wintercabbagemelon", "WinterCabbageMelon", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantID = 5103;

	public const int IceCabbagePlantID = 1375;

	private const int CabbageMelonPlantID = 1124;

	private const int IceShroomPlantID = 10;

	private const int MelonPlantID = 32;

	private const int WinterMelonPlantID = 1116;

	private const int CabbagePlantID = 26;

	public const BulletType BulletID = (BulletType)2900;

	public static ManualLogSource Logger { get; private set; }

	public override void Load()
	{
		Logger = Log;
		try
		{
			new HarmonyLib.Harmony("inf75.wintercabbagemelon").PatchAll(System.Reflection.Assembly.GetExecutingAssembly());
			Log.LogInfo("[WinterCabbageMelon] Harmony补丁已注册");
		}
		catch (Exception t)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(35, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[WinterCabbageMelon] Harmony补丁注册失败：");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(t);
			}
			log.LogError(bepInExErrorLogInterpolatedStringHandler);
			return;
		}
		try
		{
			ClassInjector.RegisterTypeInIl2Cpp<WinterCabbageMelonComponent>();
			ClassInjector.RegisterTypeInIl2Cpp<WinterCabbageMelonBullet>();
		}
		catch (Exception t2)
		{
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler2 = new BepInExErrorLogInterpolatedStringHandler(34, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler2.AppendLiteral("[WinterCabbageMelon] IL2CPP类型注册失败：");
				bepInExErrorLogInterpolatedStringHandler2.AppendFormatted(t2);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler2);
			return;
		}
		try
		{
			RegisterPlantAndBullet();
			Log.LogInfo("[WinterCabbageMelon] 插件加载完成");
		}
		catch (Exception t3)
		{
			ManualLogSource log3 = Log;
			bool isEnabled3 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler3 = new BepInExErrorLogInterpolatedStringHandler(28, 1, ref isEnabled3);
			if (isEnabled3)
			{
				bepInExErrorLogInterpolatedStringHandler3.AppendLiteral("[WinterCabbageMelon] 插件加载失败：");
				bepInExErrorLogInterpolatedStringHandler3.AppendFormatted(t3);
			}
			log3.LogError(bepInExErrorLogInterpolatedStringHandler3);
		}
	}

	private void RegisterPlantAndBullet()
	{
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "wintercabbagemelon" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			throw new Exception("无法加载 AssetBundle：wintercabbagemelon（请确认资源文件已嵌入工程）");
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("WinterCabbageMelonPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("WinterCabbageMelonPreview");
		GameObject asset3 = assetBundle.GetAsset<GameObject>("Bullet_wintercabbagemelon");
		if (asset == null || asset2 == null)
		{
			throw new Exception("AssetBundle 中缺少 WinterCabbageMelonPrefab / WinterCabbageMelonPreview");
		}
		if (asset3 == null)
		{
			throw new Exception("AssetBundle 中缺少 Bullet_wintercabbagemelon");
		}
		CustomCore.RegisterCustomBullet<Bullet_cabbageMelon, WinterCabbageMelonBullet>((BulletType)2900, asset3);
		List<(int, int)> fusions = new List<(int, int)>
		{
			(1124, 10),
			(10, 1124),
			(1375, 32),
			(32, 1375),
			(1116, 26),
			(26, 1116)
		};
		CustomCore.RegisterCustomPlant<IceCabbage, WinterCabbageMelonComponent>(5103, asset, asset2, fusions, 3f, 0f, 100, 300, 20f, 350);
		CustomCore.TypeMgrExtra.IsIcePlant.Add((PlantType)5103);
		CustomCore.AddPlantAlmanacStrings(5103, "冰卷心瓜投手", "<color=#3D1400>冰卷心瓜投手</color>\n<color=#3D1400>作者：</color><color=red>梧萱梦汐X、碧蓝天空</color>\n<color=#3D1400>融合配方：</color><color=red>卷心瓜投手+寒冰菇、寒冰卷心菜投手+西瓜投手、冰瓜+卷心菜投手</color>\n<color=#3D1400>伤害：</color><color=red>100/3秒</color>\n<color=#3D1400>特点：</color>\n<color=red>①子弹圆形衰减溅射（半径1.11格）</color>\n<color=red>②命中附带减速/寒冷效果，并可触发一次弹射</color>\n<color=red>③命中已冻结目标时伤害×4，弹射一次，并触发3秒快速射击（冷却1.5秒）</color>");
		try
		{
			CustomCore.RegisterCustomCardToColorfulCards((PlantType)5103);
		}
		catch
		{
		}
		ManualLogSource log = Log;
		bool isEnabled = true;
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(45, 2, ref isEnabled);
		if (isEnabled)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[WinterCabbageMelon] 注册完成 PlantID=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(5103);
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral(", BulletID=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(2900);
		}
		log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
	}
}
