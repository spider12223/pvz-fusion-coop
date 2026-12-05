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

namespace MagmaShroom.BepInEx;

[BepInPlugin("inf75.magmashroom", "MagmaShroom", "1.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<MagmaShroomCustom>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "magmashroom" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		CustomCore.RegisterCustomPlant<Shooter, MagmaShroomCustom>(817, assetBundle.GetAsset<GameObject>("FireFumePrefab"), assetBundle.GetAsset<GameObject>("FireFumePreview"), new List<(int, int)>(4)
		{
			(11, 1193),
			(1193, 11),
			(16, 1043),
			(1043, 16)
		}, 1.5f, 0f, 60, 300, 50f, 325);
		CustomCore.AddPlantAlmanacStrings(817, "焰毁大喷菇(817)", "喷射超级红温余烬火球\n\n<color=#3D1400>作者：梧萱梦汐X（复刻）</color>\n\n<color=#3D1400>伤害：</color><color=red>60*4/1.5秒</color>\n<color=#3D1400>特点：</color><color=red> 子弹命中后在1x1区域内赋予僵尸超级红温余烬状态效果。\n如果子弹击中被赋予状态效果的僵尸，子弹则有概率穿透该僵尸并切随机换随一次弹道，被赋予超级红温余烬效果的僵尸死亡会在原地触发一次毁灭菇爆炸效果</color>\n<color=#3D1400>融合配方：</color><color=red>大喷菇+火爆辣椒+毁灭菇</color>\n\n<color=#3D1400> 当大喷菇的孢子罐里混进了火爆辣椒的火星，又被毁灭菇的灰烬捂了整夜——叮！一株会'发脾气'的熔焰穿云菇就这么冒头啦。</color>\n");
	}
}
