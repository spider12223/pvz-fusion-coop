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

namespace ChaosDoom.BepInEx;

[BepInPlugin("inf75.chaosdoom", "ChaosDoom", "1.0")]
public class Core : BasePlugin
{
	public static AssetBundle assetBundle;

	public static AudioClip skillMusicClip;

	public static bool EnableCustomSkillMusic = true;

	public static int BuffNegativeWorldId = -1;

	public const string BuffNegativeWorldText = "负世：可以为全场植物承伤。";

	public static int BuffDarkSwordId = -1;

	public const string BuffDarkSwordText = "至黑之剑：盗火毁灭菇造成的「衰竭」伤害x3";

	public const int CHAOS_DOOM_ID = 1733;

	public const int THEFT_FIRE_DOOM_ID = 1734;

	public const float EXHAUSTION_HEAL_PERCENT = 0.2f;

	public const int EXHAUSTION_MAX_LAYERS = 20;

	public const int MARIGOLD_ID = 31;

	public const int DOOM_SHROOM_ID = 8;

	public const int SUPER_MACHINE_BUCKET_TYPE = 8;

	public override void Load()
	{
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<ChaosDoomComponent>();
		ClassInjector.RegisterTypeInIl2Cpp<TheftFireDoomComponent>();
		RegisterTravelBuffs();
		Core.assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "chaosdoom" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (Core.assetBundle == null)
		{
			Console.WriteLine("[ChaosDoom] 资源包 chaosdoom 加载失败，本插件将只注册词条，不加载植物、音频和特效，以避免影响其他插件资源。");
			return;
		}
		if (EnableCustomSkillMusic)
		{
			try
			{
				skillMusicClip = Core.assetBundle.GetAsset<AudioClip>("SkillMusic");
				if (skillMusicClip != null)
				{
					Log.LogInfo("[ChaosDoom] 自定义技能音效加载成功");
					if (!skillMusicClip.LoadAudioData())
					{
						Log.LogWarning("[ChaosDoom] SkillMusic 音频数据加载失败，FMOD 可能找不到文件");
					}
				}
				else
				{
					Log.LogWarning("[ChaosDoom] 警告：未找到自定义技能音效 SkillMusic，将使用默认音效");
					skillMusicClip = null;
				}
			}
			catch (Exception ex)
			{
				ManualLogSource log = Log;
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(33, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[ChaosDoom] 加载自定义技能音效失败: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("，将使用默认音效");
				}
				log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				skillMusicClip = null;
			}
		}
		else
		{
			skillMusicClip = null;
		}
		CustomCore.RegisterCustomPlant<GoldDoom, ChaosDoomComponent>(1733, Core.assetBundle.GetAsset<GameObject>("ChaosDoomPrefab"), Core.assetBundle.GetAsset<GameObject>("ChaosDoomPreview"), new List<(int, int)>
		{
			(1252, 1214),
			(1214, 1252)
		}, 0f, 0f, 0, 32000, 0f, 1000);
		if (!CustomCore.TypeMgrExtra.IsNut.Contains((PlantType)1733))
		{
			CustomCore.TypeMgrExtra.IsNut.Add((PlantType)1733);
		}
		CustomCore.RegisterSuperSkill(1733, (Plant _) => 12000, (Plant plant) =>
		{
			ChaosDoomComponent component = ((Component)(object)plant).GetComponent<ChaosDoomComponent>();
			if (component != null)
			{
				component.ActivateSuperSkill();
			}
		});
		CustomCore.AddPlantAlmanacStrings(1733, "卡厄斯毁灭菇", "融合配方：金毁灭菇+ 超时空毁灭菇\n\n<color=#3D1400>作者：</color><color=red>梧萱梦汐X、方染Fran、NVAT</color>\n\n<color=#3D1400>韧性：</color><color=red>32000</color>\n<color=#3D1400>特点：</color>\n<color=red>免疫碾压并击退和黑将军啃咬转换</color>\n<color=red>限伤12</color>\n<color=red>受到伤害的20秒内计算僵尸对其造成的伤害（限伤前），之后立即对全屏造成一次1800+僵尸造成的伤害（限伤前）×（敌方造成伤害次数除以100）的毁灭菇灰烬伤害并回复至满血状态</color>\n\n<color=#3D1400>大招：</color>\n<color=red>消耗12000金币获得一颗火种。</color>\n<color=red>释放技能造成全屏灰烬伤害，有10秒冷却。</color>\n<color=red>伤害根据火种次数递增：</color>\n<color=red>1-3次6点，</color>\n<color=red>4-6次28点，</color>\n<color=red>7-9次496点，</color>\n<color=red>10-12次8128点，</color>\n<color=red>第13次33550336伤害。</color>\n<color=red>第13次后重置为第一次，火种变为0。</color>\n\n<color=#3D1400>词条：</color>\n<color=yellow>负世：可以为全场植物承伤。</color>");
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "theftfiredoom" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			Log.LogError("[ChaosDoom] 资源包 theftfiredoom 加载失败");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("TheftFireDoomPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("TheftFireDoomPreview");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[ChaosDoom] 无法从theftfiredoom assetbundle中读取TheftFireDoomPrefab或TheftFireDoomPreview");
			return;
		}
		CustomCore.RegisterCustomPlant<GoldDoom, TheftFireDoomComponent>(1734, asset, asset2, new List<(int, int)>(), 0f, 0f, 0, 32000, 0f, 1000);
		CustomCore.AddFusion(1733, 1734, 31);
		CustomCore.AddFusion(1733, 31, 1734);
		if (!CustomCore.TypeMgrExtra.IsNut.Contains((PlantType)1734))
		{
			CustomCore.TypeMgrExtra.IsNut.Add((PlantType)1734);
		}
		CustomCore.CustomPlantClicks[(PlantType)1734] = (Plant plant) =>
		{
			TheftFireDoomComponent component = ((Component)(object)plant).GetComponent<TheftFireDoomComponent>();
			if (component != null)
			{
				component.BuySeed();
			}
		};
		ManualLogSource log2 = Log;
		bool isEnabled2 = true;
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(31, 0, ref isEnabled2);
		if (isEnabled2)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[ChaosDoom] 已注册盗火毁灭菇点击事件：花钱增加火种");
		}
		log2.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)1733, (BucketType)8, (PlantType)1734);
		LogSwitch("卡厄斯毁灭菇", 1733, 8, "盗火毁灭菇", 1734, "铁头（兼容保留）");
		CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)1734, (BucketType)8, (PlantType)1733);
		LogSwitch("盗火毁灭菇", 1734, 8, "卡厄斯毁灭菇", 1733, "铁头（兼容保留）");
		CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)1734, (BucketType)11, (PlantType)1733);
		LogSwitch("盗火毁灭菇", 1734, 11, "卡厄斯毁灭菇", 1733, "超时空碎片");
		CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)1733, (BucketType)1, (PlantType)1734);
		LogSwitch("卡厄斯毁灭菇", 1733, 1, "盗火毁灭菇", 1734, "毁灭菇");
		CustomCore.AddPlantAlmanacStrings(1734, "盗火毁灭菇", "卡厄斯毁灭菇亚种\n\n<color=#3D1400>作者：</color><color=red>梧萱梦汐X、方染Fran</color>\n\n<color=#3D1400>韧性：</color><color=red>32000</color>\n<color=#3D1400>配方：</color><color=red>卡厄斯毁灭菇+毁灭菇→盗火毁灭菇</color>\n<color=#3D1400>特点：</color>\n<color=red>限伤12</color>\n<color=red>免疫碾压并击退和黑将军啃咬转换</color>\n<color=red>每3秒为自身叠加一颗火种，升火种时对以自身为中心范围内僵尸造成火种数×1000的范围灰烬伤害</color>\n<color=red>每拥有一颗火种，则自身造成伤害时附带1800×火种数的伤害并附带相当于火种数量的层数的「衰竭」</color>\n<color=red>「衰竭」：灰色特效，每秒造成真实伤害，初始伤害为层数×500，之后每次递减一半，伤害小于1时移除该效果，自身回复最大生命值20%血量，上限20层</color>\n<color=red>火种数量最大12，达到12后再次获得火种则回到1重新轮回</color>\n<color=red>拥有12颗火种时再次获得火种则在接下来30秒内不再推进僵尸旗帜波次并对在场的僵尸造成33550336÷3000的真实伤害（不添加颜色特效）并重置火种数量为0</color>\n\n<color=#3D1400>点击功能：</color>\n<color=red>点击植物消耗12000金币增加一颗火种（火种数未达上限时）</color>\n\n<color=#3D1400>词条：</color>\n<color=yellow>至黑之剑：盗火毁灭菇造成的「衰竭」初始伤害x3</color>");
	}

	private static void LogSwitch(string fromName, int fromId, int bucketType, string toName, int toId, string bucketName)
	{
		Console.WriteLine("[ChaosDoom] 已注册切换：" + fromName + "(" + fromId + ") + " + bucketName + "(BucketType:" + bucketType + ") -> " + toName + "(" + toId + ")");
	}

	private void RegisterTravelBuffs()
	{
		try
		{
			BuffNegativeWorldId = CustomCore.RegisterCustomBuff("负世：可以为全场植物承伤。", (BuffType)1, () => true, 0, (PlantType)1733, 1, 0);
			Console.WriteLine($"[ChaosDoom] 词条注册完成：负世 ID={BuffNegativeWorldId}");
			BuffDarkSwordId = CustomCore.RegisterCustomBuff("至黑之剑：盗火毁灭菇造成的「衰竭」伤害x3", (BuffType)1, () => true, 0, (PlantType)1734, 1, 0);
			Console.WriteLine($"[ChaosDoom] 词条注册完成：至黑之剑 ID={BuffDarkSwordId}");
		}
		catch (Exception ex)
		{
			Console.WriteLine("[ChaosDoom] 注册旅行词条失败：" + ex.Message);
		}
	}
}
