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

namespace UltimateChomperPumpkin.BepInEx;

[BepInPlugin("inf75.ultimatechomperpumpkin", "UltimateChomperPumpkin", "1.0.0")]
public class Core : BasePlugin
{
	internal const int PlantId = 1790;

	internal const int PlantToughness = 16000;

	internal const int DamageLimit = 4000;

	private const float PlantCooldown = 75f;

	private const int PlantSunCost = 600;

	internal static ManualLogSource PluginLog { get; private set; }

	public override void Load()
	{
		try
		{
			PluginLog = Log;
		}
		catch (Exception ex)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(17, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[究极樱桃堡垒] 初始化日志失败：");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
		try
		{
			HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		}
		catch (Exception ex2)
		{
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler2 = new BepInExErrorLogInterpolatedStringHandler(24, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler2.AppendLiteral("[究极樱桃堡垒] Harmony 补丁注册失败：");
				bepInExErrorLogInterpolatedStringHandler2.AppendFormatted(ex2.Message);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler2);
			return;
		}
		try
		{
			ClassInjector.RegisterTypeInIl2Cpp<UltimateChomperPumpkinComponent>();
		}
		catch (Exception ex3)
		{
			ManualLogSource log3 = Log;
			bool isEnabled3 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler3 = new BepInExErrorLogInterpolatedStringHandler(23, 1, ref isEnabled3);
			if (isEnabled3)
			{
				bepInExErrorLogInterpolatedStringHandler3.AppendLiteral("[究极樱桃堡垒] IL2CPP 组件注册失败：");
				bepInExErrorLogInterpolatedStringHandler3.AppendFormatted(ex3.Message);
			}
			log3.LogError(bepInExErrorLogInterpolatedStringHandler3);
			return;
		}
		AssetBundle assetBundle;
		try
		{
			assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "ultimatechomperpumpkin" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		}
		catch (Exception ex4)
		{
			ManualLogSource log4 = Log;
			bool isEnabled4 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler4 = new BepInExErrorLogInterpolatedStringHandler(17, 1, ref isEnabled4);
			if (isEnabled4)
			{
				bepInExErrorLogInterpolatedStringHandler4.AppendLiteral("[究极樱桃堡垒] 资源包加载失败：");
				bepInExErrorLogInterpolatedStringHandler4.AppendFormatted(ex4.Message);
			}
			log4.LogError(bepInExErrorLogInterpolatedStringHandler4);
			return;
		}
		if (assetBundle == null)
		{
			Log.LogError("[究极樱桃堡垒] 资源包加载失败：返回结果为空。");
			return;
		}
		GameObject asset;
		GameObject asset2;
		try
		{
			asset = assetBundle.GetAsset<GameObject>("UltimateChomperPumpkinPrefab");
			asset2 = assetBundle.GetAsset<GameObject>("UltimateChomperPumpkinPreview");
		}
		catch (Exception ex5)
		{
			ManualLogSource log5 = Log;
			bool isEnabled5 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler5 = new BepInExErrorLogInterpolatedStringHandler(17, 1, ref isEnabled5);
			if (isEnabled5)
			{
				bepInExErrorLogInterpolatedStringHandler5.AppendLiteral("[究极樱桃堡垒] 读取预制体失败：");
				bepInExErrorLogInterpolatedStringHandler5.AppendFormatted(ex5.Message);
			}
			log5.LogError(bepInExErrorLogInterpolatedStringHandler5);
			return;
		}
		if (asset == null || asset2 == null || asset.transform == null || asset2.transform == null)
		{
			Log.LogError("[究极樱桃堡垒] 无法在 AssetBundle 中找到 UltimateChomperPumpkinPrefab/UltimateChomperPumpkinPreview，请确认资源名称。");
			return;
		}
		try
		{
			asset.tag = "Plant";
			asset2.tag = "Preview";
			asset.transform.localScale = Vector3.one * 0.35f;
			asset2.transform.localScale = Vector3.one * 0.3f;
		}
		catch (Exception ex6)
		{
			ManualLogSource log6 = Log;
			bool isEnabled6 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler6 = new BepInExErrorLogInterpolatedStringHandler(18, 1, ref isEnabled6);
			if (isEnabled6)
			{
				bepInExErrorLogInterpolatedStringHandler6.AppendLiteral("[究极樱桃堡垒] 预制体初始化失败：");
				bepInExErrorLogInterpolatedStringHandler6.AppendFormatted(ex6.Message);
			}
			log6.LogError(bepInExErrorLogInterpolatedStringHandler6);
			return;
		}
		try
		{
			CustomCore.RegisterCustomPlant<ChomperPumpkin, UltimateChomperPumpkinComponent>(1790, asset, asset2, new List<(int, int)> { (1327, 903) }, 1.75f, 0f, 0, 16000, 75f, 600);
		}
		catch (Exception ex7)
		{
			ManualLogSource log7 = Log;
			bool isEnabled7 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler7 = new BepInExErrorLogInterpolatedStringHandler(16, 1, ref isEnabled7);
			if (isEnabled7)
			{
				bepInExErrorLogInterpolatedStringHandler7.AppendLiteral("[究极樱桃堡垒] 注册植物失败：");
				bepInExErrorLogInterpolatedStringHandler7.AppendFormatted(ex7.Message);
			}
			log7.LogError(bepInExErrorLogInterpolatedStringHandler7);
			return;
		}
		try
		{
			CustomCore.TypeMgrExtra.IsPumpkin.Add((PlantType)1790);
		}
		catch (Exception ex8)
		{
			ManualLogSource log8 = Log;
			bool isEnabled8 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler8 = new BepInExErrorLogInterpolatedStringHandler(18, 1, ref isEnabled8);
			if (isEnabled8)
			{
				bepInExErrorLogInterpolatedStringHandler8.AppendLiteral("[究极樱桃堡垒] 设置南瓜类别失败：");
				bepInExErrorLogInterpolatedStringHandler8.AppendFormatted(ex8.Message);
			}
			log8.LogError(bepInExErrorLogInterpolatedStringHandler8);
		}
		try
		{
			CustomCore.TypeMgrExtra.IsNut.Add((PlantType)1790);
			CustomCore.TypeMgrExtra.IsTallNut.Add((PlantType)1790);
		}
		catch (Exception ex9)
		{
			ManualLogSource log9 = Log;
			bool isEnabled9 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler9 = new BepInExErrorLogInterpolatedStringHandler(18, 1, ref isEnabled9);
			if (isEnabled9)
			{
				bepInExErrorLogInterpolatedStringHandler9.AppendLiteral("[究极樱桃堡垒] 设置植物类别失败：");
				bepInExErrorLogInterpolatedStringHandler9.AppendFormatted(ex9.Message);
			}
			log9.LogError(bepInExErrorLogInterpolatedStringHandler9);
		}
		try
		{
			CustomCore.AddPlantAlmanacStrings(1790, "究极樱桃堡垒（1790）", "<color=#3D1400>作者：</color><color=#FF0000>梧萱梦汐X、屑虹</color>\n<color=#3D1400>定位：</color><color=#FF0000>防御·支援·大嘴南瓜亚种</color>\n<color=#3D1400>配方：</color><color=#FF0000>大嘴南瓜 + 究极樱桃战神（单向融合）</color>\n<color=#3D1400>基础韧性：</color><color=#FF0000>16000（单次受击限伤 4000）</color>\n<color=#3D1400>特点①：</color><color=#FF0000>出场 7.5 秒后生产一袋消化液，此后每 40 秒生产一袋，最多同时拥有 3 袋。</color>\n<color=#3D1400>特点②：</color><color=#FF0000>当壳内大嘴花类植物处于消化时间时，自动消耗一袋消化液，使其立即完成消化。</color>\n<color=#3D1400>特点③：</color><color=#FF0000>受到樱桃爆炸时不受伤害，改为回复生命值。</color>\n<color=#3D1400>特点④：</color><color=#FF0000>防碾压并对试图碾压的目标造成击退效果。</color>\n<color=#3D1400>特点⑤：</color><color=#FF0000>累计损失每 500 点生命值，都会在所在格触发一次樱桃爆炸。</color>\n<color=#3D1400>特点⑥：</color><color=#FF0000>血量降至 3000 以下时，会自动清理左右两侧可吞噬僵尸，并回复 8000 生命值（每局仅触发一次）。</color>");
		}
		catch (Exception ex10)
		{
			ManualLogSource log10 = Log;
			bool isEnabled10 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler10 = new BepInExErrorLogInterpolatedStringHandler(18, 1, ref isEnabled10);
			if (isEnabled10)
			{
				bepInExErrorLogInterpolatedStringHandler10.AppendLiteral("[究极樱桃堡垒] 添加图鉴文本失败：");
				bepInExErrorLogInterpolatedStringHandler10.AppendFormatted(ex10.Message);
			}
			log10.LogError(bepInExErrorLogInterpolatedStringHandler10);
		}
		Log.LogInfo("[究极樱桃堡垒] 注册完成，可以在旅行模式中通过融合获得。");
	}
}
