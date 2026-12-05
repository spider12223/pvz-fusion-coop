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

namespace SuperHypnoObsidianWallNut.BepInEx;

[BepInPlugin("inf75.superhypnoobsidianwallnut", "SuperHypnoObsidianWallNut", "1.0")]
public class Core : BasePlugin
{
	private const int PLANT_ID = 1600;

	private const int PLANT_TOUGHNESS = 36000;

	private const float PLANT_COOLDOWN = 7.5f;

	private const int PLANT_SUN_COST = 200;

	private const float ATTACK_INTERVAL = 0f;

	private const float PRODUCE_INTERVAL = 0f;

	private const int ATTACK_DAMAGE = 0;

	public override void Load()
	{
		try
		{
			HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
			ClassInjector.RegisterTypeInIl2Cpp<SuperHypnoObsidianWallNut>();
			AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "superhypnoobsidianwallnut" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
			if (assetBundle == null)
			{
				Log.LogError("[错误] AssetBundle 加载失败，请检查资源包名称和路径！");
				return;
			}
			GameObject asset = assetBundle.GetAsset<GameObject>("SuperHypnoObsidianWallNutPrefab");
			GameObject asset2 = assetBundle.GetAsset<GameObject>("SuperHypnoObsidianWallNutPreview");
			if (asset == null)
			{
				Log.LogError("[错误] SuperHypnoObsidianWallNutPrefab 加载失败，请检查资源包内容和名字！");
				return;
			}
			if (asset2 == null)
			{
				Log.LogError("[错误] SuperHypnoObsidianWallNutPreview 加载失败，请检查资源包内容和名字！");
				return;
			}
			Log.LogInfo("[信息] 成功加载预制体和预览图");
			CustomCore.RegisterCustomPlant<ObsidianWallNut, SuperHypnoObsidianWallNut>(1600, asset, asset2, new List<(int, int)>
			{
				(928, 931),
				(931, 928)
			}, 0f, 0f, 0, 36000, 7.5f, 200);
			CustomCore.CustomPlantClicks[(PlantType)1600] = SuperHypnoObsidianWallNut.OnClick;
			CustomCore.TypeMgrExtra.IsNut.Add((PlantType)1600);
			string name = $"幻灭玄钢坚果({1600})";
			string description = "幻灭玄钢坚果，结合了魅惑和防御的强大坚果。\n\n<color=#3D1400>作者:</color><color=red>梧萱梦汐X，灵镰-灭</color>\n<color=#3D1400>韧性:</color><color=red>36000</color>\n<color=#3D1400>限伤:</color><color=red>200</color>\n<color=#3D1400>阳光消耗:</color><color=red>200</color>\n<color=#3D1400>冷却时间:</color><color=red>7.5秒</color>\n<color=#3D1400>融合配方:</color><color=red>幻灭菇+玄钢坚果</color>\n<color=#3D1400>特点:</color><color=red>可扎爆轮胎每次血量扣除200释放一次毁灭菇爆炸，有20%的概率会魅惑僵尸，有10%概率将僵尸魅惑成毁灭魅惑僵尸，每扎爆一次轮胎获取10/20能量（随机），点击向前方释放一格内的毁灭菇爆炸，僵尸啃咬时会反伤本次损失血量，每破损一次（丢失1/3血量）在本格释放4次幻灭菇爆炸</color>\n\n其实\"幻灭菇\"每次\"爆炸\"完后并没有消失每次爆炸他都会被重新传送到一个地方但是这次\"传送\"却好像传送到了一个神秘的地方那里是一片\"泳池\"他从来没有见过那个地方那里的光将他的\"眼睛刺得睁不开\"但是这时远处突然飞来了一个紫色的东西等他在次\"睁开眼\"后却发现自己变成了一个像是\"海胆\"一样的\"坚果\"从此以后每次一有人来欺负他他就会跟他\"爆\"了！！！！";
			CustomCore.AddPlantAlmanacStrings(1600, name, description);
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(40, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("SuperHypnoObsidianWallNut: 插件加载完成，植物ID: ");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(1600);
			}
			log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		}
		catch (Exception ex)
		{
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(36, 2, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("SuperHypnoObsidianWallNut: 插件加载失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("\n");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.StackTrace);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler);
			throw;
		}
	}
}
