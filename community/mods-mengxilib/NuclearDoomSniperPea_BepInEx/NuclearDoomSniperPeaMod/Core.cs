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

namespace NuclearDoomSniperPeaMod;

[BepInPlugin("NuclearDoomSniperPea", "NuclearDoomSniperPea", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantId = 1780;

	public static int Buff1 = -1;

	public static int Buff2 = -1;

	public static int BuffNuclearRay = 0;

	public const string BundleName = "nucleardoomsniperpea";

	public static GameObject ShootFirePrefab;

	public static GameObject DoomPrefab;

	public static GameObject RadiationPrefab;

	public override void Load()
	{
		Log.LogInfo("[NuclearDoomSniperPea] 开始加载插件...");
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		Log.LogInfo("[NuclearDoomSniperPea] Harmony 补丁已注册");
		ClassInjector.RegisterTypeInIl2Cpp<NuclearDoomSniperPea>();
		Log.LogInfo("[NuclearDoomSniperPea] 组件类型已注册到 Il2Cpp");
		AssetBundle assetBundle = TryLoadBundle();
		if (assetBundle == null)
		{
			Log.LogError("[NuclearDoomSniperPea] AssetBundle 加载失败（nucleardoomsniperpea），植物不会注册。");
			return;
		}
		GameObject asset;
		GameObject asset2;
		try
		{
			asset = assetBundle.GetAsset<GameObject>("NuclearDoomSniperPeaPrefab");
			asset2 = assetBundle.GetAsset<GameObject>("NuclearDoomSniperPeaPreview");
			ShootFirePrefab = assetBundle.GetAsset<GameObject>("ShootFire_NuclearDoomSniperPea");
			DoomPrefab = assetBundle.GetAsset<GameObject>("Doom_NuclearDoomSniperPea");
			RadiationPrefab = assetBundle.GetAsset<GameObject>("Radiation_NuclearDoomSniperPea");
			if (ShootFirePrefab != null)
			{
				Log.LogInfo("[NuclearDoomSniperPea] 射线预制体加载成功");
			}
			if (DoomPrefab != null)
			{
				Log.LogInfo("[NuclearDoomSniperPea] 核爆预制体加载成功");
			}
			if (RadiationPrefab != null)
			{
				Log.LogInfo("[NuclearDoomSniperPea] 辐射雾预制体加载成功");
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(50, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[NuclearDoomSniperPea] 从 AssetBundle 获取 prefab 失败：");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log.LogError(bepInExErrorLogInterpolatedStringHandler);
			return;
		}
		if (asset == null || asset2 == null)
		{
			Log.LogError("[NuclearDoomSniperPea] 预制体 NuclearDoomSniperPeaPrefab / NuclearDoomSniperPeaPreview 未找到。");
			return;
		}
		try
		{
			CustomCore.RegisterCustomPlant<DoomSniper, NuclearDoomSniperPea>(1780, asset, asset2, new List<(int, int)>
			{
				(1272, 959),
				(959, 1272)
			}, 3f, 0f, 300, 1800, 7.5f, 650);
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(39, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[NuclearDoomSniperPea] 植物已注册，PlantId = ");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(1780);
			}
			log2.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		}
		catch (Exception ex2)
		{
			ManualLogSource log3 = Log;
			bool isEnabled3 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler2 = new BepInExErrorLogInterpolatedStringHandler(47, 2, ref isEnabled3);
			if (isEnabled3)
			{
				bepInExErrorLogInterpolatedStringHandler2.AppendLiteral("[NuclearDoomSniperPea] RegisterCustomPlant 失败：");
				bepInExErrorLogInterpolatedStringHandler2.AppendFormatted(ex2.Message);
				bepInExErrorLogInterpolatedStringHandler2.AppendLiteral("\n");
				bepInExErrorLogInterpolatedStringHandler2.AppendFormatted(ex2.StackTrace);
			}
			log3.LogError(bepInExErrorLogInterpolatedStringHandler2);
			return;
		}
		try
		{
			CustomCore.AddPlantAlmanacStrings(1780, $"终极末日死神狙击射手 ({1780})", "<color=black>作者：</color><color=red>梧萱梦汐X、文枭S、肥坨饿弱-OfficialS、蛙趣_キ 、挥刀不事灰刀</color>\n<color=black>配方：</color><color=red>死神狙击射手 + 核爆樱桃</color>\n<color=black>韧性：</color><color=red>1800</color>\n<color=black>攻击：</color><color=red>1800 / 3秒，狂热时 1秒</color>\n<color=black>特点：</color><color=red>可对空；免疫子弹攻击；每3秒发射1800伤害的末日射线，命中即触发核爆特效，并在命中格生成/刷新辐射雾；辐射雾固定10秒（场上最多1个，超出则替换最早的），重复命中会重置时间；每1秒对以该格为中心5*5范围造成 1800×剩余秒数的伤害，结束时再聚爆一次（对全屏造成3600伤害）；核爆特效同屏最多1个；每命中1只僵尸+1充能；100充能进入10秒狂热（射速×3）。</color>\n<color=black>词条：</color><color=red>末日审判：所有伤害乘三；蓄势樱绽：标记场上血量最高的僵尸，每3秒对其造成7200伤害。</color>");
		}
		catch (Exception ex3)
		{
			ManualLogSource log4 = Log;
			bool isEnabled4 = true;
			BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(32, 1, ref isEnabled4);
			if (isEnabled4)
			{
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[NuclearDoomSniperPea] 注册图鉴文本失败：");
				bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex3.Message);
			}
			log4.LogWarning(bepInExWarningLogInterpolatedStringHandler);
		}
		RegisterTravelBuffs();
	}

	private void RegisterTravelBuffs()
	{
		try
		{
			Buff1 = CustomCore.RegisterCustomBuff("蓄势樱绽：标记场上血量最高的僵尸，每3秒对其造成7200伤害（受末日审判×3影响）。", (BuffType)1, () => true, 0, (PlantType)1780, 1, BuffBgType.Day, (ZombieType)(-1), 761001, (PlantType)(-1));
			Buff2 = CustomCore.RegisterCustomBuff("末日审判：所有伤害×3。", (BuffType)1, () => true, 0, (PlantType)1780, 1, BuffBgType.Day, (ZombieType)(-1), 761002, (PlantType)(-1));
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(49, 2, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[NuclearDoomSniperPea] 普通词条注册完成：蓄势樱绽 ID=");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(Buff1);
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("，末日审判 ID=");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(Buff2);
			}
			log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		}
		catch (Exception ex)
		{
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(32, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[NuclearDoomSniperPea] 注册旅行词条失败：");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}

	private AssetBundle TryLoadBundle()
	{
		try
		{
			AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "nucleardoomsniperpea" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
			if (assetBundle != null)
			{
				Log.LogInfo("[NuclearDoomSniperPea] 已从嵌入资源加载 AssetBundle。");
				return assetBundle;
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(46, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[NuclearDoomSniperPea] 从嵌入资源加载 AssetBundle 失败：");
				bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
		}
		try
		{
			string directoryName = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
			if (!string.IsNullOrEmpty(directoryName))
			{
				string[] array = new string[3]
				{
					Path.Combine(directoryName, "nucleardoomsniperpea"),
					Path.Combine(directoryName, "nucleardoomsniperpea.unity3d"),
					Path.Combine(directoryName, "nucleardoomsniperpea.bundle")
				};
				foreach (string text in array)
				{
					if (!File.Exists(text))
					{
						continue;
					}
					try
					{
						ManualLogSource log2 = Log;
						bool isEnabled2 = true;
						BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(45, 1, ref isEnabled2);
						if (isEnabled2)
						{
							bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[NuclearDoomSniperPea] 尝试从 ");
							bepInExInfoLogInterpolatedStringHandler.AppendFormatted(text);
							bepInExInfoLogInterpolatedStringHandler.AppendLiteral(" 加载 AssetBundle...");
						}
						log2.LogInfo(bepInExInfoLogInterpolatedStringHandler);
						AssetBundle assetBundle2 = AssetBundle.LoadFromFile(text);
						if (assetBundle2 != null)
						{
							return assetBundle2;
						}
					}
					catch (Exception ex2)
					{
						ManualLogSource log3 = Log;
						bool isEnabled3 = true;
						BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler2 = new BepInExWarningLogInterpolatedStringHandler(31, 2, ref isEnabled3);
						if (isEnabled3)
						{
							bepInExWarningLogInterpolatedStringHandler2.AppendLiteral("[NuclearDoomSniperPea] 从 ");
							bepInExWarningLogInterpolatedStringHandler2.AppendFormatted(text);
							bepInExWarningLogInterpolatedStringHandler2.AppendLiteral(" 加载失败：");
							bepInExWarningLogInterpolatedStringHandler2.AppendFormatted(ex2.Message);
						}
						log3.LogWarning(bepInExWarningLogInterpolatedStringHandler2);
					}
				}
			}
		}
		catch (Exception ex3)
		{
			ManualLogSource log4 = Log;
			bool isEnabled4 = true;
			BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler3 = new BepInExWarningLogInterpolatedStringHandler(44, 1, ref isEnabled4);
			if (isEnabled4)
			{
				bepInExWarningLogInterpolatedStringHandler3.AppendLiteral("[NuclearDoomSniperPea] 从文件加载 AssetBundle 失败：");
				bepInExWarningLogInterpolatedStringHandler3.AppendFormatted(ex3.Message);
			}
			log4.LogWarning(bepInExWarningLogInterpolatedStringHandler3);
		}
		return null;
	}
}
