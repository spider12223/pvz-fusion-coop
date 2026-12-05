using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using CustomizeLib.MelonLoader;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace TallHypnoNut;

[BepInPlugin("TallHypnoNut", "TallHypnoNut", "1.0.0")]
public class Core : BasePlugin
{
	public static int Buff1 { get; set; }

	public static int Buff2 { get; set; }

	public static int Buff3 { get; set; }

	public override void Load()
	{
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_038e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
		Console.OutputEncoding = Encoding.UTF8;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly(), (string)null);
		ClassInjector.RegisterTypeInIl2Cpp<TallHypnoNut>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "tallhypnonuts");
		CustomCore.RegisterCustomPlant<HypnoNut, TallHypnoNut>(TallHypnoNut.PlantID, Extensions.GetAsset<GameObject>(assetBundle, "TallHypnoNutsPrefab"), Extensions.GetAsset<GameObject>(assetBundle, "TallHypnoNutsPreview"), new List<(int, int)>
		{
			(1147, 1157),
			(1157, 1147)
		}, 0f, 1f, 0, 8000, 20f, 300);
		CustomCore.TypeMgrExtra.IsTallNut.Add((PlantType)TallHypnoNut.PlantID);
		CustomCore.RegisterSuperSkill(-2029, (Func<Plant, int>)((Plant plant) => 100 * TallHypnoNut.i()), (Action<Plant>)TallHypnoNut.summonGold, 1000);
		CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)TallHypnoNut.PlantID, (BucketType)2, (Action<Plant>)TallHypnoNut.summonJack);
		CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)TallHypnoNut.PlantID, (BucketType)1, (Action<Plant>)TallHypnoNut.summonStriker);
		CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)TallHypnoNut.PlantID, (BucketType)4, (Action<Plant>)TallHypnoNut.summonBowling);
		CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)TallHypnoNut.PlantID, (BucketType)5, (Action<Plant>)TallHypnoNut.summonSpider);
		CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)TallHypnoNut.PlantID, (BucketType)10, (Action<Plant>)TallHypnoNut.summonGramps);
		CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)TallHypnoNut.PlantID, (BucketType)0, (Action<Plant>)TallHypnoNut.summonTrident);
		CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)TallHypnoNut.PlantID, (BucketType)7, (Action<Plant>)TallHypnoNut.summonHypnodancer);
		CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)TallHypnoNut.PlantID, (BucketType)3, (Action<Plant>)TallHypnoNut.summonHorse);
		CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)TallHypnoNut.PlantID, (BucketType)6, (Action<Plant>)TallHypnoNut.summonRider);
		CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)TallHypnoNut.PlantID, (BucketType)8, (Action<Plant>)TallHypnoNut.summonAbyssal);
		CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)TallHypnoNut.PlantID, (BucketType)9, (Action<Plant>)TallHypnoNut.summonKing);
		CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)TallHypnoNut.PlantID, (BucketType)11, (Action<Plant>)TallHypnoNut.summonSnow);
		CustomCore.RegisterCustomClickCardOnPlantEvent((PlantType)TallHypnoNut.PlantID, (PlantType)224, (Action<Plant>)TallHypnoNut.summonTrident, (Func<Plant, bool>)null, default(CustomClickCardOnPlant));
		CustomCore.RegisterCustomClickCardOnPlantEvent((PlantType)TallHypnoNut.PlantID, (PlantType)225, (Action<Plant>)TallHypnoNut.summonStriker, (Func<Plant, bool>)null, default(CustomClickCardOnPlant));
		CustomCore.RegisterCustomClickCardOnPlantEvent((PlantType)TallHypnoNut.PlantID, (PlantType)212, (Action<Plant>)TallHypnoNut.summonJack, (Func<Plant, bool>)null, default(CustomClickCardOnPlant));
		CustomCore.RegisterCustomClickCardOnPlantEvent((PlantType)TallHypnoNut.PlantID, (PlantType)213, (Action<Plant>)TallHypnoNut.summonHorse, (Func<Plant, bool>)null, default(CustomClickCardOnPlant));
		CustomCore.RegisterCustomClickCardOnPlantEvent((PlantType)TallHypnoNut.PlantID, (PlantType)214, (Action<Plant>)TallHypnoNut.summonSnow, (Func<Plant, bool>)null, default(CustomClickCardOnPlant));
		CustomCore.RegisterCustomClickCardOnPlantEvent((PlantType)TallHypnoNut.PlantID, (PlantType)215, (Action<Plant>)TallHypnoNut.summonBowling, (Func<Plant, bool>)null, default(CustomClickCardOnPlant));
		CustomCore.RegisterCustomClickCardOnPlantEvent((PlantType)TallHypnoNut.PlantID, (PlantType)216, (Action<Plant>)TallHypnoNut.summonSpider, (Func<Plant, bool>)null, default(CustomClickCardOnPlant));
		Buff1 = CustomCore.RegisterCustomBuff("绝对魅惑：魅惑啃咬者概率提升至100%", (BuffType)1, (Func<bool>)(() => true), 5000, (PlantType)TallHypnoNut.PlantID, 1, default(BuffBgType));
		Buff2 = CustomCore.RegisterCustomBuff("加钱居士：大招改为花费(100×(非魅惑)僵尸数量)钱币(释放要求:钱币>=1000),魅惑场上所有可魅惑的僵尸", (BuffType)1, (Func<bool>)(() => true), 5000, (PlantType)TallHypnoNut.PlantID, 1, default(BuffBgType));
		Buff3 = CustomCore.RegisterCustomBuff("召唤大师：专属技能召唤究极僵尸(即千分之四概率僵尸)概率提升至100%", (BuffType)1, (Func<bool>)(() => true), 5000, (PlantType)TallHypnoNut.PlantID, 1, default(BuffBgType));
		CustomCore.AddPlantAlmanacStrings(TallHypnoNut.PlantID, "魅惑高坚果(" + TallHypnoNut.PlantID + ")", "高坚果？魅惑神力！！！。\n\n<color=#3D1400>作者:</color><color=red>慕容孤晴</color>\n<color=#3D1400>使用条件:</color><color=red>旅行模式购买配方/二创植物列表选取可无视前一条件直接种植</color>\n<color=#3D1400>融合配方:</color><color=red>魅惑坚果+魅惑磁力菇</color>\n<color=#3D1400>韧性:</color><color=red>8000</color>\n<color=#3D1400>特点:</color><color=red>有4%概率魅惑啃咬者，每45秒原地召唤一个魅惑盲盒僵尸，无法被搭梯/跳过。</color>\n<color=#3D1400>大招:</color><color=red>消耗5000金钱，冷却2秒。回复1倍韧性血量，召唤一个魅惑机械鸡小鬼快艇对路径上僵尸造成帧伤(20/帧)。(存在词条“加钱居士”时失效并更改为词条效果 )</color>\n<color=#3D1400>专属技能:</color><color=red>给予不同的铁器以生成不同的魅惑僵尸。(友情提示：部分魅惑僵尸可能会出现内鬼行为，请注意及时用手套移走或消灭哦~)</color>\n<color=blue>铁桶:</color><color=red>铁桶僵尸/铁桶气球僵尸/铁坚果僵尸/铁豌豆射手僵尸/武装铁豌豆射手僵尸/铁豌豆气球僵尸/雷鸣冲锋舰艇僵尸(千分之四概率)。</color>\n<color=blue>橄榄头盔:</color><color=red>橄榄球僵尸/旗帜橄榄球队长/橄榄高坚果僵尸/黑橄榄高坚果僵尸/黑橄榄僵尸/黑橄榄队长/黑橄榄副将/究极黑橄榄将军(千分之四概率)。</color>\n<color=blue>玩偶匣:</color><color=red>玩偶匣僵尸/小丑王僵尸/小丑跳跳王/小丑爆破王/玩偶匣跳跳僵尸/玩偶匣跳跳王/惊魂玩偶匣跳跳王/究极玩偶匣皇后(千分之四概率)。</color>\n<color=blue>矿镐:</color><color=red>矿工僵尸/矿镐僵尸/魅惑辣椒矿工僵尸/下届合金矿镐僵尸/下届合金钻僵尸/武装下届合金钻僵尸/究极黑橄榄大帅(千分之四概率)。</color>\n<color=blue>机械保龄球碎片:</color><color=red>机械保龄球僵尸/究极机械保龄球(千分之四概率)。</color>\n<color=blue>超级机械保龄球碎片:</color><color=red>超级机械保龄球/究极鱼型裂空机甲(千分之四概率)。</color>\n<color=blue>跳杆:</color><color=red>跳跳僵尸/瓜跳僵尸/小丑跳跳王/玩偶匣跳跳僵尸/玩偶匣跳跳王/惊魂玩偶匣跳跳王/黑橄榄尸骑士(千分之四概率)。</color>\n<color=blue>扶梯:</color><color=red>扶梯僵尸/咒梯僵尸/究极舞台巡演车(千分之四概率)。</color>\n<color=blue>机械巨人头部:</color><color=red>机械伽刚特尔/究极黑曜石巨人(千分之四概率)。</color>\n<color=blue>红眼机械巨人头部:</color><color=red>红眼机械伽刚特尔/究极小鬼国王(千分之四概率)。</color>\n<color=blue>铁门:</color><color=red>铁门僵尸/雪盾僵尸/武装铁豌豆射手僵尸/究极Z教授(千分之四概率)。</color>\n<color=blue>超时空碎片:</color><color=red>超时空豌豆射手僵尸/究极雪原女皇(千分之四概率)。</color>\n<color=#3D1400>词条1:</color><color=red>绝对魅惑：魅惑啃咬者概率提升至100%</color>\n<color=#3D1400>词条2:</color><color=red>加钱居士：大招改为花费(100×(非魅惑)僵尸数量)钱币(释放要求:钱币>=1000),魅惑场上所有可魅惑的僵尸</color>\n<color=#3D1400>词条3:</color><color=red>召唤大师：专属技能召唤究极僵尸(即千分之四概率僵尸)概率提升至100%</color>\n\n<color=#3D1400>这别被它高冷的外表骗了。当夜幕降临时，这株会“变魔术”的高坚果，可是能把废铁场变成僵尸战场的“魅惑公爵”呢～</color>\n");
	}
}
