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

namespace SuperIceNut.BepInEx;

[BepInPlugin("SuperIceNut.BepInEx", "SuperIceNut", "1.0.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		Log.LogInfo("SuperIceNut: 开始加载插件...");
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		Log.LogInfo("SuperIceNut: Harmony补丁已注册");
		ClassInjector.RegisterTypeInIl2Cpp<SuperIceNut>();
		Log.LogInfo("SuperIceNut: 类型已注册到Il2Cpp");
		AssetBundle assetBundle = null;
		string[] array = new string[4] { "SuperIceNut_BepInEx.supericenut", "SuperIceNut_BepInEx", "SuperIceNut", "supericenut" };
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler;
		foreach (string text in array)
		{
			try
			{
				ManualLogSource log = Log;
				bool isEnabled = true;
				bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(31, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral("SuperIceNut: 尝试加载 AssetBundle: ");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(text);
				}
				log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
				assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), AndroidAbName.Resolve(text));
				if (assetBundle != null)
				{
					ManualLogSource log2 = Log;
					bool isEnabled2 = true;
					bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(31, 1, ref isEnabled2);
					if (isEnabled2)
					{
						bepInExInfoLogInterpolatedStringHandler.AppendLiteral("SuperIceNut: 成功加载 AssetBundle: ");
						bepInExInfoLogInterpolatedStringHandler.AppendFormatted(text);
					}
					log2.LogInfo(bepInExInfoLogInterpolatedStringHandler);
					break;
				}
				ManualLogSource log3 = Log;
				bool isEnabled3 = true;
				bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(33, 1, ref isEnabled3);
				if (isEnabled3)
				{
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral("SuperIceNut: AssetBundle ");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(text);
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral(" 返回 null");
				}
				log3.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			}
			catch (Exception ex)
			{
				ManualLogSource log4 = Log;
				bool isEnabled4 = true;
				bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(32, 2, ref isEnabled4);
				if (isEnabled4)
				{
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral("SuperIceNut: 无法加载 AssetBundle ");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(text);
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral(": ");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log4.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			}
		}
		if (assetBundle == null)
		{
			Log.LogError("SuperIceNut: 无法加载任何 AssetBundle");
			return;
		}
		Log.LogInfo("SuperIceNut: 检查 AssetBundle 中的资源...");
		string[] array2 = assetBundle.GetAllAssetNames();
		ManualLogSource log5 = Log;
		bool isEnabled5 = true;
		bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(21, 1, ref isEnabled5);
		if (isEnabled5)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("SuperIceNut: 找到 ");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(array2.Length);
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral(" 个资源:");
		}
		log5.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		array = array2;
		foreach (string t in array)
		{
			ManualLogSource log6 = Log;
			bool isEnabled6 = true;
			bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(4, 1, ref isEnabled6);
			if (isEnabled6)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("  - ");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(t);
			}
			log6.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		}
		GameObject gameObject = null;
		GameObject gameObject2 = null;
		Log.LogInfo("SuperIceNut: 开始尝试加载 Prefab 和 Preview...");
		string[] array3 = new string[4] { "SuperIceNutPrefab", "prefab", "Prefab", "SuperIceNut" };
		string[] array4 = new string[4] { "SuperIceNutPreview", "preview", "Preview", "SuperIceNutPreview" };
		array = array3;
		foreach (string text2 in array)
		{
			try
			{
				ManualLogSource log7 = Log;
				bool isEnabled7 = true;
				bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(26, 1, ref isEnabled7);
				if (isEnabled7)
				{
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral("SuperIceNut: 尝试加载 Prefab: ");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(text2);
				}
				log7.LogInfo(bepInExInfoLogInterpolatedStringHandler);
				gameObject = assetBundle.GetAsset<GameObject>(text2);
				if (gameObject != null)
				{
					ManualLogSource log8 = Log;
					bool isEnabled8 = true;
					bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(26, 1, ref isEnabled8);
					if (isEnabled8)
					{
						bepInExInfoLogInterpolatedStringHandler.AppendLiteral("SuperIceNut: 成功加载 Prefab: ");
						bepInExInfoLogInterpolatedStringHandler.AppendFormatted(text2);
					}
					log8.LogInfo(bepInExInfoLogInterpolatedStringHandler);
					break;
				}
			}
			catch (Exception ex2)
			{
				ManualLogSource log9 = Log;
				bool isEnabled9 = true;
				bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(27, 2, ref isEnabled9);
				if (isEnabled9)
				{
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral("SuperIceNut: 无法加载 Prefab ");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(text2);
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral(": ");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(ex2.Message);
				}
				log9.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			}
		}
		array = array4;
		foreach (string text3 in array)
		{
			try
			{
				ManualLogSource log10 = Log;
				bool isEnabled10 = true;
				bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(27, 1, ref isEnabled10);
				if (isEnabled10)
				{
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral("SuperIceNut: 尝试加载 Preview: ");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(text3);
				}
				log10.LogInfo(bepInExInfoLogInterpolatedStringHandler);
				gameObject2 = assetBundle.GetAsset<GameObject>(text3);
				if (gameObject2 != null)
				{
					ManualLogSource log11 = Log;
					bool isEnabled11 = true;
					bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(27, 1, ref isEnabled11);
					if (isEnabled11)
					{
						bepInExInfoLogInterpolatedStringHandler.AppendLiteral("SuperIceNut: 成功加载 Preview: ");
						bepInExInfoLogInterpolatedStringHandler.AppendFormatted(text3);
					}
					log11.LogInfo(bepInExInfoLogInterpolatedStringHandler);
					break;
				}
			}
			catch (Exception ex3)
			{
				ManualLogSource log12 = Log;
				bool isEnabled12 = true;
				bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(28, 2, ref isEnabled12);
				if (isEnabled12)
				{
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral("SuperIceNut: 无法加载 Preview ");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(text3);
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral(": ");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(ex3.Message);
				}
				log12.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			}
		}
		ManualLogSource log13 = Log;
		bool isEnabled13 = true;
		bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(42, 2, ref isEnabled13);
		if (isEnabled13)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("SuperIceNut: Prefab 加载结果: ");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted((gameObject != null) ? "成功" : "失败");
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral(", Preview 加载结果: ");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted((gameObject2 != null) ? "成功" : "失败");
		}
		log13.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		if (gameObject == null)
		{
			ManualLogSource log14 = Log;
			bool isEnabled14 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(29, 0, ref isEnabled14);
			if (isEnabled14)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("SuperIceNut: 无法加载任何 Prefab 资源");
			}
			log14.LogError(bepInExErrorLogInterpolatedStringHandler);
			ManualLogSource log15 = Log;
			bool isEnabled15 = true;
			bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(33, 1, ref isEnabled15);
			if (isEnabled15)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("SuperIceNut: AssetBundle 中包含的资源: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(string.Join(", ", array2));
			}
			log15.LogError(bepInExErrorLogInterpolatedStringHandler);
			Log.LogInfo("SuperIceNut: 尝试使用备用方法加载 prefab 文件...");
			try
			{
				string text4 = "assets/temp/supericenut/prefab.prefab";
				string text5 = "assets/temp/supericenut/preview.prefab";
				ManualLogSource log16 = Log;
				bool isEnabled16 = true;
				bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(19, 1, ref isEnabled16);
				if (isEnabled16)
				{
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral("SuperIceNut: 尝试加载: ");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(text4);
				}
				log16.LogInfo(bepInExInfoLogInterpolatedStringHandler);
				gameObject = assetBundle.GetAsset<GameObject>(text4);
				if (gameObject != null)
				{
					ManualLogSource log17 = Log;
					bool isEnabled17 = true;
					bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(30, 1, ref isEnabled17);
					if (isEnabled17)
					{
						bepInExInfoLogInterpolatedStringHandler.AppendLiteral("SuperIceNut: 备用方法成功加载 Prefab: ");
						bepInExInfoLogInterpolatedStringHandler.AppendFormatted(text4);
					}
					log17.LogInfo(bepInExInfoLogInterpolatedStringHandler);
				}
				ManualLogSource log18 = Log;
				bool isEnabled18 = true;
				bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(19, 1, ref isEnabled18);
				if (isEnabled18)
				{
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral("SuperIceNut: 尝试加载: ");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(text5);
				}
				log18.LogInfo(bepInExInfoLogInterpolatedStringHandler);
				gameObject2 = assetBundle.GetAsset<GameObject>(text5);
				if (gameObject2 != null)
				{
					ManualLogSource log19 = Log;
					bool isEnabled19 = true;
					bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(31, 1, ref isEnabled19);
					if (isEnabled19)
					{
						bepInExInfoLogInterpolatedStringHandler.AppendLiteral("SuperIceNut: 备用方法成功加载 Preview: ");
						bepInExInfoLogInterpolatedStringHandler.AppendFormatted(text5);
					}
					log19.LogInfo(bepInExInfoLogInterpolatedStringHandler);
				}
			}
			catch (Exception ex4)
			{
				ManualLogSource log20 = Log;
				bool isEnabled20 = true;
				bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(22, 1, ref isEnabled20);
				if (isEnabled20)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("SuperIceNut: 备用方法也失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex4.Message);
				}
				log20.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
			if (gameObject == null)
			{
				Log.LogInfo("SuperIceNut: 尝试创建默认 GameObject...");
				try
				{
					gameObject = new GameObject("SuperIceNutPrefab");
					gameObject2 = new GameObject("SuperIceNutPreview");
					Log.LogInfo("SuperIceNut: 成功创建默认 GameObject");
				}
				catch (Exception ex5)
				{
					ManualLogSource log21 = Log;
					bool isEnabled21 = true;
					bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(32, 1, ref isEnabled21);
					if (isEnabled21)
					{
						bepInExErrorLogInterpolatedStringHandler.AppendLiteral("SuperIceNut: 无法创建默认 GameObject: ");
						bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex5.Message);
					}
					log21.LogError(bepInExErrorLogInterpolatedStringHandler);
					return;
				}
			}
		}
		if (gameObject2 == null)
		{
			ManualLogSource log22 = Log;
			bool isEnabled22 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler2 = new BepInExErrorLogInterpolatedStringHandler(30, 0, ref isEnabled22);
			if (isEnabled22)
			{
				bepInExErrorLogInterpolatedStringHandler2.AppendLiteral("SuperIceNut: 无法加载任何 Preview 资源");
			}
			log22.LogError(bepInExErrorLogInterpolatedStringHandler2);
			Log.LogInfo("SuperIceNut: 使用 Prefab 作为 Preview");
			gameObject2 = gameObject;
		}
		ManualLogSource log23 = Log;
		bool isEnabled23 = true;
		bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(37, 0, ref isEnabled23);
		if (isEnabled23)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("SuperIceNut: 成功加载 Prefab 和 Preview 资源");
		}
		log23.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		try
		{
			CustomCore.RegisterCustomPlant<WallNut, SuperIceNut>(SuperIceNut.PlantID, gameObject, gameObject2, new List<(int, int)>
			{
				(905, 10),
				(10, 905)
			}, 0f, 1f, 0, 4000, 20f, 50);
			CustomCore.TypeMgrExtra.IsNut.Add((PlantType)SuperIceNut.PlantID);
			ManualLogSource log24 = Log;
			bool isEnabled24 = true;
			bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(28, 1, ref isEnabled24);
			if (isEnabled24)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("SuperIceNut: 植物已注册，PlantID: ");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(SuperIceNut.PlantID);
			}
			log24.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			CustomCore.AddPlantAlmanacStrings(SuperIceNut.PlantID, "超级冰坚果(" + SuperIceNut.PlantID + ")", "具有冰冻能力的坚果。\n\n<color=#3D1400>作者:</color><color=red>慕容孤晴</color>\n<color=#3D1400>韧性:</color><color=red>4000</color>\n<color=#3D1400>特点:</color><color=red>受到伤害时冰冻周围僵尸3秒并添加20点冰冻值。充能满10点后可召唤大坚果。死亡时自动召唤大坚果。</color>\n<color=#3D1400>融合配方:</color><color=red>阳光帝果+寒冰菇</color>\n\n<color=#3D1400>这是究极云杉博士的又一杰作，结合了坚果的防御力和寒冰菇的冰冻能力，成为了战场上的强力防御植物。</color>\n");
		}
		catch (Exception ex6)
		{
			ManualLogSource log25 = Log;
			bool isEnabled25 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler3 = new BepInExErrorLogInterpolatedStringHandler(24, 1, ref isEnabled25);
			if (isEnabled25)
			{
				bepInExErrorLogInterpolatedStringHandler3.AppendLiteral("SuperIceNut: 加载资源时发生错误: ");
				bepInExErrorLogInterpolatedStringHandler3.AppendFormatted(ex6.Message);
			}
			log25.LogError(bepInExErrorLogInterpolatedStringHandler3);
			ManualLogSource log26 = Log;
			bool isEnabled26 = true;
			bepInExErrorLogInterpolatedStringHandler3 = new BepInExErrorLogInterpolatedStringHandler(19, 1, ref isEnabled26);
			if (isEnabled26)
			{
				bepInExErrorLogInterpolatedStringHandler3.AppendLiteral("SuperIceNut: 错误详情: ");
				bepInExErrorLogInterpolatedStringHandler3.AppendFormatted(ex6.StackTrace);
			}
			log26.LogError(bepInExErrorLogInterpolatedStringHandler3);
		}
	}
}
