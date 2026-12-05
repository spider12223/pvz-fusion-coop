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
using Object = UnityEngine.Object;

namespace SolarHypno.BepInEx;

[BepInPlugin("salmon.solarhypno", "SolarHypno", "1.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected I4, but got Unknown
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Expected I4, but got Unknown
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Expected I4, but got Unknown
		//IL_015a: Expected I4, but got Unknown
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Expected I4, but got Unknown
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Expected I4, but got Unknown
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Expected I4, but got Unknown
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly(), (string)null);
		ClassInjector.RegisterTypeInIl2Cpp<SolarHypno>();
		ClassInjector.RegisterTypeInIl2Cpp<UltimateJumpSun>();
		Console.OutputEncoding = Encoding.UTF8;
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "solarhypno");
		CustomCore.RegisterCustomPlant<SolarCabbage, SolarHypno>((int)SolarHypno.PlantID, TravelExtensions.SetSaveMaterial(Extensions.GetAsset<GameObject>(assetBundle, "SolarHypnoPrefab")), TravelExtensions.SetSaveMaterial(Extensions.GetAsset<GameObject>(assetBundle, "SolarHypnoPreview")), new List<(int, int)>
		{
			(934, 8),
			(8, 934)
		}, 2f, 0f, 100, 300, 7.5f, 450);
		CustomCore.RegisterCustomPlantSkin<SolarCabbage, SolarHypno>((int)SolarHypno.PlantID, TravelExtensions.SetSaveMaterial(Extensions.GetAsset<GameObject>(assetBundle, "SolarHypnoSkinPrefab")), TravelExtensions.SetSaveMaterial(Extensions.GetAsset<GameObject>(assetBundle, "SolarHypnoSkinPreview")), new List<(int, int)>
		{
			(934, 8),
			(8, 934)
		}, 2f, 0f, 100, 300, 7.5f, 450, (List<(BulletType, List<GameObject>)>)null);
		CustomCore.AddPlantAlmanacStrings((int)SolarHypno.PlantID, $"究极太阳神魅惑菇({(int)SolarHypno.PlantID})", "光明天降，普度众生。\n<color=#0000FF>究极太阳神卷心菜同人亚种</color>\n\n<color=#3D1400>贴图作者：@方染Fran、@林秋-AutumnLin</color>\n<color=#3D1400>转化配方：</color><color=red>卷心菜←→魅惑菇</color>\n<color=#3D1400>伤害：</color><color=red>100x5/2秒</color>\n<color=#3D1400>特点：</color><color=red>①被啃咬时魅惑啃咬者（5次后消失）\n②魅惑或击中僵尸时产生弹力阳光\n③攻击有概率魅惑血量低于50%的僵尸，概率最高为25%\n④每30秒1次，召唤太阳</color>\n<color=#3D1400>弹力阳光：</color><color=red>①命中目标时，造成（子弹伤害x2）的伤害并掉落25阳光，如果目标是魅惑僵尸，则最高造成200伤害并掉落50阳光\n②命中目标后，立刻弹向新的目标，最多15次，消失后掉落25阳光</color>\n<color=#3D1400>大招：</color><color=red>消耗1000金钱，召唤太阳</color>\n<color=#3D1400>词条1：</color><color=red>金光闪闪：究极太阳神魅惑菇的子弹会消耗超过15000阳光部分的0.5%阳光，使该子弹的增加（20x消耗阳光）的伤害</color>\n<color=#3D1400>词条2：</color><color=red>人造太阳：太阳伤害x3</color>\n<color=#3D1400>连携词条：</color><color=red>星神合一：究极杨桃大帝（及其亚种）与究极太阳神卷心菜（及究极太阳神魅惑菇）的数量均不小于10时：太阳持续时间无限且伤害x5，固定每3秒召唤太阳神流星，伤害为1800×(1+大帝数量)×(1+0.5×太阳神数量)，分裂出180个伤害400的子弹，并掉落1250阳光</color>\n\n<color=#3D1400>月如盘，映辉光，炽阳降世显威光。\n时如梭，驹过隙，光阴似箭倏瞬息。\n心如莲，化淤泥，清雅绝尘去污秽。\n身如铁，抵万军，万夫莫开吾当关。\n—《朱霞之歌》</color>");
		CustomCore.RegisterSuperSkill((int)SolarHypno.PlantID, (Func<Plant, int>)((Plant p) => 1000), (Action<Plant>)((Plant plant) =>
		{
			GameAPP.PlaySound(66, 0.5f, 1f);
			plant.flashCountDown = 2f;
			if ((Object)(object)Solar.Instance != (Object)null && Solar.Instance.deathTime >= 0f)
			{
				Solar instance = Solar.Instance;
				instance.deathTime += 15f;
			}
			else if ((Object)(object)((Entity)plant).board != (Object)null)
			{
				((Entity)plant).board.solarCountDown = Mathf.Min(((Entity)plant).board.solarCountDown, 0.5f);
				((Entity)plant).board.CreateSolar();
				Solar.Instance.deathTime = 15f;
			}
		}), 1000);
		CustomCore.RegisterCustomBullet<Bullet_cabbage>(SolarHypno.BulletID, Extensions.GetAsset<GameObject>(assetBundle, "Bullet_HypnoSunCabbage"));
		CustomCore.RegisterCustomBullet<Bullet_cabbage>(SolarHypno.BulletSkinID, Extensions.GetAsset<GameObject>(assetBundle, "Bullet_HypnoSunCabbageSkin"));
		SolarHypno.SmallSun = Extensions.GetAsset<GameObject>(assetBundle, "SmallSun");
		SolarHypno.SmallSun.AddComponent<UltimateJumpSun>();
		SolarHypno.SmallSunSkin = Extensions.GetAsset<GameObject>(assetBundle, "SmallSunSkin");
		SolarHypno.SmallSunSkin.AddComponent<UltimateJumpSun>();
		CustomCore.AddFusion(934, (int)SolarHypno.PlantID, 26);
		CustomCore.AddFusion(934, 26, (int)SolarHypno.PlantID);
		CustomCore.AddUltimatePlant(SolarHypno.PlantID);
	}
}
