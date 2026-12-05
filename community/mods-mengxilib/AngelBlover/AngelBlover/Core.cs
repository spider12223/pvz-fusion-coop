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

namespace AngelBlover;

[BepInPlugin("angelblover", "AngelBlover", "1.0")]
public class Core : BasePlugin
{
	public const int PlantID = 2014;

	public static int TravelBuffHolyFlashId = -1;

	public static int TravelBuffAngelJudgementId = -1;

	public override void Load()
	{
		new HarmonyLib.Harmony("angelblover").PatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<AngelBloverComponent>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "angelblover" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		CustomCore.RegisterCustomPlant<SeaBlover, AngelBloverComponent>(2014, assetBundle.GetAsset<GameObject>("AngelBloverPrefab"), assetBundle.GetAsset<GameObject>("AngelBloverPreview"), new List<(int, int)>
		{
			(1086, 1154),
			(1154, 1086)
		}, 0f, 0f, 300, 300, 0f, 250);
		if (!CustomCore.TypeMgrExtra.IsMagnetPlants.Contains((PlantType)2014))
		{
			CustomCore.TypeMgrExtra.IsMagnetPlants.Add((PlantType)2014);
		}
		if (!CustomCore.TypeMgrExtra.IsWaterPlant.Contains((PlantType)2014))
		{
			CustomCore.TypeMgrExtra.IsWaterPlant.Add((PlantType)2014);
		}
		string text = "究极炽天使海蘑菇\n\n";
		text += "<color=#3D1400>作者：</color><color=#FF0000>梧萱梦汐X、文枭S、橙源是咸鱼、</color>\n";
		text += "<color=#3D1400>韧性：</color><color=red>300</color>\n";
		text += "<color=#3D1400>消耗：</color><color=red>250</color>\n\n";
		text += "<color=#3D1400>特点：</color><color=red>水上植物；种植时将全场所有僵尸的铁器转化为阳光，同时将本列全部僵尸（包括领袖类）推至地图最右侧，初始每60秒自动释放此技能，随后每30秒成长一阶段（最高三阶段），每成长一次释放间隔缩短15秒。</color>\n";
		text += "<color=#3D1400>特性：</color><color=red>场上存在植物时场上的僵尸死亡会有50%概率掉落随机铁器</color>\n";
		text += "<color=#3D1400>融合配方：</color><color=red>三叶海蘑菇+阳光磁力菇</color>\n\n";
		text += "<color=#3D1400>词条（圣光闪烁）：</color><color=red>释放技能时对场上血量最高的僵尸造成2000*转换防具数量的伤害</color>\n";
		text += "<color=#3D1400>词条（天使审判）：</color><color=red>阳光大于15000时，在释放技能的同时消耗10%的阳光对全场僵尸造成20%最大生命值上限的伤害</color>\n\n";
		text += "<color=#3D1400>据说传说中的炽天使满身都是眼睛，吓人的很！“……你说什么？”当然！除了她！</color>\n";
		CustomCore.AddPlantAlmanacStrings(2014, $"究极炽天使海蘑菇({2014})", text);
		RegisterTravelBuffs();
	}

	private void RegisterTravelBuffs()
	{
		try
		{
			TravelBuffHolyFlashId = CustomCore.RegisterCustomBuff("圣光闪烁：释放技能时对场上血量最高的僵尸造成2000*转换防具数量的伤害", (BuffType)1, () => true, 0, (PlantType)2014, 1, 0);
			TravelBuffAngelJudgementId = CustomCore.RegisterCustomBuff("天使审判：阳光大于15000时，在释放技能的同时消耗10%的阳光对全场僵尸造成20%最大生命值上限的伤害", (BuffType)1, () => true, 0, (PlantType)2014, 1, 0);
		}
		catch (Exception ex)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(23, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[AngelBlover] 注册旅行词条失败：");
				bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
		}
	}
}
