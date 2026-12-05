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

namespace TaoistGlutinous.BepInEx;

[BepInPlugin("TaoistGlutinous.BepInEx", "TaoistGlutinous(糯米天师)", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantID = 5241;

	public const int ExplodeDamage = 3600;

	public const float DebuffDuration = 10f;

	public const int MaxStacks = 3;

	public const float AttackInterval = 1.5f;

	public new static ManualLogSource Log { get; private set; }

	public static Sprite StickyRiceIcon { get; private set; }

	public override void Load()
	{
		Log = base.Log;
		Log.LogInfo("[TaoistGlutinous] 糯米天师 开始加载...");
		bool isEnabled = true;
		try
		{
			HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
			ClassInjector.RegisterTypeInIl2Cpp<TaoistGlutinous>();
			ClassInjector.RegisterTypeInIl2Cpp<StickyRiceDebuff>();
			Log.LogInfo("[TaoistGlutinous] Harmony补丁与类型注册完成");
		}
		catch (Exception ex)
		{
			ManualLogSource log = Log;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(30, 2, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[TaoistGlutinous] 补丁/类型注册失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("\n");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.StackTrace);
			}
			log.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
		AssetBundle assetBundle = null;
		try
		{
			assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "taoistglutinous" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		}
		catch (Exception ex2)
		{
			ManualLogSource log2 = Log;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(35, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[TaoistGlutinous] 加载AssetBundle失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex2.Message);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler);
			return;
		}
		if (assetBundle == null)
		{
			Log.LogError("[TaoistGlutinous] AssetBundle为null");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("TaoistGlutinousPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("TaoistGlutinousPreview");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[TaoistGlutinous] 找不到 TaoistGlutinousPrefab / TaoistGlutinousPreview");
			return;
		}
		StickyRiceIcon = LoadStickyRiceIcon(assetBundle);
		try
		{
			CustomCore.RegisterCustomPlant<Cabbage, TaoistGlutinous>(5241, asset, asset2, new List<(int, int)>(), 1.5f, 0f, 0, 300, 50f, 250);
			CustomCore.RegisterCustomCardToColorfulCards((PlantType)5241);
			CustomCore.AddPlantAlmanacStrings((PlantType)5241, "糯米天师", "彩卡植物。\n对前方最近的僵尸投出糯米团，定身并叠层延迟爆炸。\n<color=#3D1400>作者：</color><color=red>梧萱梦汐X</color>\n<color=#3D1400>韧性：</color><color=red>300</color>\n<color=#3D1400>花费：</color><color=red>250</color>\n<color=#3D1400>冷却：</color><color=red>50s</color>\n<color=#3D1400>特点：</color><color=red>①每次攻击对前方本行最近的僵尸附加糯米团\n②糯米团持续期间僵尸定身，可叠加至三层（累计10秒，超时则重新叠层计算）\n③叠加至三层时秒杀该僵尸（僵王除外）并释放3600毁灭爆炸</color>", "糯米天师其实并不善道术，当有人问起她高效驱邪的秘诀时，她总会指向自己的道袍，其实她只是众多糯米投手中的一员，直到她某天观察毁灭菇时突发奇想，往糯米中放入了炸药。", 250);
			Log.LogInfo("[TaoistGlutinous] 糯米天师(5241) 注册完成");
		}
		catch (Exception ex3)
		{
			ManualLogSource log3 = Log;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(27, 2, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[TaoistGlutinous] 注册植物失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex3.Message);
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("\n");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex3.StackTrace);
			}
			log3.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}

	private static Sprite LoadStickyRiceIcon(AssetBundle bundle)
	{
		try
		{
			Sprite asset = bundle.GetAsset<Sprite>("Stickybomb_Rice");
			if (asset != null)
			{
				return asset;
			}
		}
		catch
		{
		}
		try
		{
			Texture2D asset2 = bundle.GetAsset<Texture2D>("Stickybomb_Rice");
			if (asset2 != null)
			{
				return Sprite.Create(asset2, new Rect(0f, 0f, asset2.width, asset2.height), new Vector2(0.5f, 0.5f));
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(43, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[TaoistGlutinous] 加载 Stickybomb_Rice 贴图失败: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
		Log?.LogWarning("[TaoistGlutinous] 未找到 Stickybomb_Rice 图标，糯米团将无图标显示");
		return null;
	}
}
