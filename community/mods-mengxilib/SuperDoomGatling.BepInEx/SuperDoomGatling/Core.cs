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

namespace SuperDoomGatling;

[BepInPlugin("likefengzi.SuperDoomGatling", "SuperDoomGatling", "1.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<SuperDoomGatling>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "superdoomgatling" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		CustomCore.RegisterCustomPlant<SuperSnowGatling, SuperDoomGatling>(SuperDoomGatling.PlantID, assetBundle.GetAsset<GameObject>("SuperDoomGatlingPrefab"), assetBundle.GetAsset<GameObject>("SuperDoomGatlingPreview"), new List<(int, int)>
		{
			(1168, 11),
			(11, 1168)
		}, 1.5f, 0f, 300, 300, 20f, 500);
		int plantID = SuperDoomGatling.PlantID;
		string text = "超级毁灭机枪射手(";
		CustomCore.AddPlantAlmanacStrings(plantID, text + ((object)(PlantType)SuperDoomGatling.PlantID/*cast due to constrained. prefix*/).ToString() + ")", "<color=#0000FF>一次发射6颗小毁灭菇，有概率一次发射大量毁灭菇</color>\n\n<color=#3D1400>作者：梧萱梦汐X、理科疯子、屑红leong</color>\n\n<color=#905000>韧性：</color><color=#FF0000>300</color>\n<color=#905000>伤害：</color><color=#FF0000>300/1800</color>\n<color=#905000>融合配方：</color><color=#FF0000>超级机枪射手+毁灭菇</color>\n<color=#905000>特点：</color><color=#FF0000>5%概率开大，10%概率发射大毁灭菇</color>\n");
	}
}
