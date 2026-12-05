using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Text;
using BepInEx;
using CustomizeLib.MelonLoader;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace PuffUltimateChomper.BepInEx;

[BepInPlugin("salmon.puffultimatechomper", "PuffUltimateChomper", "1.0")]
public class Core : CorePlugin
{
	public override void OnStart()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		Console.OutputEncoding = Encoding.UTF8;
		HarmonyLib.Harmony.CreateAndPatchAll(Tools.GetAssembly(), (string)null);
		ClassInjector.RegisterTypeInIl2Cpp<PuffUltimateChomper>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(Tools.GetAssembly(), "puffultimatechomper");
		CustomCore.RegisterCustomPlant<UltimateChomper, PuffUltimateChomper>(((ID)(PuffUltimateChomper.PlantID)), Extensions.GetAsset<GameObject>(assetBundle, "PuffUltimateChomperPrefab"), Extensions.GetAsset<GameObject>(assetBundle, "PuffUltimateChomperPreview"), new List<(int, int)> { (6, 903) }, 1.75f, 0f, 1000, 6000, 7.5f, 400);
		CustomCore.TypeMgrExtra.IsNut.Add(((ID)(PuffUltimateChomper.PlantID)));
		CustomCore.TypeMgrExtra.IsPuff.Add(((ID)(PuffUltimateChomper.PlantID)));
		CustomCore.AddPlantAlmanacStrings(((ID)(PuffUltimateChomper.PlantID)), "究极小樱桃战神", "攻防一体，成群结队的迷你樱桃战神\n\n<color=#3D1400>贴图作者：@屑红leong、@林秋-AutumnLin</color>\n<color=#3D1400>融合配方：</color><color=red>小喷菇（底座）+究极樱桃战神</color>\n<color=#3D1400>韧性：</color><color=red>6000，限伤1/3韧性</color>\n<color=#3D1400>伤害：</color><color=red>1000/1.75秒</color>\n<color=#3D1400>特性：</color><color=red>低矮，可密植</color>\n<color=#3D1400>特点：</color><color=red>①免疫碾压并击退\n②血量最高为4倍韧性，超过韧性的血量以（10%韧性/1秒）的速率流失\n③免疫樱桃爆炸\n④啃咬前方1格内所有僵尸，附加僵尸韧性的（1.5+0.2x吞噬层数）%的伤害，之后回复等于造成伤害的血量，吐出200的迷你爆炸樱桃\n⑤吞噬能吞噬非领袖僵尸和巨型僵尸并恢复4倍韧性血量，获得1点吞噬层数，该效果触发后，需要消化40秒\n⑦不死机制：收到致命伤害时触发，5秒内血量最多因受伤而降为1，该效果有10秒冷却，出场时进入冷却</color>\n<color=#3D1400>词条1：</color><color=red>嗜血如命：回复量x3</color>\n<color=#3D1400>词条2：</color><color=red>极速吞噬：吞食消化时间变为15秒</color>\n<color=#3D1400>连携词条:</color><color=red>我是传奇：究极樱桃战神（或其亚种）和究极黑曜石（或其亚种）同时在场时：究极小樱桃战神血量无上限</color>\n\n<color=#3D1400>“樱桃！菠萝苹果！”究极小樱桃战神说话咿咿呀呀，充满着童心。因为他独特的表达方式，植物们只能从特定动作来猜测它表达的意思，他看到自己喜欢的东西就会开心的说“橘子！橘子！”，考试出成绩他也会举着卷子说“葡萄！葡萄！”，或许是在说自己聪明吧～</color>");
		TypeMgr.UncrashablePlants.Add(((ID)(PuffUltimateChomper.PlantID)));
	}
}
