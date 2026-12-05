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

namespace SummerCabbage;

[BepInPlugin("SummerCabbage", "SummerCabbage", "1.0.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<SummerCabbage>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "summercabbage" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		GameObject asset = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "bulletsummercabbage" + ((Application.platform == RuntimePlatform.Android) ? ".android" : "")).GetAsset<GameObject>("Bullet_SummerCabbage");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("CabbagepultPrefab");
		GameObject asset3 = assetBundle.GetAsset<GameObject>("CabbagepultPreview");
		CustomCore.RegisterCustomBullet<Bullet_fireMelon>((BulletType)815, asset);
		CustomCore.RegisterCustomPlant<Cabbage, SummerCabbage>(815, asset2, asset3, new List<(int, int)>
		{
			(26, 16),
			(16, 26)
		}, 1.5f, 0f, 60, 300, 20f, 225);
		CustomCore.TypeMgrExtra.IsFirePlant.Add((PlantType)815);
		CustomCore.AddPlantAlmanacStrings(815, "爆燃卷心菜投手(815)", "投射赋予红温状态的爆燃卷心菜。\n\n<color=#3D1400>代码:</color><color=red>慕容孤晴/梧萱梦汐X</color>\n<color=#3D1400>伤害:</color><color=red>60/1.5秒</color>\n<color=#3D1400>特点:</color><color=red>击中僵尸时，就会产生一个3x3的爆燃，对范围内僵尸造成20伤害并施加红温效果。</color>\n<color=#3D1400>融合配方:</color><color=red>卷心菜投手+火爆辣椒</color>\n\n<color=#3D1400>一团裹着火星的深绿卷心菜从土堆里滚出来，菜叶上还粘着没抖落的辣椒籽——这是卷心菜投手和火爆辣椒“吵了一宿”的成果：卷心菜负责揉圆身子当炮弹，辣椒偷偷往里面塞了把“热乎劲儿”……</color>\n");
	}
}
