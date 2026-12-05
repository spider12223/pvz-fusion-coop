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

namespace SuperBambooShulkSpruce;

[BepInPlugin("custom.superbambooshulkspruce", "SuperBambooShulkSpruce", "1.0")]
public class Core : BasePlugin
{
	public static ManualLogSource? Logger;

	public override void Load()
	{
		Logger = Log;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<SuperBambooShulkSpruceComponent>();
		ClassInjector.RegisterTypeInIl2Cpp<Bullet_SuperBambooShulkSpruce>();
		AssetBundle assetBundle = null;
		bool isEnabled = true;
		try
		{
			Assembly executingAssembly = System.Reflection.Assembly.GetExecutingAssembly();
			string[] array = new string[3] { "superbambooshulkspruce", "SuperBambooShulkSpruce_BepInEx.superbambooshulkspruce", "SuperBambooShulkSpruce.superbambooshulkspruce" };
			string[] manifestResourceNames = executingAssembly.GetManifestResourceNames();
			ManualLogSource log = Log;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(20, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[超级钢木云杉冬笋] 嵌入的资源列表: ");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(string.Join(", ", manifestResourceNames));
			}
			log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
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
						ManualLogSource log2 = Log;
						bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(21, 1, ref isEnabled);
						if (isEnabled)
						{
							bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[超级钢木云杉冬笋] 成功使用资源名称: ");
							bepInExInfoLogInterpolatedStringHandler.AppendFormatted(text2);
						}
						log2.LogInfo(bepInExInfoLogInterpolatedStringHandler);
						break;
					}
				}
				catch (Exception ex)
				{
					ManualLogSource log3 = Log;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(23, 2, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[超级钢木云杉冬笋] 尝试资源名称 ");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(text);
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral(" 失败: ");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					log3.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
			if (assetBundle == null)
			{
				array2 = manifestResourceNames;
				foreach (string text4 in array2)
				{
					if (!text4.ToLower().Contains("superbambooshulkspruce"))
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
							ManualLogSource log4 = Log;
							bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(22, 1, ref isEnabled);
							if (isEnabled)
							{
								bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[超级钢木云杉冬笋] 成功从清单资源加载: ");
								bepInExInfoLogInterpolatedStringHandler.AppendFormatted(text4);
							}
							log4.LogInfo(bepInExInfoLogInterpolatedStringHandler);
							break;
						}
					}
					catch (Exception ex2)
					{
						ManualLogSource log5 = Log;
						BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(24, 2, ref isEnabled);
						if (isEnabled)
						{
							bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[超级钢木云杉冬笋] 从清单资源 ");
							bepInExWarningLogInterpolatedStringHandler.AppendFormatted(text4);
							bepInExWarningLogInterpolatedStringHandler.AppendLiteral(" 加载失败: ");
							bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex2.Message);
						}
						log5.LogWarning(bepInExWarningLogInterpolatedStringHandler);
					}
				}
			}
		}
		catch (Exception ex3)
		{
			ManualLogSource log6 = Log;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(28, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[超级钢木云杉冬笋] 加载AssetBundle失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex3.Message);
			}
			log6.LogError(bepInExErrorLogInterpolatedStringHandler);
			return;
		}
		if (assetBundle == null)
		{
			Log.LogError("[超级钢木云杉冬笋] AssetBundle加载失败");
			return;
		}
		CustomCore.RegisterCustomPlant<BambooSpruce, SuperBambooShulkSpruceComponent>(SuperBambooShulkSpruceComponent.PlantID, assetBundle.GetAsset<GameObject>("SuperBambooShulkSprucePrefab"), assetBundle.GetAsset<GameObject>("SuperBambooShulkSprucePreview"), new List<(int, int)>
		{
			(1217, 39),
			(39, 1217),
			(1260, 33),
			(33, 1260),
			(1264, 36),
			(36, 1264)
		}, 1.5f, 0f, 60, 3000, 7.5f, 550);
		try
		{
			GameObject asset = assetBundle.GetAsset<GameObject>("Bullet_superbambooshulkspruce");
			if (asset != null)
			{
				CustomCore.RegisterCustomBullet<Bullet_spruce, Bullet_SuperBambooShulkSpruce>((BulletType)Bullet_SuperBambooShulkSpruce.BulletID, asset);
				Log.LogInfo("[超级钢木云杉冬笋] 自定义子弹注册成功");
			}
			else
			{
				Log.LogWarning("[超级钢木云杉冬笋] 未找到子弹预制体，将使用默认子弹类型");
			}
		}
		catch (Exception ex4)
		{
			ManualLogSource log7 = Log;
			BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(22, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[超级钢木云杉冬笋] 注册自定义子弹失败: ");
				bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex4.Message);
			}
			log7.LogWarning(bepInExWarningLogInterpolatedStringHandler);
		}
		CustomCore.AddPlantAlmanacStrings(SuperBambooShulkSpruceComponent.PlantID, $"超级钢木云杉冬笋({SuperBambooShulkSpruceComponent.PlantID})", "融合了云杉弓手、冬笋路障和钢叶草的力量，拥有强大的护盾和特殊攻击能力。\n\n<color=#3D1400>配方：</color><color=red>云杉弓手+冬笋路障+钢叶草（无序）</color>\n<color=#3D1400>作者：</color><color=red>梧萱梦汐X、方染Fran</color>\n<color=#3D1400>韧性：</color><color=red>3000</color>\n<color=#3D1400>特点：</color><color=red>\n①免疫沉默\n②每1.5秒增加100护盾值，护盾值叠加至最高2倍韧性的护盾\n③每1.5秒发射一个伤害为60的子弹，子弹击中僵尸后，对比本体血量+护盾和僵尸血量，若（本体血量+护盾）高于僵尸血量，则本体受到数值相当于差的伤害并秒杀僵尸，若（本体血量+护盾）低于僵尸血量，则自身最多扣血到300，然后僵尸受到相应的伤害\n④本体血量低于或等于300时则只会扣除护盾量对僵尸造成伤害，同时会协同发射伤害为75的无限穿透的旋钢钢叶片</color>\n");
		CustomCore.TypeMgrExtra.IsFirePlant.Add((PlantType)SuperBambooShulkSpruceComponent.PlantID);
		Log.LogInfo("[超级钢木云杉冬笋] 插件加载完成!");
	}
}
