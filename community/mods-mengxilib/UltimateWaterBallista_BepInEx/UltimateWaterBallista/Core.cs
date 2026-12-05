using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using BepInEx;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace UltimateWaterBallista;

[BepInPlugin("custom.ultimatewaterballista", "UltimateWaterBallista", "1.0.0")]
public class Core : BasePlugin
{
	public static ManualLogSource Logger;

	public const int PlantId = 5201;

	public const int TravelBuffWord1Id = 32;

	public const int TravelBuffWord2Id = 33;

	public override void Load()
	{
		Logger = Log;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<UltimateWaterBallistaComponent>();
		ClassInjector.RegisterTypeInIl2Cpp<Bullet_UltimateWaterBallista>();
		ManualLogSource log = Log;
		bool isEnabled = true;
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(28, 2, ref isEnabled);
		if (isEnabled)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[终极云杉弩炮] 使用游戏原有究极云杉词条：ID=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(32);
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral(" / ");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(33);
		}
		log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		AssetBundle assetBundle = null;
		try
		{
			Assembly executingAssembly = System.Reflection.Assembly.GetExecutingAssembly();
			string[] array = new string[3] { "ultimatewaterballista", "UltimateWaterBallista_BepInEx.ultimatewaterballista", "UltimateWaterBallista.ultimatewaterballista" };
			string[] manifestResourceNames = executingAssembly.GetManifestResourceNames();
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(18, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[终极云杉弩炮] 嵌入的资源列表: ");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(string.Join(", ", manifestResourceNames));
			}
			log2.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			string[] array2 = array;
			foreach (string text in array2)
			{
				string text2 = null;
				string[] array3 = manifestResourceNames;
				foreach (string text3 in array3)
				{
					if (text3.Equals(text, StringComparison.OrdinalIgnoreCase) || text3.EndsWith("." + text, StringComparison.OrdinalIgnoreCase))
					{
						text2 = text3;
						break;
					}
				}
				if (text2 == null)
				{
					continue;
				}
				try
				{
					assetBundle = CustomCore.GetAssetBundle(executingAssembly, AndroidAbName.Resolve(text2));
					if (assetBundle != null)
					{
						ManualLogSource log3 = Log;
						bool isEnabled3 = true;
						bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(19, 1, ref isEnabled3);
						if (isEnabled3)
						{
							bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[终极云杉弩炮] 成功使用资源名称: ");
							bepInExInfoLogInterpolatedStringHandler.AppendFormatted(text2);
						}
						log3.LogInfo(bepInExInfoLogInterpolatedStringHandler);
						break;
					}
				}
				catch (Exception ex)
				{
					ManualLogSource log4 = Log;
					bool isEnabled4 = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(21, 2, ref isEnabled4);
					if (isEnabled4)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[终极云杉弩炮] 尝试资源名称 ");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(text);
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral(" 失败: ");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					log4.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
			if (assetBundle == null)
			{
				array2 = manifestResourceNames;
				foreach (string text4 in array2)
				{
					if (!text4.ToLower().Contains("ultimatewaterballista"))
					{
						continue;
					}
					try
					{
						using Stream stream = executingAssembly.GetManifestResourceStream(text4);
						if (stream == null)
						{
							continue;
						}
						using MemoryStream memoryStream = new MemoryStream();
						stream.CopyTo(memoryStream);
						assetBundle = AssetBundle.LoadFromMemory(memoryStream.ToArray());
						if (assetBundle != null)
						{
							ManualLogSource log5 = Log;
							bool isEnabled5 = true;
							bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(20, 1, ref isEnabled5);
							if (isEnabled5)
							{
								bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[终极云杉弩炮] 成功从清单资源加载: ");
								bepInExInfoLogInterpolatedStringHandler.AppendFormatted(text4);
							}
							log5.LogInfo(bepInExInfoLogInterpolatedStringHandler);
							break;
						}
					}
					catch (Exception ex2)
					{
						ManualLogSource log6 = Log;
						bool isEnabled6 = true;
						BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler2 = new BepInExWarningLogInterpolatedStringHandler(22, 2, ref isEnabled6);
						if (isEnabled6)
						{
							bepInExWarningLogInterpolatedStringHandler2.AppendLiteral("[终极云杉弩炮] 从清单资源 ");
							bepInExWarningLogInterpolatedStringHandler2.AppendFormatted(text4);
							bepInExWarningLogInterpolatedStringHandler2.AppendLiteral(" 加载失败: ");
							bepInExWarningLogInterpolatedStringHandler2.AppendFormatted(ex2.Message);
						}
						log6.LogWarning(bepInExWarningLogInterpolatedStringHandler2);
					}
				}
			}
		}
		catch (Exception ex3)
		{
			ManualLogSource log7 = Log;
			bool isEnabled7 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(28, 1, ref isEnabled7);
			if (isEnabled7)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[终极云杉弩炮] 加载 AssetBundle 失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex3.Message);
			}
			log7.LogError(bepInExErrorLogInterpolatedStringHandler);
			Log.LogError(ex3.StackTrace);
			return;
		}
		if (assetBundle == null)
		{
			Log.LogError("[终极云杉弩炮] AssetBundle 加载失败，请检查嵌入资源名称是否为 ultimatewaterballista");
			return;
		}
		try
		{
			GameObject asset = assetBundle.GetAsset<GameObject>("UltimateWaterBallistaPrefab");
			GameObject asset2 = assetBundle.GetAsset<GameObject>("UltimateWaterBallistaPreview");
			CustomCore.RegisterCustomPlant<UltimateSpruce, UltimateWaterBallistaComponent>(5201, asset, asset2, new List<(int, int)>
			{
				(1247, 947),
				(947, 1247)
			}, 1.5f, 0f, 200, 300, 7.5f, 550);
			Log.LogInfo("[终极云杉弩炮] 自定义植物注册完成");
		}
		catch (Exception ex4)
		{
			ManualLogSource log8 = Log;
			bool isEnabled8 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler2 = new BepInExErrorLogInterpolatedStringHandler(20, 1, ref isEnabled8);
			if (isEnabled8)
			{
				bepInExErrorLogInterpolatedStringHandler2.AppendLiteral("[终极云杉弩炮] 注册自定义植物失败: ");
				bepInExErrorLogInterpolatedStringHandler2.AppendFormatted(ex4.Message);
			}
			log8.LogError(bepInExErrorLogInterpolatedStringHandler2);
			return;
		}
		try
		{
			GameObject asset3 = assetBundle.GetAsset<GameObject>("Bullet_ultimatewaterBallista");
			if (asset3 != null)
			{
				CustomCore.RegisterCustomBullet<Bullet_waterBallista2, Bullet_UltimateWaterBallista>((BulletType)Bullet_UltimateWaterBallista.BulletId, asset3);
				Log.LogInfo("[终极云杉弩炮] 自定义直射弩箭子弹注册成功");
			}
			else
			{
				Log.LogWarning("[终极云杉弩炮] 未找到 Bullet_ultimatewaterBallista 预制体，将退回使用默认云杉子弹");
			}
		}
		catch (Exception ex5)
		{
			ManualLogSource log9 = Log;
			bool isEnabled9 = true;
			BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler3 = new BepInExWarningLogInterpolatedStringHandler(20, 1, ref isEnabled9);
			if (isEnabled9)
			{
				bepInExWarningLogInterpolatedStringHandler3.AppendLiteral("[终极云杉弩炮] 注册自定义子弹失败: ");
				bepInExWarningLogInterpolatedStringHandler3.AppendFormatted(ex5.Message);
			}
			log9.LogWarning(bepInExWarningLogInterpolatedStringHandler3);
		}
		try
		{
			CustomCore.AddPlantAlmanacStrings(5201, $"终极云杉弩炮({5201})", "凛冽寒风的产物，他…是寒冷的掌权者\n\n<color=#3D1400>作者：</color><color=red>梧萱梦汐X、一只读报帝果</color>\n<color=#3D1400>融合配方：</color><color=red>云杉弩炮 + 究极云杉</color>\n<color=#3D1400>韧性：</color><color=red>300</color>\n<color=#3D1400>伤害：</color><color=red>200 / 1.5秒（直射弩箭） + 100 / 0.02秒（追踪子弹）</color>\n<color=#3D1400>特性：</color><color=red>巨型双格究极植物</color>\n<color=#3D1400>特点：</color><color=red>\n① 免疫沉默和冻结，每5秒获得一层充能，受到雪球（雪叉）/寒冰菇/暴风雪效果时分别获得1/15/60层能量。\n② 每1.5秒发射一发弩箭，子弹可以穿透5次（可穿透冰块），命中僵尸0.3秒后产生小范围爆炸，并造成等量伤害。\n③ 发射弩箭同时发射一发追踪子弹，在场上存在8秒，每0.02秒对僵尸造成100点伤害。子弹每次施加等级1的寒冷状态，赋予2点冻结值，并为本体获得2点能量。\n④ 能量高于30时，每5秒清空能量，为3×4范围的每个植物增加 (能量/植物数量) × (0.5倍护盾 + 1倍血量)。\n\n<color=#3D1400>词条1：</color><color=red>延时飞刃：子弹存在时间增加到24秒。</color>\n<color=#3D1400>词条2：</color><color=red>生机永驻：护盾量和治疗量不再根据植物数量衰减。</color>\n\n<color=#3D1400>宝开语：</color><color=red>终极云杉弩炮小时候只是普通的究极云杉，但是比同伴优异许多，他本以为能够安稳生活下去，直到这天，他在树下避雨，被闪电劈成了歪脖子树。</color>\n");
		}
		catch (Exception ex6)
		{
			ManualLogSource log10 = Log;
			bool isEnabled10 = true;
			BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler4 = new BepInExWarningLogInterpolatedStringHandler(19, 1, ref isEnabled10);
			if (isEnabled10)
			{
				bepInExWarningLogInterpolatedStringHandler4.AppendLiteral("[终极云杉弩炮] 注册图鉴文本失败: ");
				bepInExWarningLogInterpolatedStringHandler4.AppendFormatted(ex6.Message);
			}
			log10.LogWarning(bepInExWarningLogInterpolatedStringHandler4);
		}
		try
		{
			CustomCore.TypeMgrExtra.IsFirePlant.Add((PlantType)5201);
			CustomCore.TypeMgrExtra.IsIcePlant.Add((PlantType)5201);
			CustomCore.TypeMgrExtra.DoubleBoxPlants.Add((PlantType)5201);
		}
		catch (Exception ex7)
		{
			ManualLogSource log11 = Log;
			bool isEnabled11 = true;
			BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler5 = new BepInExWarningLogInterpolatedStringHandler(22, 1, ref isEnabled11);
			if (isEnabled11)
			{
				bepInExWarningLogInterpolatedStringHandler5.AppendLiteral("[终极云杉弩炮] 添加火/冰植物标签失败: ");
				bepInExWarningLogInterpolatedStringHandler5.AppendFormatted(ex7.Message);
			}
			log11.LogWarning(bepInExWarningLogInterpolatedStringHandler5);
		}
		try
		{
			CustomCore.AddUltimatePlant((PlantType)5201);
			Log.LogInfo("[终极云杉弩炮] 已添加到究极植物列表，可使用原有究极云杉词条");
		}
		catch (Exception ex8)
		{
			ManualLogSource log12 = Log;
			bool isEnabled12 = true;
			BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler6 = new BepInExWarningLogInterpolatedStringHandler(22, 1, ref isEnabled12);
			if (isEnabled12)
			{
				bepInExWarningLogInterpolatedStringHandler6.AppendLiteral("[终极云杉弩炮] 添加到究极植物列表失败: ");
				bepInExWarningLogInterpolatedStringHandler6.AppendFormatted(ex8.Message);
			}
			log12.LogWarning(bepInExWarningLogInterpolatedStringHandler6);
		}
		try
		{
			CustomCore.AddFusion(947, 5201, 1247);
			CustomCore.AddFusion(947, 1247, 5201);
			Log.LogInfo("[终极云杉弩炮] 反向融合注册完成：终极云杉弩炮 + 云杉弩炮(1247) → 究极云杉(947)");
		}
		catch (Exception ex9)
		{
			ManualLogSource log13 = Log;
			bool isEnabled13 = true;
			BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler7 = new BepInExWarningLogInterpolatedStringHandler(19, 1, ref isEnabled13);
			if (isEnabled13)
			{
				bepInExWarningLogInterpolatedStringHandler7.AppendLiteral("[终极云杉弩炮] 注册反向融合失败: ");
				bepInExWarningLogInterpolatedStringHandler7.AppendFormatted(ex9.Message);
			}
			log13.LogWarning(bepInExWarningLogInterpolatedStringHandler7);
		}
		Log.LogInfo("[终极云杉弩炮] 插件加载完成");
	}

	public static bool HasWord1Buff()
	{
		try
		{
			return Lawnf.TravelUltimate((UltiBuff)32);
		}
		catch
		{
			return false;
		}
	}

	public static bool HasWord2Buff()
	{
		try
		{
			return Lawnf.TravelUltimate((UltiBuff)33);
		}
		catch
		{
			return false;
		}
	}
}
