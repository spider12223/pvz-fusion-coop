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

namespace UltimateBambooSpruce;

[BepInPlugin("custom.ultimatebamboospruce", "UltimateBambooSpruce", "1.0")]
public class Core : BasePlugin
{
	public static ManualLogSource? Logger;

	public const int TravelBuffWord1Id = 32;

	public const int TravelBuffWord2Id = 33;

	public override void Load()
	{
		Logger = Log;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<UltimateBambooSpruceComponent>();
		ClassInjector.RegisterTypeInIl2Cpp<Bullet_UltimateBambooSpruce>();
		ManualLogSource log = Log;
		bool isEnabled = true;
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(44, 2, ref isEnabled);
		if (isEnabled)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[究极冬笋云杉] 使用游戏原有词条：词条1（延时飞刃）ID=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(32);
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral(", 词条2（生机永驻）ID=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(33);
		}
		log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		AssetBundle assetBundle = null;
		try
		{
			Assembly executingAssembly = System.Reflection.Assembly.GetExecutingAssembly();
			string[] array = new string[3] { "ultimatebamboospruce", "UltimateBambooSpruce_BepInEx.ultimatebamboospruce", "UltimateBambooSpruce.ultimatebamboospruce" };
			string[] manifestResourceNames = executingAssembly.GetManifestResourceNames();
			ManualLogSource log2 = Log;
			bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(18, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[究极冬笋云杉] 嵌入的资源列表: ");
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
						bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(19, 1, ref isEnabled);
						if (isEnabled)
						{
							bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[究极冬笋云杉] 成功使用资源名称: ");
							bepInExInfoLogInterpolatedStringHandler.AppendFormatted(text2);
						}
						log3.LogInfo(bepInExInfoLogInterpolatedStringHandler);
						break;
					}
				}
				catch (Exception ex)
				{
					ManualLogSource log4 = Log;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(21, 2, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[究极冬笋云杉] 尝试资源名称 ");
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
					if (!text4.ToLower().Contains("ultimatebamboospruce"))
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
							bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(20, 1, ref isEnabled);
							if (isEnabled)
							{
								bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[究极冬笋云杉] 成功从清单资源加载: ");
								bepInExInfoLogInterpolatedStringHandler.AppendFormatted(text4);
							}
							log5.LogInfo(bepInExInfoLogInterpolatedStringHandler);
							break;
						}
					}
					catch (Exception ex2)
					{
						ManualLogSource log6 = Log;
						BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(22, 2, ref isEnabled);
						if (isEnabled)
						{
							bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[究极冬笋云杉] 从清单资源 ");
							bepInExWarningLogInterpolatedStringHandler.AppendFormatted(text4);
							bepInExWarningLogInterpolatedStringHandler.AppendLiteral(" 加载失败: ");
							bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex2.Message);
						}
						log6.LogWarning(bepInExWarningLogInterpolatedStringHandler);
					}
				}
			}
		}
		catch (Exception ex3)
		{
			ManualLogSource log7 = Log;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(26, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[究极冬笋云杉] 加载AssetBundle失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex3.Message);
			}
			log7.LogError(bepInExErrorLogInterpolatedStringHandler);
			return;
		}
		if (assetBundle == null)
		{
			Log.LogError("[究极冬笋云杉] AssetBundle加载失败");
			return;
		}
		CustomCore.RegisterCustomPlant<UltimateSpruce, UltimateBambooSpruceComponent>(UltimateBambooSpruceComponent.PlantID, assetBundle.GetAsset<GameObject>("UltimateBambooSprucePrefab"), assetBundle.GetAsset<GameObject>("UltimateBambooSprucePreview"), new List<(int, int)>
		{
			(33, 39),
			(39, 33),
			(947, 39),
			(39, 947)
		}, 1f, 0f, 300, 4500, 7.5f, 550);
		try
		{
			GameObject asset = assetBundle.GetAsset<GameObject>("Bullet_ultimatebamboospruce");
			if (asset != null)
			{
				CustomCore.RegisterCustomBullet<Bullet_spruce, Bullet_UltimateBambooSpruce>((BulletType)Bullet_UltimateBambooSpruce.BulletID, asset);
				Log.LogInfo("[究极冬笋云杉] 自定义子弹注册成功，SetBullet会自动使用此prefab");
			}
			else
			{
				Log.LogWarning("[究极冬笋云杉] 未找到子弹预制体，将使用默认子弹类型");
			}
		}
		catch (Exception ex4)
		{
			ManualLogSource log8 = Log;
			BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(20, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[究极冬笋云杉] 注册自定义子弹失败: ");
				bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex4.Message);
			}
			log8.LogWarning(bepInExWarningLogInterpolatedStringHandler);
		}
		CustomCore.AddPlantAlmanacStrings(UltimateBambooSpruceComponent.PlantID, $"究极冬笋云杉({UltimateBambooSpruceComponent.PlantID})", "白霜凝结至此，冬笋破流之时\n\n<color=#3D1400>配方：</color><color=red>钢叶草←→冬笋</color>\n<color=#3D1400>作者：</color><color=red>梧萱梦汐X、AQS_白鱼</color>\n<color=#3D1400>韧性：</color><color=red>4500</color>\n<color=#3D1400>伤害：</color><color=red>300 / 1s</color>\n<color=#3D1400>特性：</color><color=red>\n1. 究极云杉亚种，充能特点同究极云杉，自身每秒发射一颗伤害300的无衰减溅射子弹，对僵尸造成等同于自身（血量+护盾）的伤害，每次攻击到僵尸随机累计500~1000点能量，并使自身血量减少造成伤害的0.1倍（多个目标受溅射时仅扣除一次）。\n2. 免疫碾压并击退，接触僵尸后秒杀血量低于自身的僵尸，对自身造成该僵尸血量的0.4倍伤害，对高于自身（血量+护盾）的僵尸，则造成等同自身当前（血量+护盾）的伤害，并使自身血量最低降低到1000。\n3. 对抗僵尸时消耗一点充能使坚韧度+2，同时上下左右每有一颗冬笋类植物自身坚韧度+1.5\n坚韧度: 默认为1，冬笋对抗僵尸时，自身血量视作（韧性度）倍，受到伤害则为（1/韧性度）倍。\n4. 能量高于50时，每五秒会消耗所有能量为3×3植物进行数值为（能量/植物数量）×（0.3倍护盾+0.7倍血量）的回血和护盾。</color>\n\n<color=#3D1400>词条1：</color><color=red>延时飞刃: 究极云杉子弹存在时间增加到15秒，究极冬笋云杉子弹可以额外贯穿两只僵尸。</color>\n<color=#3D1400>词条2：</color><color=red>生机永驻: 护盾量和治疗量不再根据植物数量衰减，且究极冬笋云杉受僵尸触碰时受到的最终伤害×0.3</color>\n\n<color=#808080>真是奇怪，笋怎么会有浪潮的花纹呢？兴许是对那位守护神身上痕迹的模仿？又或者是和他一样也被后辈涂上了痕迹？总之，他是那位守护神的老朋友之一。</color>\n");
		CustomCore.TypeMgrExtra.IsFirePlant.Add((PlantType)UltimateBambooSpruceComponent.PlantID);
		try
		{
			CustomCore.AddUltimatePlant((PlantType)UltimateBambooSpruceComponent.PlantID);
			ManualLogSource log9 = Log;
			bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(31, 0, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[究极冬笋云杉] 已添加到究极植物列表，可以使用词条32和33");
			}
			log9.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		}
		catch (Exception ex5)
		{
			ManualLogSource log10 = Log;
			BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(21, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[究极冬笋云杉] 添加到究极植物列表失败：");
				bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex5.Message);
			}
			log10.LogWarning(bepInExWarningLogInterpolatedStringHandler);
		}
		CustomCore.AddFusion(947, UltimateBambooSpruceComponent.PlantID, 33);
		CustomCore.AddFusion(947, 33, UltimateBambooSpruceComponent.PlantID);
		ManualLogSource log11 = Log;
		bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(48, 1, ref isEnabled);
		if (isEnabled)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[究极冬笋云杉] 反向融合注册完成：究极冬笋云杉(");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(UltimateBambooSpruceComponent.PlantID);
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral(") + 钢叶草(33) → 究极云杉(947)");
		}
		log11.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		Log.LogInfo("[究极冬笋云杉] 插件加载完成!");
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
