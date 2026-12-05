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

namespace CherryPeaChomper.BepInEx;

[BepInPlugin("inf75.cherrypeachomper", "CherryPeaChomper", "1.0")]
public class Core : BasePlugin
{
	public const int PLANT_TYPE = 2017;

	public override void Load()
	{
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<CherryPeaChomper>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "cherrypeachomper" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		GameObject asset = assetBundle.GetAsset<GameObject>("CherryPeaChomperPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("CherryPeaChomperPreview");
		CustomCore.RegisterCustomPlant<PeaChomper, CherryPeaChomper>(2017, asset, asset2, new List<(int, int)>
		{
			(0, 1016),
			(1016, 0),
			(5, 1001),
			(1001, 5),
			(2, 1011),
			(1011, 2)
		}, 3f, 0f, 900, 300, 7.5f, 400);
		CustomCore.AddPlantAlmanacStrings(2017, "樱桃豌豆大嘴花", "每3秒在前方释放樱桃爆炸，咀嚼时会发射樱桃子弹。\n<color=#3D1400>作者：梧萱梦汐X（复刻）</color>\n<color=#3D1400>伤害：</color><color=red>1800(爆炸)，900(樱桃子弹)</color>\n<color=#3D1400>特点：</color><color=red>每3秒在前方释放一次樱桃爆炸</color>\n<color=#3D1400>融合配方：</color><color=red>豌豆射手+大嘴花+樱桃炸弹</color>\n<color=#3D1400>可能需要警惕下看起开很可疑的店家或是讯息，不然会重复卷心瓜的惨案，但\"退化战神\"是之后才听的警讯...</color>");
		CustomCore.AddFusion(903, 2017, 1012);
		CustomCore.AddFusion(903, 1012, 2017);
	}
}
