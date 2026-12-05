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

namespace UltimateWinterMelonCannon.BepInEx;

[BepInPlugin("inf75.ultimatewintermeloncannon", "UltimateWinterMelonCannon", "1.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<UltimateWinterMelonCannon>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "ultimatewintermeloncannon" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		CustomCore.RegisterCustomPlant<MelonCannon, UltimateWinterMelonCannon>(168, assetBundle.GetAsset<GameObject>("UltimateWinterMelonCannonPrefab"), assetBundle.GetAsset<GameObject>("UltimateWinterMelonCannonPreview"), new List<(int, int)>(1) { (915, 32) }, 24f, 24f, 450, 1000, 60f, 1200);
		CustomCore.RegisterCustomBullet<Bullet_melonCannon>((BulletType)UltimateWinterMelonCannon.BulletId, assetBundle.GetAsset<GameObject>("ProjectileCannon_UltimateWinterMelon"));
		CustomCore.RegisterCustomParticle((ParticleType)200, assetBundle.GetAsset<GameObject>("CannonUltimateWinterMelonSplat"));
		CustomCore.TypeMgrExtra.IsIcePlant.Add((PlantType)168);
		CustomCore.TypeMgrExtra.DoubleBoxPlants.Add((PlantType)168);
		CustomCore.AddFusion(915, 168, 28);
		CustomCore.AddPlantAlmanacStrings(168, "冰毁瓜加农炮(168)", "手动发射寒冰毁灭西瓜，范围全屏\n<color=#3D1400>贴图作者：@林秋AutumnLin </color>\n<color=#3D1400>特点：</color><color=red>究极加农炮亚种，使用西瓜投手、玉米投手切换。点击发射60个伤害450的寒冰毁灭西瓜子弹，范围全屏，受击僵尸冻结15s</color>\n<color=#3D1400>融合配方：</color><color=red>究极加农炮+西瓜投手</color>\n<color=#3D1400>词条1：</color><color=red>兵贵神速：装填时间降为10秒</color>\n<color=#3D1400>词条2：</color><color=red>中心爆破：单个子弹伤害提升至1350</color>\n<color=#3D1400>词条3：</color><color=red>瓜里藏刀：每个冰毁瓜子弹对僵尸额外造成5%血量伤害(解锁条件：解锁了词条1、2且场上存在冰毁瓜加农炮)</color>\n<color=#3D1400>词条4：</color><color=red>真正的冰毁瓜：每个冰毁瓜子弹落地时直接生成3600伤害的寒冰毁灭菇爆炸，范围全屏(解锁条件：解锁了词条1、2、3且场上存在冰毁瓜加农炮)</color>\n<color=#3D1400>“包装自己的最有效策略？”冰毁西瓜炮低声说道：“首先要冷静，谦逊……然后，从沉默中醒来——轰！整个世界都会记住你的名字。”</color>");
		UltimateWinterMelonCannon.Buff1 = CustomCore.RegisterCustomBuff("瓜里藏刀：每个冰毁瓜子弹对僵尸额外造成5%血量伤害", (BuffType)1, () => Board.Instance.ObjectExist<UltimateWinterMelonCannon>() && Lawnf.TravelUltimate((UltiBuff)14) && Lawnf.TravelUltimate((UltiBuff)15), 5400, (PlantType)168);
		UltimateWinterMelonCannon.Buff2 = CustomCore.RegisterCustomBuff("真正的冰毁瓜：每个冰毁瓜子弹落地时直接生成3600伤害的寒冰毁灭菇爆炸，范围全屏", (BuffType)1, () =>
		{
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			return Board.Instance.ObjectExist<UltimateWinterMelonCannon>() && Lawnf.TravelUltimate((UltiBuff)14) && Lawnf.TravelUltimate((UltiBuff)15) && Lawnf.TravelAdvanced((AdvBuff)UltimateWinterMelonCannon.Buff1);
		}, 28800, (PlantType)168);
	}
}
