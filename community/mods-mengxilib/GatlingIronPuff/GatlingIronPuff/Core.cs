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

namespace GatlingIronPuff;

[BepInPlugin("likefengzi.GatlingIronPuff", "GatlingIronPuff", "1.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<GatlingIronPuff>();
		ClassInjector.RegisterTypeInIl2Cpp<Bullet_PuffIronPeaPierce>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "gatlingironpuff" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		CustomCore.RegisterCustomPlant<Shooter, GatlingIronPuff>(GatlingIronPuff.PlantID, assetBundle.GetAsset<GameObject>("GatlingIronPuffPrefab"), assetBundle.GetAsset<GameObject>("GatlingIronPuffPreview"), new List<(int, int)>
		{
			(1065, 1020),
			(1020, 1065)
		}, 1f, 0f, 100, 1200, 60f, 350);
		CustomCore.TypeMgrExtra.IsPuff.Add((PlantType)GatlingIronPuff.PlantID);
		CustomCore.RegisterCustomBullet<Bullet_firePea_super, Bullet_PuffIronPeaPierce>((BulletType)GatlingIronPuff.BulletID, assetBundle.GetAsset<GameObject>("Bullet_PuffIronPeaPierce"));
		GatlingIronPuff.Buff1 = CustomCore.RegisterCustomBuff("三人成虎：三个在同一格时，伤害*3", (BuffType)1, () => Board.Instance.ObjectExist<GatlingIronPuff>(), 0, (PlantType)GatlingIronPuff.PlantID, 1, 0);
		GatlingIronPuff.Buff2 = CustomCore.RegisterCustomBuff("不得寸进：铁豆可穿透四次", (BuffType)1, () => Board.Instance.ObjectExist<GatlingIronPuff>(), 0, (PlantType)GatlingIronPuff.PlantID, 1, 0);
		CustomCore.AddPlantAlmanacStrings(GatlingIronPuff.PlantID, $"铁桶机枪小喷菇({GatlingIronPuff.PlantID})", "<color=#0000FF>坚硬如铁的铁桶机枪小喷菇，发射4颗击退并且对防具特攻小铁豆</color>\n\n<color=#3D1400>作者：梧萱梦汐X（适配）、理科疯子、事磁瓜罢</color>\n\n<color=#905000>韧性：</color><color=#FF0000>1200</color>\n<color=#905000>伤害：</color><color=#FF0000>100*4/s</color>\n<color=#905000>融合配方：</color><color=#FF0000>机枪小喷菇+铁桶豌豆射手</color>\n<color=#905000>特点：</color><color=#FF0000>低矮植物，铁植物，磁力植物</color>\n\n<color=#905000>词条1：</color><color=#FF0000>三人成虎：三个在同一格时，伤害*3</color>\n<color=#905000>词条2：</color><color=#FF0000>不得寸进：铁豆可穿透四次</color>\n");
	}
}
