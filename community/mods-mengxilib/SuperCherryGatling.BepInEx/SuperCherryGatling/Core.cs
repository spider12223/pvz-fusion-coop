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

namespace SuperCherryGatling;

[BepInPlugin("likefengzi.SuperCherryGatling", "SuperCherryGatling", "1.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<SuperCherryGatling>();
		ClassInjector.RegisterTypeInIl2Cpp<SuperCherryGatlingProtectDriver>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "supercherrygatling" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		CustomCore.RegisterCustomPlant<SuperSnowGatling, SuperCherryGatling>(SuperCherryGatling.PlantID, assetBundle.GetAsset<GameObject>("SuperCherryGatlingPrefab"), assetBundle.GetAsset<GameObject>("SuperCherryGatlingPreview"), new List<(int, int)>
		{
			(1331, 2),
			(2, 1331)
		}, 1.5f, 0f, 300, 300, 20f, 500);
		int plantID = SuperCherryGatling.PlantID;
		string text = "超级樱桃机枪射手(";
		CustomCore.AddPlantAlmanacStrings(plantID, text + ((object)(PlantType)SuperCherryGatling.PlantID/*cast due to constrained. prefix*/).ToString() + ")", "<color=#0000FF>一次发射6颗超级樱桃，有概率一次发射大量超级樱桃</color>\n\n<color=#3D1400>作者：梧萱梦汐X、理科疯子、屑红leong</color>\n\n<color=#905000>韧性：</color><color=#FF0000>300</color>\n<color=#905000>伤害：</color><color=#FF0000>300</color>\n<color=#905000>融合配方：</color><color=#FF0000>樱桃超级机枪射手+樱桃炸弹</color>\n<color=#905000>特点：</color><color=#FF0000>10%概率开大</color>\n<color=#905000>散射：</color><color=#FF0000>每发子弹额外散射8颗樱桃子弹</color>\n<color=#905000>火力全开：</color><color=#FF0000>每发子弹额外向上下两行发射等量正余弦子弹</color>\n<color=#905000>守护：</color><color=#FF0000>开大期间，将其右侧植物的血量回满至韧性，并替它承受伤害</color>\n<color=#905000>免疫：</color><color=#FF0000>免疫僵尸发射的樱桃子弹及其爆炸伤害</color>\n\n<color=#3D1400>词条：</color>\n<color=#905000>极速爆发：</color><color=#FF0000>释放大招的概率×3</color>\n<color=#905000>精准打击：</color><color=#FF0000>大招子弹伤害×2，散布收束</color>\n");
	}
}
