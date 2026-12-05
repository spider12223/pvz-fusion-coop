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

namespace Creeper;

[BepInPlugin("Creeper", "Creeper", "1.0.0")]
public class Core : BasePlugin
{
	public static int Buff1 { get; set; }

	public static int Buff2 { get; set; }

	public override void Load()
	{
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		Console.OutputEncoding = Encoding.UTF8;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly(), (string)null);
		ClassInjector.RegisterTypeInIl2Cpp<Creeper>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "creeper");
		CustomCore.RegisterCustomPlant<SuperGatling, Creeper>(Creeper.PlantID, Extensions.GetAsset<GameObject>(assetBundle, "CreeperPrefab"), Extensions.GetAsset<GameObject>(assetBundle, "CreeperPreview"), new List<(int, int)>
		{
			(1002, 1040),
			(1040, 1002)
		}, 1.5f, 0f, 99999999, 10000, 15f, 375);
		CustomCore.TypeMgrExtra.IsFirePlant.Add((PlantType)Creeper.PlantID);
		CustomCore.RegisterCustomCardToColorfulCards((PlantType)Creeper.PlantID, 1);
		Buff1 = CustomCore.RegisterCustomBuff("连环爆破：上场11秒后有25%概率释放全屏不留坑毁灭菇效果并回溯至5秒前的状态(即5秒后词条概率重新判定)", (BuffType)1, (Func<bool>)(() => true), 5000, (PlantType)Creeper.PlantID, 1, default(BuffBgType));
		Buff2 = CustomCore.RegisterCustomBuff("无伤撤退：亡语不留坑，且同时清除场地上所有的墓碑及罐子", (BuffType)1, (Func<bool>)(() => true), 5000, (PlantType)Creeper.PlantID, 1, default(BuffBgType));
		CustomCore.AddPlantAlmanacStrings(Creeper.PlantID, "苦力怕娘(" + Creeper.PlantID + ")", "上场1秒后释放全屏范围的寒冰毁灭菇效果(不留坑)，11秒后退场\n<color=red>可通过“换肤”切换成本体形态。</color>\n\n<color=#3D1400>作者:</color><color=red>慕容孤晴</color>\n<color=#3D1400>伤害:</color><color=red>+∞</color>\n<color=#3D1400>特点:</color><color=red>免疫碾压，上场时释放全屏寒冰毁灭菇效果(不留坑)。</color>\n<color=#3D1400>亡语:</color><color=red>使阳光增加至上限，释放全屏寒冰毁灭菇效果，对所有僵尸造成伤害并冻结5秒，同时冻结关卡，使10秒内不会出现新僵尸。</color>\n<color=#3D1400>融合配方:</color><color=red>寒冰毁灭菇+阳光炸弹</color>\n<color=#3D1400>词条1:</color><color=red>连环爆破：上场11秒后有25%概率释放全屏不留坑毁灭菇效果并回溯至5秒前的状态(即5秒后词条概率重新判定)</color>\n<color=#3D1400>词条2:</color><color=red>无伤撤退：亡语不留坑，且同时清除场地上所有的墓碑及罐子</color>\n\n<color=#3D1400>从异世界来的苦力怕娘对这个世界的一切都感到恐惧，于是她使出了自己的技能……BOOM！。</color>\n");
		AssetBundle.UnloadAllAssetBundles(false);
		AssetBundle assetBundle2 = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "skin_2045");
		CustomCore.RegisterCustomPlantSkin<SuperGatling, Creeper>(Creeper.PlantID, Extensions.GetAsset<GameObject>(assetBundle2, "Prefab"), Extensions.GetAsset<GameObject>(assetBundle2, "Preview"), new List<(int, int)>
		{
			(1002, 1040),
			(1040, 1002)
		}, 1.5f, 0f, 99999999, 10000, 15f, 375, (List<(BulletType, List<GameObject>)>)null);
	}
}
