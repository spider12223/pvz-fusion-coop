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

namespace SuperPortalGatling;

[BepInPlugin("likefengzi.SuperPortalGatling", "SuperPortalGatling", "1.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<SuperPortalGatling>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "superportalgatling" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		CustomCore.RegisterCustomPlant<SuperSnowGatling, SuperPortalGatling>(SuperPortalGatling.PlantID, assetBundle.GetAsset<GameObject>("SuperPortalGatlingPrefab"), assetBundle.GetAsset<GameObject>("SuperPortalGatlingPreview"), new List<(int, int)>
		{
			(1168, 1208),
			(1208, 1168)
		}, 1.5f, 0f, 300, 300, 20f, 500);
		int plantID = SuperPortalGatling.PlantID;
		string text = "超级超时空机枪射手(";
		CustomCore.AddPlantAlmanacStrings(plantID, text + ((object)(PlantType)SuperPortalGatling.PlantID/*cast due to constrained. prefix*/).ToString() + ")", "<color=#0000FF>一次发射6颗超时空豌豆</color>\n\n<color=#3D1400>作者：梧萱梦汐X、理科疯子、XXX</color>\n\n<color=#905000>韧性：</color><color=#FF0000>300</color>\n<color=#905000>伤害：</color><color=#FF0000>300</color>\n<color=#905000>融合配方：</color><color=#FF0000>超级机枪射手+超时空豌豆射手</color>\n");
	}
}
