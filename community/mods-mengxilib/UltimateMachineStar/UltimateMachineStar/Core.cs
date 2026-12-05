using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace UltimateMachineStar;

[BepInPlugin("likefengzi.UltimateMachineStar", "UltimateMachineStar", "1.0")]
public class Core : BasePlugin
{
	public static bool BulletRegisteredOk;

	public override void Load()
	{
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<UltimateMachineStar>();
		ClassInjector.RegisterTypeInIl2Cpp<UltimateMachineStartMeteorite>();
		ClassInjector.RegisterTypeInIl2Cpp<Bullet_MachineStar>();
		ClassInjector.RegisterTypeInIl2Cpp<MachineStarBulletMover>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "ultimatemachinestar" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		CustomCore.RegisterCustomPlant<UltimateStar, UltimateMachineStar>(UltimateMachineStar.PlantID, assetBundle.GetAsset<GameObject>("UltimateMachineStarPrefab"), assetBundle.GetAsset<GameObject>("UltimateMachineStarPreview"), new List<(int, int)>
		{
			(1104, 1151),
			(1151, 1104)
		}, 3f, 0f, 100, 640000, 20f, 800);
		CustomCore.TypeMgrExtra.IsMagnetPlants.Add((PlantType)UltimateMachineStar.PlantID);
		CustomCore.TypeMgrExtra.IsNut.Add((PlantType)UltimateMachineStar.PlantID);
		if (!CustomCore.TypeMgrExtra.UncrashablePlants.Contains((PlantType)UltimateMachineStar.PlantID))
		{
			CustomCore.TypeMgrExtra.UncrashablePlants.Add((PlantType)UltimateMachineStar.PlantID);
		}
		try
		{
			GameObject asset = assetBundle.GetAsset<GameObject>("Bullet_MachineStar");
			if (asset != null)
			{
				CustomCore.RegisterCustomBullet<Bullet_MachineStar>((BulletType)UltimateMachineStar.BulletID, asset);
				BulletRegisteredOk = true;
			}
			else
			{
				BulletRegisteredOk = false;
			}
		}
		catch
		{
			BulletRegisteredOk = false;
		}
		CustomCore.RegisterCustomUseFertilizeOnPlantEvent((PlantType)UltimateMachineStar.PlantID, (Action<Plant>)UltimateMachineStar.OnFertilizerClick);
		UltimateMachineStar.Meteorite = assetBundle.GetAsset<GameObject>("BigUltimateMachineStar");
		int plantID = UltimateMachineStar.PlantID;
		string text = "装甲杨桃(";
		CustomCore.AddPlantAlmanacStrings(plantID, text + ((object)(PlantType)UltimateMachineStar.PlantID/*cast due to constrained. prefix*/).ToString() + ")", "<color=#0000FF>放弃光和磁的力量，定期召唤装甲流星砸向地面。</color>\n\n<color=#3D1400>作者：</color><color=#FF0000>梧萱梦汐X、理科疯子</color>\n<color=#3D1400>融合配方：</color><color=#FF0000>超级杨桃+超级机械坚果</color>\n<color=#3D1400>血量：</color><color=#FF0000>64万</color>\n<color=#3D1400>流星伤害：</color><color=#FF0000>18000（全屏爆炸伤害）</color>\n<color=#3D1400>特点：</color><color=#FF0000>召唤装甲流星，落地对全场僵尸造成18000爆炸伤害；不再分裂子弹。</color>\n<color=#3D1400>装甲护盾：</color><color=#FF0000>为3×3范围内的植物承伤，单次伤害限制8000，被保护的植物不承受任何伤害。</color>\n<color=#3D1400>反碾压：</color><color=#FF0000>免疫巨人僵尸等碾压伤害。</color>\n<color=#3D1400>肥料效果：</color><color=#FF0000>施加肥料可回满血量。</color>\n<color=#3D1400>装甲流星：</color><color=#FF0000>冷却30秒，落地造成全屏18000伤害，不再分裂星弹。</color>\n\n<color=#3D1400>超级杨桃看到超级机械坚果高额的护甲之后决心武装自己，结果在机械坚果那买到了淘汰下来的装甲。如今它以装甲流星为主要杀招，落地即毁天灭地。</color>\n");
	}
}
