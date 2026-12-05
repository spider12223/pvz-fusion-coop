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

namespace UltimateWinterCabbagecannon.BepInEx;

[BepInPlugin("salmon.ultimatewintercabbagecannon", "UltimateWinterCabbagecannon", "1.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected I4, but got Unknown
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Expected I4, but got Unknown
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Expected I4, but got Unknown
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Expected I4, but got Unknown
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		Console.OutputEncoding = Encoding.UTF8;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly(), (string)null);
		ClassInjector.RegisterTypeInIl2Cpp<UltimateWinterCabbagecannon>();
		ClassInjector.RegisterTypeInIl2Cpp<SubCabbage>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(Tools.GetAssembly(), "ultimatewintercabbagecannon");
		CustomCore.RegisterCustomBullet<Bullet_cabbage>(UltimateWinterCabbagecannon.BulletID, Extensions.GetAsset<GameObject>(assetBundle, "Bullet_iceDoomCabbage"));
		CustomCore.RegisterCustomPlant<CabbageCannon, UltimateWinterCabbagecannon>((int)UltimateWinterCabbagecannon.PlantID, Extensions.GetAsset<GameObject>(assetBundle, "UltimateWinterCabbagecannonPrefab"), Extensions.GetAsset<GameObject>(assetBundle, "UltimateWinterCabbagecannonPreview"), new List<(int, int)> { (915, 26) }, 0.75f, 0f, 300, 300, 7.5f, 575);
		CustomCore.RegisterCustomPlantSkin<CabbageCannon, UltimateWinterCabbagecannon>((int)UltimateWinterCabbagecannon.PlantID, Extensions.GetAsset<GameObject>(assetBundle, "UltimateWinterCabbagecannonSkinPrefab"), Extensions.GetAsset<GameObject>(assetBundle, "UltimateWinterCabbagecannonSkinPreview"), new List<(int, int)> { (915, 26) }, 0.75f, 0f, 300, 300, 7.5f, 575, (List<(BulletType, List<GameObject>)>)null);
		CustomCore.AddPlantAlmanacStrings((int)UltimateWinterCabbagecannon.PlantID, "究极冷寂迫击炮", "抛投卷心菜造成冷寂杀伤，炮口启动僚机后，会进行覆盖打击。\n<color=#0000FF>究级冷寂加农炮同人亚种</color>\n\n<color=#3D1400>贴图作者：@屑红leong、@林秋-AutumnLin</color>\n<color=#3D1400>转换配方：</color><color=red>玉米投手←→卷心菜投手\n*转化为究极冷寂加农炮时，装填时间重置为35秒</color>\n<color=#3D1400>伤害：</color><color=red>300/0.75秒</color>\n<color=#3D1400>索敌范围：</color><color=red>附近三行前方区域</color>\n<color=#3D1400>特性：</color><color=red>巨型</color>\n<color=#3D1400>特点：</color><color=red>①攻击时，向索敌范围内每只僵尸各投掷一发冷寂卷心菜\n②攻击时有5%概率启动僚机，发射2发攻击力6倍的集束炮弹，随后降落18枚子炮弹，二者命中均施加5秒冻结状态，对于免疫冻结状态的僵尸伤害x8</color>\n<color=#3D1400>冷寂卷心菜：</color><color=red>①命中时先施加寒冷状态，赋予25点冻结值，然后造成半径1格爆炸伤害，对冻结单位伤害x4\n②本行前方的卷心菜保护伞或绿宝石伞，可以承接本应向其右侧范围投掷的爆破卷心菜并弹射</color>\n<color=#3D1400>词条1：</color><color=red>兵贵神速：攻击速度+100%</color>\n<color=#3D1400>词条2：</color><color=red>中心爆破：子弹和炮弹的伤害x4</color>\n\n<color=#3D1400>“我一直都在尝试接近那个临界点，绝对零度。”究极冷寂迫击炮一生都在研究如何让温度降到最低，他尝试过多种方法却总是失败，“似乎有什么力量在阻止我接近它，它就像一株荷花静静的矗立在那里，只可远观不可亵玩。”究极冷寂迫击炮知道，自己越接近它，也会越害怕，“我不知道靠近它甚至是融合它会有怎样的结果，但是我愿意承担这个结果，我不会放弃，也不会马虎。”</color>");
		CustomCore.AddFusion(915, (int)UltimateWinterCabbagecannon.PlantID, 28);
		CustomCore.RegisterCustomCherry(UltimateWinterCabbagecannon.BombID, Extensions.GetAsset<GameObject>(assetBundle, "IceDoomCabbageBomb"));
		CustomCore.TypeMgrExtra.IsIcePlant.Add(UltimateWinterCabbagecannon.PlantID);
		CustomCore.TypeMgrExtra.DoubleBoxPlants.Add(UltimateWinterCabbagecannon.PlantID);
		CustomCore.AddUltimatePlant(UltimateWinterCabbagecannon.PlantID);
		CustomCore.RegisterCustomOnMixEvent(UltimateWinterCabbagecannon.PlantID, (PlantType)28, (Action<Plant>)((Plant p) =>
		{
			((CobCannon)((Component)p).GetComponent<UltimateCannon>()).firstLoad = false;
		}));
		UltimateWinterCabbagecannon.sub = Extensions.GetAsset<GameObject>(assetBundle, "Bullet_subIceDoomCabbage");
		UltimateWinterCabbagecannon.sub.AddComponent<SubCabbage>();
	}
}
