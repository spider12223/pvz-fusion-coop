using Object = UnityEngine.Object;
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
using UnityEngine.Rendering;

namespace SolarEclipseCabbage.BepInEx;

[BepInPlugin("salmon.solareclipsecabbage", "SolarEclipseCabbage", "1.0")]
public class Core : BasePlugin
{
	public static GameObject SolarBomb;

	public static GameObject SolarEclipseStar;

	public static GameObject SolarEclipse;

	public override void Load()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected I4, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected I4, but got Unknown
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Expected I4, but got Unknown
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Expected I4, but got Unknown
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Expected I4, but got Unknown
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly(), (string)null);
		ClassInjector.RegisterTypeInIl2Cpp<SolarEclipse>();
		ClassInjector.RegisterTypeInIl2Cpp<SolarEclipseCabbage>();
		ClassInjector.RegisterTypeInIl2Cpp<SolarEclipseBomb>();
		ClassInjector.RegisterTypeInIl2Cpp<SolarEclipseDoom>();
		ClassInjector.RegisterTypeInIl2Cpp<SolarEclipseStar>();
		Console.OutputEncoding = Encoding.UTF8;
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "solareclipsecabbage");
		CustomCore.RegisterCustomPlant<SolarCabbage, SolarEclipseCabbage>((int)SolarEclipseCabbage.PlantID, TravelExtensions.SetSaveMaterial(Extensions.GetAsset<GameObject>(assetBundle, "SolarEclipseCabbagePrefab")), TravelExtensions.SetSaveMaterial(Extensions.GetAsset<GameObject>(assetBundle, "SolarEclipseCabbagePreview")), new List<(int, int)>(), 2f, 0f, 300, 300, 90f, 850);
		CustomCore.RegisterCustomPlantSkin<SolarCabbage, SolarEclipseCabbage>((int)SolarEclipseCabbage.PlantID, TravelExtensions.SetSaveMaterial(Extensions.GetAsset<GameObject>(assetBundle, "SolarEclipseCabbagePrefabSkin")), TravelExtensions.SetSaveMaterial(Extensions.GetAsset<GameObject>(assetBundle, "SolarEclipseCabbagePreviewSkin")), new List<(int, int)>(), 2f, 0f, 300, 300, 90f, 850, (List<(BulletType, List<GameObject>)>)null);
		CustomCore.AddPlantAlmanacStrings((int)SolarEclipseCabbage.PlantID, "究级蚀日神卷心菜", "昼临异象，墨噬金轮。日食下，灼射的植物将迎来异象强化。\n<color=#0000FF>究级太阳神卷心菜的限定形态</color>\n\n<color=#3D1400>贴图作者：@林秋-AutumnLin</color>\n<color=#3D1400>使用条件：</color><color=red>①融合或转化太阳神卷心菜时有2%概率变异\n②神秘模式\n*可使用向日葵切回究级太阳神卷心菜</color>\n<color=#3D1400>伤害：</color><color=red>300x5/2秒</color>\n<color=#3D1400>特点：</color><color=red>①拥有阳光卷心菜的特点\n②在场时，召唤的太阳变为日食</color>\n<color=#3D1400>日食：</color><color=red>①存在机制同太阳\n②日食在场时，在场的所有植物增加50%攻击力，阳光高于15000时，消耗200阳光使攻击力x3</color>\n<color=#3D1400>大招：</color><color=red>消耗1000金钱，召唤日食</color>\n<color=#3D1400>连携词条：</color><color=red>昼晦宵赤：当究级蚀日神卷心菜和究级血月神卷心菜同时在场时；日食的加成x3，所有魅惑僵尸大幅加强，且日食和血月的持续时间无限。每秒在场上陨落4～8颗伤害为7200的小陨星，同时伤害本体和防具，每株蚀日神和血月神为小陨星伤害增加50%。每10秒陨落赤晦陨星，造成1800x（1+0.5x太阳神数量和月亮神数量）x（100x蚀日神和血月神数量），并分裂180个伤害400的子弹，赤晦陨星陨落时额外携带10个小陨星一起落下</color>\n\n<color=#3D1400>当黑日蚀尽天光，乌云密布，声势浩大，世间万物被黑暗笼罩，诸般生灵寂静无声。他高悬黑日之上，宣告光明与秩序的死刑。他是悖逆天理之神，以黑暗重新定义光明。</color>");
		SolarEclipseCabbage.RegisterSuperSkill();
		CustomCore.RegisterCustomBullet<Bullet_sunCabbage>(SolarEclipseCabbage.BulletID, Extensions.GetAsset<GameObject>(assetBundle, "Bullet_solarEclipseCabbage"));
		CustomCore.RegisterCustomBullet<Bullet_sunCabbage>(SolarEclipseCabbage.BulletSkinID, Extensions.GetAsset<GameObject>(assetBundle, "Bullet_solarEclipseCabbageSkin"));
		SolarBomb = Extensions.GetAsset<GameObject>(assetBundle, "SolarEclipseBomb");
		SolarBomb.AddComponent<SolarEclipseBomb>();
		SolarBomb.GetComponent<SortingGroup>().sortingLayerName = "fog";
		SolarEclipse = Extensions.GetAsset<GameObject>(assetBundle, "SolarEclipse");
		SolarEclipse.AddComponent<SolarEclipse>();
		SolarEclipse.GetComponent<SortingGroup>().sortingLayerName = "fog";
		SolarEclipseStar = Extensions.GetAsset<GameObject>(assetBundle, "SolarEclipseStar");
		SolarEclipseStar.AddComponent<SolarEclipseStar>();
		SolarEclipseStar.GetComponent<SortingGroup>().sortingLayerName = "fog";
		Extensions.GetAsset<GameObject>(assetBundle, "EclipseDoomParticle").AddComponent<SolarEclipseDoom>();
		CustomCore.RegisterCustomParticle(SolarEclipseCabbage.ParticleType, Extensions.GetAsset<GameObject>(assetBundle, "EclipseDoomParticle"));
		CustomCore.RegisterCustomParticle(SolarEclipseBomb.bombType, Extensions.GetAsset<GameObject>(assetBundle, "EclipseBombParticle"));
		SolarEclipseCabbage.BuffID = ((BuffID)(CustomCore.RegisterCustomBuff("昼晦宵赤：当究级蚀日神卷心菜和究级血月神卷心菜同时在场时；日食的加成x3，所有魅惑僵尸属性大幅增强，且日食和血月的持续时间无限，持续召唤陨星", (BuffType)1, (Func<bool>)(() => GameExtensions.ObjectExist<SolarEclipseCabbage>(Board.Instance) && GameExtensions.ObjectExist<RedLunarCabbage>(Board.Instance) && Lawnf.TravelUltimate((UltiBuff)22) && Lawnf.TravelUltimate((UltiBuff)23) && (Object)(object)TravelStore.Instance != (Object)null), 15000, (PlantType)254, 1, default(BuffBgType))));
		CustomCore.TypeMgrExtra.LevelPlants.Add(SolarEclipseCabbage.PlantID, (CardLevel)5);
		CustomCore.AddFusion(934, (int)SolarEclipseCabbage.PlantID, 1);
		CustomCore.AddFusion(934, 1, (int)SolarEclipseCabbage.PlantID);
		CustomCore.AddUltimatePlant(SolarEclipseCabbage.PlantID);
	}
}
