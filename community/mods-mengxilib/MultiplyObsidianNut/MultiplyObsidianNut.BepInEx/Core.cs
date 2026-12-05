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

namespace MultiplyObsidianNut.BepInEx;

[BepInPlugin("inf75.multiplyobsidiannut", "MultiplyObsidianNut", "1.0")]
public class Core : BasePlugin
{
	private const int OBSIDIAN_NUT_PLANT_ID = 913;

	private const int PLANT_TOUGHNESS = 96000;

	private const float PLANT_COOLDOWN = 20f;

	private const int PLANT_SUN_COST = 9999;

	public override void Load()
	{
		try
		{
			HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
			ClassInjector.RegisterTypeInIl2Cpp<MultiplyObsidianNut>();
			AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "multiplyobsidiannut" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
			if (assetBundle == null)
			{
				Log.LogError("[错误] AssetBundle 加载失败，请检查资源包名称和路径！");
				return;
			}
			GameObject asset = assetBundle.GetAsset<GameObject>("MultiplyObsidianNutPrefab");
			GameObject asset2 = assetBundle.GetAsset<GameObject>("MultiplyObsidianNutPreview");
			if (asset == null)
			{
				Log.LogError("[错误] MultiplyObsidianNutPrefab 加载失败，请检查资源包内容和名字！");
				return;
			}
			if (asset2 == null)
			{
				Log.LogError("[错误] MultiplyObsidianNutPreview 加载失败，请检查资源包内容和名字！");
				return;
			}
			Log.LogInfo("[信息] 成功加载预制体和预览图");
			CustomCore.RegisterCustomPlant<Plant, MultiplyObsidianNut>(MultiplyObsidianNut.PlantID, asset, asset2, new List<(int, int)>(), 1f, 0f, 1000000, 96000, 20f, 9999);
			CustomCore.AddFusion(MultiplyObsidianNut.PlantID, 913, 913);
			CustomCore.TypeMgrExtra.IsTallNut.Add((PlantType)MultiplyObsidianNut.PlantID);
			RegisterTravelBuffs();
			string name = $"终极黑曜石高坚果({MultiplyObsidianNut.PlantID})";
			string description = "终极黑曜石高坚果，坚不可摧的防御壁垒。\n\n<color=#3D1400>作者：梧萱梦汐X、淦时队の猪猪</color>\n<color=#3D1400>韧性:</color><color=red>96000</color>\n<color=#3D1400>攻击力:</color><color=red>1000000</color>\n<color=#3D1400>攻击间隔:</color><color=red>1秒</color>\n<color=#3D1400>基础特性:</color><color=red>免疫碾压，免疫矿工挖掘，为全场植物承伤，为全场植物提供防碾压，每次受到伤害限伤1，每秒回血10点，每1秒对本格位置僵尸造成100万点伤害，高坚果特性防止搭梯，为全场植物提供免疫诅咒，免疫黑将军啃咬转换</color>\n<color=#3D1400>融合配方:</color><color=red>究极黑曜石高坚果（913）+ 究极黑曜石高坚果（913）</color>\n\n<color=green>【基础形态】</color>\n无词条状态下的终极黑曜石高坚果，拥有超高的血量和特殊的防御机制。免疫碾压和矿工挖掘，为全场植物承伤和提供防碾压，每次受到的伤害都只能造成1点伤害，并且每秒自动恢复10点血量。不仅如此，它还能主动攻击本格位置的僵尸，每1秒造成100万点伤害。作为高坚果，它不会被僵尸搭梯，为全场植物提供免疫诅咒效果，免疫黑将军的啃咬转换，配合强大的生存能力和保护能力，让它成为战场上的全能守护神。\n\n<color=green>【词条效果】</color>\n\n<color=blue>词条1 - 生生不息:</color><color=red>每秒额外恢复500点血量。配合基础特性，总共每秒回血10点加上每秒回血500点，续航能力大幅提升。</color>\n\n<color=blue>词条2 - 挖掘免疫:</color><color=red>为全场植物提供免疫矿工挖掘功能。当终极黑曜石高坚果在场时，所有植物都不会被矿工挖掘。</color>\n\n<color=blue>词条3 - 撑杆传送:</color><color=red>所有撑杆僵尸跳跃时传送到植物前方9格。当此词条激活时，任何撑杆僵尸尝试跳跃都会被强制传送到前方植物前方9格位置，让它们远离植物防线。</color>\n\n<color=#3D1400>这是究极黑曜石高坚果的终极形态，超越一切的防御力让它成为战场上不可撼动的存在。免疫碾压和矿工挖掘让它不会被大型僵尸压扁或挖掘，为全场植物承伤和提供防碾压让它成为真正的守护者，限伤机制让任何伤害都只能造成1点损失，持续的回血让它在战斗中屹立不倒。当它觉醒时，甚至连场上的其他植物也会受到它的庇护，成为坚不可摧的守护之墙。</color>";
			CustomCore.AddPlantAlmanacStrings(MultiplyObsidianNut.PlantID, name, description);
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(34, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("MultiplyObsidianNut: 插件加载完成，植物ID: ");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(MultiplyObsidianNut.PlantID);
			}
			log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		}
		catch (Exception ex)
		{
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(30, 2, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("MultiplyObsidianNut: 插件加载失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("\n");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.StackTrace);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler);
			throw;
		}
	}

	private void RegisterTravelBuffs()
	{
		try
		{
			if (MultiplyObsidianNut.Buff1 == -1)
			{
				MultiplyObsidianNut.Buff1 = CustomCore.RegisterCustomBuff("生生不息：终极黑曜石高坚果每秒额外恢复500点血量", (BuffType)1, () => (UnityEngine.Object)(object)Board.Instance != null && Board.Instance.ObjectExist<MultiplyObsidianNut>(), 0, (PlantType)MultiplyObsidianNut.PlantID, 1, 0);
			}
			if (MultiplyObsidianNut.Buff2 == -1)
			{
				MultiplyObsidianNut.Buff2 = CustomCore.RegisterCustomBuff("挖掘免疫：终极黑曜石高坚果为全场植物提供免疫矿工挖掘功能", (BuffType)1, () => (UnityEngine.Object)(object)Board.Instance != null && Board.Instance.ObjectExist<MultiplyObsidianNut>(), 0, (PlantType)MultiplyObsidianNut.PlantID, 1, 0);
			}
			if (MultiplyObsidianNut.Buff4 == -1)
			{
				MultiplyObsidianNut.Buff4 = CustomCore.RegisterCustomBuff("撑杆传送：所有撑杆僵尸跳跃时传送到植物前方9格", (BuffType)1, () => (UnityEngine.Object)(object)Board.Instance != null && Board.Instance.ObjectExist<MultiplyObsidianNut>(), 0, (PlantType)MultiplyObsidianNut.PlantID, 1, 0);
			}
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(60, 3, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("MultiplyObsidianNut: 旅行词条注册完成，Buff1=");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(MultiplyObsidianNut.Buff1);
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral(", Buff2=");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(MultiplyObsidianNut.Buff2);
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral(", Buff4=");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(MultiplyObsidianNut.Buff4);
			}
			log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		}
		catch (Exception ex)
		{
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(40, 2, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("MultiplyObsidianNut: 注册旅行词条失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("\n");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.StackTrace);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}
}
