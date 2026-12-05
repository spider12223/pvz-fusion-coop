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

namespace NahidaBepInEx;

[BepInPlugin("Nahida.SniperPea", "Nahida SniperPea", "1.0.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		Log.LogInfo("Nahida: 开始加载插件...");
		new HarmonyLib.Harmony("Nahida.SniperPea").PatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<NahidaSniper>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "nahida" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			Log.LogError("Nahida: 读取 AssetBundle 失败（nahida），请检查是否已作为嵌入资源打入 dll");
			return;
		}
		Log.LogInfo("Nahida: AssetBundle 加载成功");
		AudioClip audioClip = null;
		try
		{
			try
			{
				audioClip = assetBundle.GetAsset<AudioClip>("NahidaAttackSound");
			}
			catch (Exception ex)
			{
				ManualLogSource log = Log;
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(35, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("Nahida: 尝试加载 NahidaAttackSound 失败: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				audioClip = null;
			}
			if (audioClip == null)
			{
				try
				{
					audioClip = assetBundle.GetAsset<AudioClip>("Nahida Attack Sound");
				}
				catch (Exception ex2)
				{
					ManualLogSource log2 = Log;
					bool isEnabled2 = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler2 = new BepInExWarningLogInterpolatedStringHandler(37, 1, ref isEnabled2);
					if (isEnabled2)
					{
						bepInExWarningLogInterpolatedStringHandler2.AppendLiteral("Nahida: 尝试加载 Nahida Attack Sound 失败: ");
						bepInExWarningLogInterpolatedStringHandler2.AppendFormatted(ex2.Message);
					}
					log2.LogWarning(bepInExWarningLogInterpolatedStringHandler2);
					audioClip = null;
				}
			}
			if (audioClip != null)
			{
				try
				{
					audioClip.LoadAudioData();
					Log.LogInfo("Nahida: 自定义攻击音效加载成功");
				}
				catch (Exception ex3)
				{
					ManualLogSource log3 = Log;
					bool isEnabled3 = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler3 = new BepInExWarningLogInterpolatedStringHandler(19, 1, ref isEnabled3);
					if (isEnabled3)
					{
						bepInExWarningLogInterpolatedStringHandler3.AppendLiteral("Nahida: 预加载音频数据失败: ");
						bepInExWarningLogInterpolatedStringHandler3.AppendFormatted(ex3.Message);
					}
					log3.LogWarning(bepInExWarningLogInterpolatedStringHandler3);
				}
			}
			else
			{
				Log.LogInfo("Nahida: 未找到自定义攻击音效（尝试了 NahidaAttackSound 和 Nahida Attack Sound），将使用默认音效");
			}
		}
		catch (Exception ex4)
		{
			ManualLogSource log4 = Log;
			bool isEnabled4 = true;
			BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler4 = new BepInExWarningLogInterpolatedStringHandler(30, 1, ref isEnabled4);
			if (isEnabled4)
			{
				bepInExWarningLogInterpolatedStringHandler4.AppendLiteral("Nahida: 加载自定义攻击音效时出错: ");
				bepInExWarningLogInterpolatedStringHandler4.AppendFormatted(ex4.Message);
				bepInExWarningLogInterpolatedStringHandler4.AppendLiteral("，将使用默认音效");
			}
			log4.LogWarning(bepInExWarningLogInterpolatedStringHandler4);
			audioClip = null;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("NahidaPrefab");
		CustomCore.RegisterCustomPlant<SniperPea, NahidaSniper>(NahidaSniper.PlantID, asset, assetBundle.GetAsset<GameObject>("NahidaPreview"), new List<(int, int)>(), 3f, 0f, 500, 300, 0f, 650);
		if (audioClip != null)
		{
			NahidaSniper.AttackSoundClip = audioClip;
		}
		CustomCore.AddPlantAlmanacStrings(NahidaSniper.PlantID, "纳西妲(" + NahidaSniper.PlantID + ")", "定期狙击一只僵尸，锁定目标后每次攻击造成范围伤害，且每次攻击伤害翻倍，锁定下一只僵尸时伤害重置。\n作者：梧萱梦汐X\n起始伤害为500，3秒一次攻击，锁定场上随机一只僵尸，每次攻击造成3*3范围伤害且伤害翻倍，目标死亡后自动转移锁定目标并重置伤害。");
		CustomCore.RegisterCustomCardToColorfulCards((PlantType)NahidaSniper.PlantID);
		ManualLogSource log5 = Log;
		bool isEnabled5 = true;
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(25, 1, ref isEnabled5);
		if (isEnabled5)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("Nahida: 植物注册完成，PlantID = ");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(NahidaSniper.PlantID);
		}
		log5.LogInfo(bepInExInfoLogInterpolatedStringHandler);
	}
}
