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

namespace GarlicSuperGatling.BepInEx;

[BepInPlugin("salmon.garlicsupergatling", "GarlicSuperGatling", "1.0")]
public class Core : BasePlugin
{
	public static int ParticleID = 500;

	public override void Load()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		Console.OutputEncoding = Encoding.UTF8;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly(), (string)null);
		ClassInjector.RegisterTypeInIl2Cpp<Bullet_garlicPea_super>();
		ClassInjector.RegisterTypeInIl2Cpp<Bullet_garlicPea_fire_super>();
		ClassInjector.RegisterTypeInIl2Cpp<GarlicSuperGatling>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "garlicsupergatling");
		CustomCore.RegisterCustomParticle(((ID)(GarlicSuperGatling.ParticleID)), Extensions.GetAsset<GameObject>(assetBundle, "BombCloudSmall"));
		CustomCore.RegisterCustomBullet<Bullet_pea_garlic, Bullet_garlicPea_super>(((ID)(Bullet_garlicPea_super.BulletID)), Extensions.GetAsset<GameObject>(assetBundle, "Bullet_garlicPea_super"));
		CustomCore.RegisterCustomBullet<Bullet_firePea_garlic, Bullet_garlicPea_fire_super>(((ID)(Bullet_garlicPea_fire_super.BulletID)), Extensions.GetAsset<GameObject>(assetBundle, "Bullet_garlicPea_fire_super"));
		CustomCore.RegisterCustomPlant<SuperSnowGatling, GarlicSuperGatling>(((ID)(GarlicSuperGatling.PlantID)), Extensions.GetAsset<GameObject>(assetBundle, "GarlicSuperGatlingPrefab"), Extensions.GetAsset<GameObject>(assetBundle, "GarlicSuperGatlingPreview"), new List<(int, int)>
		{
			(1168, 29),
			(1329, 0)
		}, 1.5f, 0f, 30, 300, 7.5f, 650);
		CustomCore.RegisterCustomPlantSkin<SuperSnowGatling, GarlicSuperGatling>(((ID)(GarlicSuperGatling.PlantID)), Extensions.GetAsset<GameObject>(assetBundle, "GarlicSuperGatlingPrefabSkin2"), Extensions.GetAsset<GameObject>(assetBundle, "GarlicSuperGatlingPreviewSkin2"), new List<(int, int)>
		{
			(1168, 29),
			(1329, 0)
		}, 1.5f, 0f, 30, 300, 7.5f, 650, new List<(BulletType, List<GameObject>)>
		{
			((BulletType)177, new List<GameObject> { Extensions.GetAsset<GameObject>(assetBundle, "Bullet_garlicPea_skin") }),
			((BulletType)206, new List<GameObject> { Extensions.GetAsset<GameObject>(assetBundle, "Bullet_garlicPea_fire_skin") }),
			(((ID)(Bullet_garlicPea_super.BulletID)), new List<GameObject> { Extensions.GetAsset<GameObject>(assetBundle, "Bullet_garlicPea_super_skin") }),
			(((ID)(Bullet_garlicPea_fire_super.BulletID)), new List<GameObject> { Extensions.GetAsset<GameObject>(assetBundle, "Bullet_garlicPea_fire_super_skin") })
		});
		CustomCore.AddPlantAlmanacStrings(((ID)(GarlicSuperGatling.PlantID)), $"病毒超级机枪射手({GarlicSuperGatling.PlantID})", "一次发射六颗蒜豌豆，并有概率倾斜弹雨让病毒迅猛爆发。\n\n<color=#3D1400>使用条件：</color><color=red>旅行模式</color>\n<color=#3D1400>贴图作者：@林秋-AutumnLin、@白鱼余余丶</color>\n<color=#3D1400>伤害：</color><color=red>30x6/1.5秒</color>\n<color=#3D1400>特点：</color><color=#3D1400>①</color><color=red>子弹命中时赋予1蒜值和1毒素。如果目标处于中毒状态，在其位置生成一个剧毒毒瘴\n<color=#3D1400>②</color>毒素上限为5层。若目标拥有5层毒素时，则清空全部毒素，造成一次300伤害的爆炸，在其位置生成一个剧毒毒瘴\n<color=#3D1400>③</color>每次攻击有2%概率触发大招，5秒内，每0.02秒散射3发蒜豌豆，命中后造成300伤害的爆炸，在其位置生成一个剧毒毒瘴\n<color=#3D1400>④</color>可以和病毒狙击射手互相转化</color>\n<color=#3D1400>剧毒毒瘴：</color><color=red><color=#3D1400>①</color>会在场上无规则移动\n<color=#3D1400>②</color>半径0.74格，持续15秒。每1秒，赋予范围内的僵尸1点蒜值\n<color=#3D1400>③</color>赋予蒜值时，造成（子弹攻击力x蒜值x25%）的伤害，如果目标免疫蒜毒，则造成300点伤害\n<color=#3D1400>④</color>如果场上的剧毒毒瘴数量达到30个，生成剧毒毒瘴时，改为使最近的剧毒毒瘴增加范围和5%伤害比例</color>\n<color=#3D1400>词条1:</color><color=red>五阶升级：病毒超级机枪射手的攻击力x10，剧毒毒瘴将赋予蒜黄油效果，剧毒毒瘴的增幅比例x5</color>\n<color=#3D1400>融合配方：</color><color=red>超级机枪射手+大蒜</color>\n<color=#3D1400>转化配方：</color><color=red>豌豆射手←→豌豆射手</color>\n\n<color=#3D1400>永远不要招惹一位退役的老兵，尤其是特立独行的家伙。虽然不知道是怎么传播开来的，但是招惹它的僵尸基本都后悔了。</color>");
		CustomCore.AddUltimatePlant(((ID)(GarlicSuperGatling.PlantID)));
		CustomCore.AddFusion((PlantType)1329, ((ID)(GarlicSuperGatling.PlantID)), (PlantType)0);
		ClassInjector.RegisterTypeInIl2Cpp<PoisonMiasma>();
		PoisonMiasma.MiasmaObj = Extensions.GetAsset<GameObject>(assetBundle, "PoisonMiasma");
		PoisonMiasma.MiasmaObj.AddComponent<PoisonMiasma>();
		Extensions.SetLayer(PoisonMiasma.MiasmaObj.transform, "fog");
	}
}
