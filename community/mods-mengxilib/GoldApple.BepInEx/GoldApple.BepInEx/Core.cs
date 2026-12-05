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

namespace GoldApple.BepInEx;

[BepInPlugin("GoldApple.BepInEx", "GoldApple", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantID = 4035;

	[Obsolete("附魔金苹果不再是一个独立的植物，而是金苹果的星辉属性")]
	public const int EnchantmentPlantID = 4036;

	private const int PEACE_APPLE_ID = 223;

	private const int MARIGOLD_ID = 31;

	private const int GOLD_NUT_ID = 1285;

	public static ManualLogSource Logger { get; private set; }

	public static GameObject ShieldPrefab { get; private set; }

	public static GameObject EnchantmentShieldPrefab { get; private set; }

	public static GameObject EnchantmentGoldApplePrefab { get; private set; }

	public override void Load()
	{
		try
		{
			Logger = Log;
			Log.LogInfo("GoldApple: 开始加载插件...");
			new HarmonyLib.Harmony("GoldApple.BepInEx").PatchAll(System.Reflection.Assembly.GetExecutingAssembly());
			Log.LogInfo("GoldApple: Harmony补丁已注册");
			bool isEnabled = true;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler;
			try
			{
				Type typeFromHandle = typeof(MixBomb);
				MethodInfo method = typeFromHandle.GetMethod("AttributeEvent", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (method == null)
				{
					method = typeFromHandle.GetMethod("AttributeEvent", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				}
				if (method != null)
				{
					Patches patchInfo = HarmonyLib.Harmony.GetPatchInfo(method);
					if (patchInfo != null)
					{
						ManualLogSource log = Log;
						bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(78, 3, ref isEnabled);
						if (isEnabled)
						{
							bepInExInfoLogInterpolatedStringHandler.AppendLiteral("GoldApple: MixBomb.AttributeEvent补丁信息 - Prefixes: ");
							bepInExInfoLogInterpolatedStringHandler.AppendFormatted(patchInfo.Prefixes?.Count ?? 0);
							bepInExInfoLogInterpolatedStringHandler.AppendLiteral(", Postfixes: ");
							bepInExInfoLogInterpolatedStringHandler.AppendFormatted(patchInfo.Postfixes?.Count ?? 0);
							bepInExInfoLogInterpolatedStringHandler.AppendLiteral(", Transpilers: ");
							bepInExInfoLogInterpolatedStringHandler.AppendFormatted(patchInfo.Transpilers?.Count ?? 0);
						}
						log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
						if (patchInfo.Prefixes != null && patchInfo.Prefixes.Count > 0)
						{
							foreach (Patch prefix in patchInfo.Prefixes)
							{
								ManualLogSource log2 = Log;
								bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(29, 2, ref isEnabled);
								if (isEnabled)
								{
									bepInExInfoLogInterpolatedStringHandler.AppendLiteral("GoldApple: Prefix补丁 - ");
									bepInExInfoLogInterpolatedStringHandler.AppendFormatted(prefix.owner);
									bepInExInfoLogInterpolatedStringHandler.AppendLiteral(", 优先级: ");
									bepInExInfoLogInterpolatedStringHandler.AppendFormatted(prefix.priority);
								}
								log2.LogInfo(bepInExInfoLogInterpolatedStringHandler);
							}
						}
						else
						{
							Log.LogWarning("GoldApple: MixBomb.AttributeEvent没有Prefix补丁！");
						}
					}
					else
					{
						Log.LogInfo("GoldApple: 未读取到 MixBomb.AttributeEvent 的补丁信息（可能由运行时裁剪导致），不影响主流程。");
					}
				}
				else
				{
					Log.LogWarning("GoldApple: 无法找到MixBomb.AttributeEvent方法");
				}
			}
			catch (Exception ex)
			{
				ManualLogSource log3 = Log;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(22, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("GoldApple: 检查补丁信息时出错: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log3.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
			ClassInjector.RegisterTypeInIl2Cpp<GoldAppleComponent>();
			Log.LogInfo("GoldApple: 自定义组件已注册");
			RegisterCustomPlant();
			LoadEnchantmentShieldPrefab();
			ManualLogSource log4 = Log;
			bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(37, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("GoldApple: 插件加载完成，植物ID: ");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(4035);
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("（附魔金苹果改为星辉属性）");
			}
			log4.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		}
		catch (Exception ex2)
		{
			ManualLogSource log5 = Log;
			bool isEnabled2 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(20, 2, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("GoldApple: 插件加载失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex2.Message);
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("\n");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex2.StackTrace);
			}
			log5.LogError(bepInExErrorLogInterpolatedStringHandler);
			throw;
		}
	}

	private void RegisterCustomPlant()
	{
		bool isEnabled = true;
		try
		{
			AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "goldapple" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
			if (assetBundle == null)
			{
				Log.LogError("GoldApple: 无法加载AssetBundle 'goldapple'");
				return;
			}
			GameObject asset = assetBundle.GetAsset<GameObject>("GoldApplePrefab");
			GameObject asset2 = assetBundle.GetAsset<GameObject>("GoldApplePreview");
			if (asset == null || asset2 == null)
			{
				Log.LogError("GoldApple: 无法从AssetBundle中找到Prefab或Preview");
				return;
			}
			ShieldPrefab = assetBundle.GetAsset<GameObject>("Shield");
			if (ShieldPrefab == null)
			{
				Log.LogWarning("GoldApple: 无法从AssetBundle中找到Shield Prefab，护盾特效将不可用");
			}
			else
			{
				Log.LogInfo("GoldApple: Shield Prefab已加载");
			}
			List<(int, int)> fusions = new List<(int, int)>
			{
				(223, 31),
				(31, 223)
			};
			CustomCore.RegisterCustomPlant<Apple, GoldAppleComponent>(4035, asset, asset2, fusions, 0f, 0f, 0, 4000, 20f, 250);
			CustomCore.AddPlantAlmanacStrings(4035, "金苹果", "花费金钱获取能量，消耗能量为3x3范围的植物替伤。\n<color=#3D1400>作者：</color><color=red>梧萱梦汐X</color>\n<color=#3D1400>融合配方：</color><color=red>平安果+ 金盏花</color>\n<color=#3D1400>特点：</color>\n<color=red>①使用1000金钱获得5000点能量（无冷却CD），10%概率获得星辉属性</color>\n<color=red>②消耗能量为3x3范围的植物替伤</color>\n<color=red>③能量无上限，不会自动回复</color>\n<color=red>④每秒受到伤害上限为10000点（包括替其他植物承伤）</color>\n<color=#3D1400>星辉属性（附魔金苹果）：</color>\n<color=red>①使用10000金钱获得50000点能量，可使周围3*3范围植物转化为星辉buff植物（如果有的话）</color>\n<color=red>②消耗能量为3x3范围的植物替伤</color>\n<color=red>③每秒自己回复50能量，自身免疫僵尸啃咬，能量为0时冷却5秒后回复能量</color>\n<color=red>④每30秒为3x3范围的植物提供持续30秒的40%攻击力加成</color>\n<color=red>⑤花费1000能量或自身血量来免疫碾压并击退</color>\n<color=red>⑥每秒受到伤害上限为10000点</color>");
			ManualLogSource log = Log;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(26, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("GoldApple: 植物已注册，PlantID: ");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(4035);
			}
			log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		}
		catch (Exception ex)
		{
			ManualLogSource log2 = Log;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(23, 2, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("GoldApple: 注册自定义植物失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("\n");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.StackTrace);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler);
			throw;
		}
	}

	private void LoadEnchantmentShieldPrefab()
	{
		bool isEnabled = true;
		try
		{
			AssetBundle assetBundle = null;
			try
			{
				assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "enchantmentgoldapple" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
			}
			catch (Exception ex)
			{
				ManualLogSource log = Log;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(69, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("GoldApple: 加载AssetBundle 'enchantmentgoldapple' 时发生异常: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("（星辉状态护盾特效将不可用）");
				}
				log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				return;
			}
			if (assetBundle == null)
			{
				Log.LogWarning("GoldApple: 无法加载AssetBundle 'enchantmentgoldapple'（星辉状态护盾特效将不可用）");
				return;
			}
			EnchantmentShieldPrefab = assetBundle.GetAsset<GameObject>("EnchantmentShield");
			if (EnchantmentShieldPrefab == null)
			{
				Log.LogWarning("GoldApple: 无法从AssetBundle中找到EnchantmentShield Prefab，星辉状态护盾特效将不可用");
			}
			else
			{
				Log.LogInfo("GoldApple: EnchantmentShield Prefab已加载（用于星辉状态）");
			}
			EnchantmentGoldApplePrefab = assetBundle.GetAsset<GameObject>("EnchantmentGoldApplePrefab");
			if (EnchantmentGoldApplePrefab == null)
			{
				Log.LogWarning("GoldApple: 无法从AssetBundle中找到EnchantmentGoldApplePrefab，星辉状态模型替换将不可用");
			}
			else
			{
				Log.LogInfo("GoldApple: EnchantmentGoldApplePrefab已加载（用于星辉状态模型替换）");
			}
		}
		catch (Exception ex2)
		{
			ManualLogSource log2 = Log;
			BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler2 = new BepInExWarningLogInterpolatedStringHandler(40, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExWarningLogInterpolatedStringHandler2.AppendLiteral("GoldApple: 加载附魔金苹果护盾特效失败: ");
				bepInExWarningLogInterpolatedStringHandler2.AppendFormatted(ex2.Message);
				bepInExWarningLogInterpolatedStringHandler2.AppendLiteral("（星辉状态护盾特效将不可用）");
			}
			log2.LogWarning(bepInExWarningLogInterpolatedStringHandler2);
		}
	}
}
