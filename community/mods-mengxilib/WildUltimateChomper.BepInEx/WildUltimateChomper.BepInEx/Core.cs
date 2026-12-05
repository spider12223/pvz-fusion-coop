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

namespace WildUltimateChomper.BepInEx;

[BepInPlugin("inf75.giantcherrychomper", "GiantCherryChomper", "1.0")]
public class Core : BasePlugin
{
	private const int PLANT_ID = 5187;

	private const int PLANT_TOUGHNESS = 40000;

	private const float ATTACK_INTERVAL = 3f;

	private const int ATTACK_DAMAGE = 600;

	private const int MAX_HEALTH = 400000;

	private const float PLANT_COOLDOWN = 60f;

	private const int PLANT_SUN_COST = 1500;

	public override void Load()
	{
		try
		{
			HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
			ClassInjector.RegisterTypeInIl2Cpp<GiantCherryChomperComponent>();
			AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "wildultimatechomper" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
			if (assetBundle == null)
			{
				Log.LogError("[错误] AssetBundle 加载失败，请检查资源包名称和路径！");
				return;
			}
			GameObject asset = assetBundle.GetAsset<GameObject>("WildUltimateChomperPrefab");
			GameObject asset2 = assetBundle.GetAsset<GameObject>("WildUltimateChomperPreview");
			if (asset == null)
			{
				Log.LogError("[错误] WildUltimateChomperPrefab 加载失败，请检查资源包内容和名字！");
				return;
			}
			if (asset2 == null)
			{
				Log.LogError("[错误] WildUltimateChomperPreview 加载失败，请检查资源包内容和名字！");
				return;
			}
			Log.LogInfo("[信息] 成功加载预制体和预览图");
			asset.tag = "Plant";
			asset2.tag = "Preview";
			asset.transform.localScale = new Vector3(0.45f, 0.45f, 0.45f);
			asset2.transform.localScale = new Vector3(0.45f, 0.45f, 0.45f);
			CustomCore.RegisterCustomPlant<UltimateChomper, GiantCherryChomperComponent>(5187, asset, asset2, new List<(int, int)>
			{
				(1266, 903),
				(903, 1266)
			}, 3f, 0f, 600, 40000, 60f, 1500);
			CustomCore.AddFusion(5187, 1266, 903);
			CustomCore.AddFusion(5187, 903, 1266);
			CustomCore.TypeMgrExtra.IsTallNut.Add((PlantType)5187);
			CustomCore.TypeMgrExtra.IsNut.Add((PlantType)5187);
			CustomCore.TypeMgrExtra.DoubleBoxPlants.Add((PlantType)5187);
			CustomCore.TypeMgrExtra.IsFirePlant.Add((PlantType)5187);
			string name = $"巨型樱桃战神({5187})";
			string description = "结合了堡垒坚果防御和究极樱桃战神攻击的终极植物。\n\n<color=#3D1400>作者：</color><color=red>梧萱梦汐X、一只读报帝果</color>\n<color=#3D1400>基础韧性：</color><color=red>40000</color>\n<color=#3D1400>特点：</color><color=red>高大植物，免疫碾压并击退，免疫矿镐、诅咒、沉默、禁疗伤害。超过韧性的部分每秒损失1%韧性的血量（400点/秒）。受到樱桃爆炸时回血。受到诅咒伤害时阻断诅咒并将血量恢复至400000。限伤1/40倍韧性（1000）。</color>\n<color=#3D1400>血量限制：</color><color=red>限制血量为16W（160000）。受到诅咒时可以突破血量上限回到40W（400000）。</color>\n<color=#3D1400>攻击：</color><color=red>(600+当前血量/100)×4/3秒（每次攻击发射4个爆炸樱桃子弹，基础伤害600，附加当前血量/100的伤害，每3秒一次）。每40秒一次，对范围内每只僵尸造成啃咬，再吐出爆炸樱桃。啃咬附加僵尸韧性(3+0.5×吞噬层数）%的伤害，并恢复相同血量。啃咬可以吞噬僵尸，并回复5倍韧性血量（200000），同时获得一层吞噬层数。可以实施一次爆发输出（樱桃炸弹的伤害和当前血量挂钩）。</color>\n<color=#3D1400>吞噬CD：</color><color=red>3秒</color>\n<color=#3D1400>不死机制：</color><color=red>最低血量为1，永久不死。</color>\n<color=#3D1400>融合配方：</color><color=red>堡垒坚果(1266)+究极樱桃战神(903)</color>\n<color=#3D1400>限制：</color><color=red>禁止种植于最右格。</color>\n\n<color=#3D1400>巨型樱桃战神是融合了防御和攻击的终极植物，具有强大的生存能力和毁灭性的攻击力。</color>";
			CustomCore.AddPlantAlmanacStrings(5187, name, description);
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(16, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[巨型樱桃战神] 植物 ");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(5187);
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral(" 已注册");
			}
			log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		}
		catch (Exception ex)
		{
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(18, 2, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[巨型樱桃战神] 插件加载失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("\n");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.StackTrace);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler);
			throw;
		}
	}
}
