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

namespace HypnoDoomGatling.BepInEx;

[BepInPlugin("likefengzi.HypnoDoomGatling.BepInEx", "HypnoDoomGatling", "1.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<HypnoDoomGatling>();
		ClassInjector.RegisterTypeInIl2Cpp<Bullet_BigHypnoDoom>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "hypnodoomgatling" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		CustomCore.RegisterCustomPlant<DoomGatling, HypnoDoomGatling>(HypnoDoomGatling.PlantID, assetBundle.GetAsset<GameObject>("HypnoDoomGatlingPrefab"), assetBundle.GetAsset<GameObject>("HypnoDoomGatlingPreview"), new List<(int, int)>
		{
			(1032, 928),
			(928, 1032)
		}, 2f, 0f, 300, 300, 20f, 2000);
		CustomCore.RegisterCustomBullet<Bullet_doom>((BulletType)HypnoDoomGatling.Bullet1ID, assetBundle.GetAsset<GameObject>("Bullet_HypnoDoom"));
		CustomCore.RegisterCustomBullet<Bullet_BigHypnoDoom>((BulletType)HypnoDoomGatling.Bullet2ID, assetBundle.GetAsset<GameObject>("Bullet_BigHypnoDoom"));
		int plantID = HypnoDoomGatling.PlantID;
		string text = "幻灭机枪射手(";
		CustomCore.AddPlantAlmanacStrings(plantID, text + ((object)(PlantType)HypnoDoomGatling.PlantID/*cast due to constrained. prefix*/).ToString() + ")", "每次发射四枚幻灭菇子弹的机枪射手\n\n<color=#3D1400>作者：梧萱梦汐X、理科疯子、元柒YQ</color>\n\n<color=#3D1400>韧性：</color><color=red>300</color>\n<color=#3D1400>伤害：</color><color=red>300*4/s</color>\n<color=#3D1400>融合配方：</color><color=red>机枪射手+幻灭菇</color>\n<color=#3D1400>特点：</color><color=red>每次攻击有1%的概率发射大幻灭菇</color>\n\n");
	}
}
