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

namespace OlivionLunarCabbage.BepInEx;

[BepInPlugin("com.olivionlunarcabbage.bepinex", "OlivionLunarCabbage", "1.0.0")]
public class Core : BasePlugin
{
	public static Core Instance { get; private set; }

	public static int BuffId { get; private set; } = -1;

	public static int Buff1Id { get; private set; } = -1;

	public static int Buff2Id { get; private set; } = -1;

	public override void Load()
	{
		Instance = this;
		try
		{
			Log.LogInfo("OlivionLunarCabbage: 开始加载...");
			HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
			Log.LogInfo("OlivionLunarCabbage: Harmony补丁已应用");
			ClassInjector.RegisterTypeInIl2Cpp<OblivionLunarCabbageComponent>();
			Log.LogInfo("OlivionLunarCabbage: 植物组件已注册到Il2Cpp类型系统");
			LoadPlant();
			Log.LogInfo("OlivionLunarCabbage: 插件加载完成");
		}
		catch (Exception ex)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(29, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("OlivionLunarCabbage: 插件加载失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log.LogError(bepInExErrorLogInterpolatedStringHandler);
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(27, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("OlivionLunarCabbage: 错误详情: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}

	private static string SanitizeForExternalConfig(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return value;
		}
		return value.Replace("=", "＝").Replace("\n", " ").Replace("\t", " ")
			.Replace("\\", "＼")
			.Replace("\"", "”")
			.Replace("'", "’")
			.Replace("[", "【")
			.Replace("]", "】");
	}

	private void LoadPlant()
	{
		try
		{
			Log.LogInfo("OlivionLunarCabbage: 开始加载植物资源...");
			AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "oblivionlunarcabbage" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
			if (assetBundle == null)
			{
				Log.LogError("OlivionLunarCabbage: 无法加载AssetBundle");
				return;
			}
			Log.LogInfo("OlivionLunarCabbage: AssetBundle加载成功");
			CustomCore.RegisterCustomPlant<LunarCabbage, OblivionLunarCabbageComponent>(OblivionLunarCabbageComponent.PlantID, assetBundle.GetAsset<GameObject>("OblivionLunarCabbagePrefab"), assetBundle.GetAsset<GameObject>("OblivionLunarCabbagePreview"), new List<(int, int)>
			{
				(955, 949),
				(949, 955)
			}, 2f, 0f, 300, 300, 30f, 700);
			Log.LogInfo("OlivionLunarCabbage: 植物注册成功");
			CustomCore.RegisterSuperSkill(OblivionLunarCabbageComponent.PlantID, (Plant plant) => 4000, (Plant plant) =>
			{
				Core instance = Instance;
				if (instance != null)
				{
					ManualLogSource log5 = instance.Log;
					bool isEnabled5 = true;
					BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler2 = new BepInExInfoLogInterpolatedStringHandler(42, 0, ref isEnabled5);
					if (isEnabled5)
					{
						bepInExInfoLogInterpolatedStringHandler2.AppendLiteral("OblivionLunarCabbage: 大招Action被调用（通常不应该发生）");
					}
					log5.LogInfo(bepInExInfoLogInterpolatedStringHandler2);
				}
			});
			Buff1Id = BuffCompat.RegisterCustomBuff(SanitizeForExternalConfig("凛冬将至：【寒光月华】存在期间，所有冻结值积累×2(最终乘区)，所有僵尸的冻结时长翻倍"), (BuffType)1, () => Lawnf.GetPlantCount((PlantType)OblivionLunarCabbageComponent.PlantID, Board.Instance) > 0, 0, (PlantType)OblivionLunarCabbageComponent.PlantID, 1, BuffBgType.Day, (ZombieType)(-1), 418001, (PlantType)(-1), addProbability: false);
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(39, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("OlivionLunarCabbage: 词条1（凛冬将至）注册成功，ID: ");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(Buff1Id);
			}
			log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			Buff2Id = BuffCompat.RegisterCustomBuff(SanitizeForExternalConfig("寒月余烬：【寒光月华】存在期间，寒烬爆炸的伤害×9"), (BuffType)1, () => Lawnf.GetPlantCount((PlantType)OblivionLunarCabbageComponent.PlantID, Board.Instance) > 0, 0, (PlantType)OblivionLunarCabbageComponent.PlantID, 1, BuffBgType.Day, (ZombieType)(-1), 418002, (PlantType)(-1), addProbability: false);
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(39, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("OlivionLunarCabbage: 词条2（寒月余烬）注册成功，ID: ");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(Buff2Id);
			}
			log2.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			string description = "终极寒烬月神卷心菜(822)\n终极寒烬月神卷心菜，融合了月亮与寒冰的力量\n\n<color=#3D1400>韧性：</color><color=red>300</color>\n<color=#3D1400>融合配方：</color><color=red>究极月神卷心菜 + 究极路灯花</color>\n<color=#3D1400>伤害：</color><color=red>100×(光照等级+6)×5，每2秒发射5发</color>\n<color=#3D1400>特点：</color>\n<color=red>①子弹具有弹跳特点，每次命中僵尸都会造成伤害，为命中的目标赋予40点冻结值和2级寒冷状态，对冻结单位造成4倍伤害，弹跳3次后消失</color>\n<color=red>②每30秒一次，召唤月亮（寒光月华）</color>\n<color=#3D1400>寒光月华：</color>\n<color=red>特点1：月亮存在期间增加（场上终极寒烬月神卷心菜数量×10)的全屏光照等级，所有植物的光照等级×2(最终乘区)。每秒为全屏僵尸积累40冻结值并施加2级寒冷状态，造成200×(全屏光照等级)×场上终极寒烬月神卷心菜数量的伤害</color>\n<color=red>特点2：月亮存在期间再次召唤改为延长持续时间（刷新为15秒），存在时每秒为全场受伤植物恢复【100×场上终极寒烬月神卷心菜数量×(全屏光照等级+1)】的生命值</color>\n<color=#3D1400>词条：</color>\n<color=red>①凛冬将至：【寒光月华】存在期间，所有冻结值积累×2(最终乘区)，所有僵尸的冻结时长翻倍</color>\n<color=red>②寒月余烬：【寒光月华】存在期间，寒烬爆炸的伤害×9</color>\n<color=#3D1400>寒烬爆炸：</color>\n<color=red>月亮存在期间，所有僵尸死亡产生1次寒烬爆炸，为3×3范围内的僵尸施加100冻结值（受【凛冬将至】影响实际为200）并造成3600灰烬伤害（受【寒月余烬】影响实际为32400）</color>\n       <color=#3D1400>大招：</color><color=red>消耗4000金钱。向全场所有僵尸散射子弹（每个僵尸一颗，跨行飞行），并立即召唤【寒光月华】</color>\n<color=#3D1400>融合了月亮与寒冰的终极力量，拥有强大的战斗能力</color>\n\n<color=red>「毁灭还是救赎？这永远不是一个问题」。这是终极寒烬月神卷心菜经常挂在嘴边的话。作为一名高高在上的神，祂并不像祂的信徒认为的一样仁慈。祂不会强迫祂的信徒去信仰祂，也不会对那些所谓「离经叛道」的行为进行惩罚。祂只是珍视着自己所爱的和平，哪怕背负的名为「核」的诅咒也在所不惜，仅此而已。</color>\n\n<color=#3D1400>作者：</color><color=red>梧萱梦汐X、AQS_白鱼、无底水桶-XS、挥刀不事灰刀</color>";
			CustomCore.AddPlantAlmanacStrings(OblivionLunarCabbageComponent.PlantID, "终极寒烬月神卷心菜(822)", description);
			Log.LogInfo("OlivionLunarCabbage: 图鉴字符串添加成功");
		}
		catch (Exception ex)
		{
			ManualLogSource log3 = Log;
			bool isEnabled3 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(29, 1, ref isEnabled3);
			if (isEnabled3)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("OlivionLunarCabbage: 加载植物失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log3.LogError(bepInExErrorLogInterpolatedStringHandler);
			ManualLogSource log4 = Log;
			bool isEnabled4 = true;
			bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(27, 1, ref isEnabled4);
			if (isEnabled4)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("OlivionLunarCabbage: 错误详情: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex);
			}
			log4.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}
}
