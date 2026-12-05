using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace SuperGarlicFume.BepInEx;

[BepInPlugin("inf75.supergarlicfume", "SuperGarlicFume", "1.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<SuperGarlicFume>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "supergarlicfume" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		CustomCore.RegisterCustomPlant<UltimateFume, SuperGarlicFume>(165, assetBundle.GetAsset<GameObject>("SuperGarlicFumePrefab"), assetBundle.GetAsset<GameObject>("SuperGarlicFumePreview"), new List<(int, int)> { (904, 29) }, 3f, 0f, 150, 300, 30f, 700);
		CustomCore.AddFusion(904, 165, 8);
		CustomCore.TypeMgrExtra.IsIcePlant.Add((PlantType)165);
		SuperGarlicFume.Buff1 = BuffCompat.RegisterCustomBuff("满屋蒜香：究极蒜大喷菇攻击时取消僵尸蒜值上限", (BuffType)1, () => Lawnf.TravelUltimate((UltiBuff)4) && Lawnf.TravelUltimate((UltiBuff)5) && HasSuperGarlicFumeOnBoard(), 5400, (PlantType)165, 1, BuffBgType.Day, (ZombieType)(-1), 752101, (PlantType)(-1), addProbability: false);
		SuperGarlicFume.Buff2 = BuffCompat.RegisterCustomBuff("超剧毒：究极蒜大喷菇可以对僵尸额外造成总血量×蒜值%的伤害", (BuffType)1, () => Lawnf.TravelUltimate((UltiBuff)4) && Lawnf.TravelUltimate((UltiBuff)5) && Lawnf.TravelAdvanced((AdvBuff)SuperGarlicFume.Buff1) && HasSuperGarlicFumeOnBoard(), 17900, (PlantType)165, 1, BuffBgType.Day, (ZombieType)(-1), 752102, (PlantType)(-1), addProbability: false);
		SuperGarlicFume.Buff3 = BuffCompat.RegisterCustomBuff("冰蒜天：究极蒜大喷菇可以在僵尸被冻结时使僵尸蒜值增加e的(本行究极投手总数+1)次方，对僵尸本体额外造成(蒜值×(本行究极投手总数+1)的三次方)伤害", (BuffType)1, () => Lawnf.TravelUltimate((UltiBuff)4) && Lawnf.TravelUltimate((UltiBuff)5) && Lawnf.TravelAdvanced((AdvBuff)SuperGarlicFume.Buff2) && HasSuperGarlicFumeOnBoard(), 17900, (PlantType)165, 1, BuffBgType.Day, (ZombieType)(-1), 752103, (PlantType)(-1), addProbability: false);
		CustomCore.AddPlantAlmanacStrings(165, "究极蒜大喷菇(165)", "究极蒜大喷菇的孢子能同时造成减速和中毒效果。\n<color=#3D1400>贴图作者：@林秋AutumnLin</color>\n<color=#3D1400>特点：</color><color=red>究极大喷菇亚种，使用大蒜、魅惑菇切换。持续攻击，每0.5s对本行所有僵尸造成150+蒜值*20伤害并减速，同时对每个受到攻击的僵尸附加10点冻结值和1点蒜值</color>\n<color=#3D1400>融合配方：</color><color=red>究极大喷菇+大蒜</color>\n<color=#3D1400>\n<color=#3D1400>词条1：</color><color=red>凛风刺骨：攻击力×3</color>\n<color=#3D1400>词条2：</color><color=red>三尺之寒：冻结值积累速度×5</color>\n<color=#3D1400>词条3：</color><color=red>满屋蒜香：究极蒜大喷菇攻击时取消僵尸蒜值上限(解锁条件：解锁了词条1、2且场上存在究极蒜大喷菇)</color>\n<color=#3D1400>词条4：</color><color=red>超剧毒：究极蒜大喷菇可以对僵尸额外造成总血量*蒜值%的真实伤害(解锁条件：词条3的所有条件+解锁词条3)</color>\n<color=#3D1400>词条5：</color><color=red>冰蒜天：究极蒜大喷菇可以在僵尸被冻结时使僵尸蒜值增加e的(本行究极投手总数+1)次方，对僵尸本体额外造成(蒜值×(本行究极投手总数+1)的三次方)伤害(解锁条件：词条4的所有条件+解锁词条4)</color>\n<color=#3D1400>在经历一切的事情后，他决定退休，看一些老电影，欣赏向日葵歌剧，甚至是安排退休生活，不过僵尸不会给他机会。</color>");
	}

	internal static bool HasSuperGarlicFumeOnBoard()
	{
		if ((Object)(object)Board.Instance == null)
		{
			return false;
		}
		try
		{
			return ((Component)(object)Board.Instance).gameObject.transform.GetComponentsInChildren<SuperGarlicFume>().Length > 0;
		}
		catch
		{
			return false;
		}
	}
}
