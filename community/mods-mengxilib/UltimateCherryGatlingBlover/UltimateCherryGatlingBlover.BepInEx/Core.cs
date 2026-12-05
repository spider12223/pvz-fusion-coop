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

namespace UltimateCherryGatlingBlover.BepInEx;

[BepInPlugin("inf75.ultimatecherrygatlingblover", "UltimateCherryGatlingBlover", "1.0")]
public class Core : BasePlugin
{
	public const int PlantID = 1722;

	public const int UltimateGatlingBloverPlantID = 939;

	public override void Load()
	{
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Expected I4, but got Unknown
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<UltimateCherryGatlingBloverComponent>();
		ClassInjector.RegisterTypeInIl2Cpp<Bullet_UltimateCherryGatlingBlover>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "ultimatecherrygatlingblover" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		CustomCore.RegisterCustomPlant<UltimateGatlingBlover, UltimateCherryGatlingBloverComponent>(1722, assetBundle.GetAsset<GameObject>("UltimateCherryGatlingBloverPrefab"), assetBundle.GetAsset<GameObject>("UltimateCherryGatlingBloverPreview"), new List<(int, int)>(), 0.1f, 0f, 450, 300, 0f, 1100);
		string text = "Rapid-Fire Floating Special Cherry Gatling\n\n";
		text += "<color=#3D1400>Author: </color><color=red>梧萱梦汐X、墨乌鸽</color>\n";
		text += "<color=#3D1400>Damage: </color><color=red>450 / 0.1 s</color>\n";
		text += "<color=#3D1400>Requirement: </color><color=red>2% chance to mutate when planting Ultimate Floating Cherry Shooter</color>\n\n";
		text += "<color=#3D1400>Traits:</color>\n";
		text += "<color=red>① Airborne plant</color>\n";
		text += "<color=red>② Needs a 1.5 s warm-up before it can attack</color>\n";
		text += "<color=red>③ Shares the plant count limit with Ultimate Floating Cherry Shooter</color>\n";
		text += "<color=red>④ Benefits from True Cherry Bomb and Brute Force bonuses</color>\n\n";
		text += "<color=#3D1400>Motto: </color><color=red>Other plants envy his great strength, but he always quietly says: \"Honestly, I\'m just copying everyone else.\"</color>";
		CustomCore.AddPlantAlmanacStrings(1722, $"Rapid-Fire Floating Special Cherry Gatling({1722})", text);
		if (!CustomCore.TypeMgrExtra.FlyingPlants.Contains((PlantType)1722))
		{
			CustomCore.TypeMgrExtra.FlyingPlants.Add((PlantType)1722);
		}
		try
		{
			GameObject asset = assetBundle.GetAsset<GameObject>("Bullet_ultimatecherrygatlingblover");
			if (asset != null)
			{
				CustomCore.RegisterCustomBullet<Bullet_superCherry, Bullet_UltimateCherryGatlingBlover>(Bullet_UltimateCherryGatlingBlover.BulletID, asset);
				ManualLogSource log = Log;
				bool isEnabled = true;
				BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(41, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[UltimateCherryGatlingBlover] 已注册自定义子弹类型 ");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted((int)Bullet_UltimateCherryGatlingBlover.BulletID);
				}
				log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			}
			else
			{
				Log.LogWarning("[UltimateCherryGatlingBlover] AssetBundle中未找到子弹预制体 Bullet_ultimatecherrygatlingblover");
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(41, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[UltimateCherryGatlingBlover] 注册自定义子弹失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
		try
		{
			GameObject asset2 = assetBundle.GetAsset<GameObject>("ExplodeBombParticle");
			if (asset2 != null)
			{
				Bullet_UltimateCherryGatlingBlover_Hit_Patch.ExplodeBombParticlePrefab = asset2;
				Log.LogInfo("[UltimateCherryGatlingBlover] 已加载爆炸粒子特效预制体");
			}
			else
			{
				Log.LogWarning("[UltimateCherryGatlingBlover] AssetBundle中未找到粒子特效预制体 ExplodeBombParticle");
			}
		}
		catch (Exception ex2)
		{
			ManualLogSource log3 = Log;
			bool isEnabled3 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler2 = new BepInExErrorLogInterpolatedStringHandler(43, 1, ref isEnabled3);
			if (isEnabled3)
			{
				bepInExErrorLogInterpolatedStringHandler2.AppendLiteral("[UltimateCherryGatlingBlover] 加载粒子特效预制体失败: ");
				bepInExErrorLogInterpolatedStringHandler2.AppendFormatted(ex2.Message);
			}
			log3.LogError(bepInExErrorLogInterpolatedStringHandler2);
		}
	}
}
