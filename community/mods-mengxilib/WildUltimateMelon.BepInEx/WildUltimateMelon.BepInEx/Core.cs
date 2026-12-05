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

namespace WildUltimateMelon.BepInEx;

[BepInPlugin("inf75.wildultimatemelon", "WildUltimateMelon", "1.0")]
public class Core : BasePlugin
{
	private const int PLANT_ID = 1666;

	private const int PLANT_TOUGHNESS = 1000;

	private const float ATTACK_INTERVAL = 2f;

	private const int ATTACK_DAMAGE = 1000;

	private const float PLANT_COOLDOWN = 60f;

	private const int PLANT_SUN_COST = 1000;

	public override void Load()
	{
		try
		{
			HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
			ClassInjector.RegisterTypeInIl2Cpp<WildUltimateMelonComponent>();
			ClassInjector.RegisterTypeInIl2Cpp<Bullet_UltimateMelon>();
			AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "wildultimatemelon" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
			if (assetBundle == null)
			{
				Log.LogError("[错误] AssetBundle 加载失败，请检查资源包名称和路径！");
				return;
			}
			GameObject gameObject = null;
			string[] array = new string[4] { "Bullet_wildultimateMelon", "BulletPrefab", "Bullet_UltimateMelonPrefab", "Bullet_ultimateMelonPrefab" };
			foreach (string text in array)
			{
				try
				{
					gameObject = assetBundle.GetAsset<GameObject>(text);
					if (gameObject != null)
					{
						ManualLogSource log = Log;
						bool isEnabled = true;
						BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(16, 1, ref isEnabled);
						if (isEnabled)
						{
							bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[信息] 成功加载子弹预制体: ");
							bepInExInfoLogInterpolatedStringHandler.AppendFormatted(text);
						}
						log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
						break;
					}
				}
				catch
				{
				}
			}
			if (gameObject != null)
			{
				CustomCore.RegisterCustomBullet<Bullet_ultimateMelon, Bullet_UltimateMelon>((BulletType)Bullet_UltimateMelon.Bullet_ID, gameObject);
				Log.LogInfo("[信息] 成功注册自定义子弹");
			}
			else
			{
				Log.LogWarning("[警告] 未找到子弹预制体，将使用默认子弹类型。请检查 assetbundle 中是否包含子弹预制体资源。");
			}
			GameObject asset = assetBundle.GetAsset<GameObject>("WildUltimateMelonPrefab");
			GameObject asset2 = assetBundle.GetAsset<GameObject>("WildUltimateMelonPreview");
			if (asset == null)
			{
				Log.LogError("[错误] WildUltimateMelonPrefab 加载失败，请检查资源包内容和名字！");
				return;
			}
			if (asset2 == null)
			{
				Log.LogError("[错误] WildUltimateMelonPreview 加载失败，请检查资源包内容和名字！");
				return;
			}
			Log.LogInfo("[信息] 成功加载预制体和预览图");
			asset.tag = "Plant";
			asset2.tag = "Preview";
			asset2.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f);
			asset.transform.localScale = new Vector3(0.6f, 0.6f, 0.6f);
			CustomCore.RegisterCustomPlant<UltimateMelon, WildUltimateMelonComponent>(1666, asset, asset2, new List<(int, int)>(), 2f, 0f, 1000, 1000, 60f, 1000);
			CustomCore.RegisterCustomMixBombFusion((PlantType)1119, (PlantType)914, (PlantType)1119, (PlantType)1666, "融合配方无效：请按蒜西瓜投手-究极投手-蒜西瓜投手顺序融合");
			CustomCore.TypeMgrExtra.DoubleBoxPlants.Add((PlantType)1666);
			string name = $"巨型究极投手({1666})";
			string description = "蒜香满园，香飘十里！\n\n<color=#3D1400>作者：</color><color=red>梧萱梦汐X、文枭S、一只读报帝果</color>\n<color=#3D1400>韧性：</color><color=red>1000</color>\n<color=#3D1400>伤害：</color><color=red>1000/2秒</color>\n<color=#3D1400>特点：</color><color=red>巨型两格植物。有60%概率连射，连射可连射。有60%概率额外散射，散射数量等于本行僵尸数量。巨型大蒜卷溅射有蒜值增伤并赋予3点蒜值，命中时分裂为3个大蒜卷，3个蒜卷心菜，3个蒜玉米粒(25%概率为蒜黄油)和3个蒜西瓜，享受究极投手的词条。继承大蒜特性：被啃咬时使啃咬者换行，单次伤害限伤15。</color>\n<color=#3D1400>融合配方：</color><color=red>蒜西瓜投手∞究极投手∞蒜西瓜投手（洋芋三合一）</color>\n<color=#3D1400>限制：</color><color=red>禁止种植于最右格。</color>\n\n<color=#3D1400>宝开语：</color>\n<color=#3D1400>根据战场上的特有定律，体型过于笨拙总是会导致屡屡吃瘪，但是巨型究极投手却以极为笨拙的体型愣是很少受伤。\"我不知道啊，他们总是靠近我就莫名其妙的躺下了，\"巨型究极投手说道。据一位侥幸存活下来的僵尸称，在靠近巨型究极投手方圆10米范围内，他们就闻到了一股类似于臭袜子在shit里泡了好几天的味道。</color>";
			CustomCore.AddPlantAlmanacStrings(1666, name, description);
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler2 = new BepInExInfoLogInterpolatedStringHandler(16, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExInfoLogInterpolatedStringHandler2.AppendLiteral("[巨型究极投手] 植物 ");
				bepInExInfoLogInterpolatedStringHandler2.AppendFormatted(1666);
				bepInExInfoLogInterpolatedStringHandler2.AppendLiteral(" 已注册");
			}
			log2.LogInfo(bepInExInfoLogInterpolatedStringHandler2);
		}
		catch (Exception ex)
		{
			ManualLogSource log3 = Log;
			bool isEnabled3 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(18, 2, ref isEnabled3);
			if (isEnabled3)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[巨型究极投手] 插件加载失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("\n");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.StackTrace);
			}
			log3.LogError(bepInExErrorLogInterpolatedStringHandler);
			throw;
		}
	}
}
