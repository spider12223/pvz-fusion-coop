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

namespace SuperFireGatling;

[BepInPlugin("Ttpersik.SuperFireGatling", "SuperFireGatling", "1.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<SuperFireGatling>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "superfiregatling" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		CustomCore.RegisterCustomPlant<SuperSnowGatling, SuperFireGatling>(SuperFireGatling.PlantID, assetBundle.GetAsset<GameObject>("SuperFireGatlingPrefab"), assetBundle.GetAsset<GameObject>("SuperFireGatlingPreview"), new List<(int, int)>
		{
			(1901, 16),
			(16, 1901)
		}, 1.5f, 0f, 300, 300, 20f, 500);
		int plantID = SuperFireGatling.PlantID;
		string text = "超级浴火机枪射手(";
		CustomCore.AddPlantAlmanacStrings(plantID, text + ((object)(PlantType)SuperFireGatling.PlantID/*cast due to constrained. prefix*/).ToString() + ")", "<color=#3D1400>一次发射六颗浴火豌豆，有概率一次发射大量浴火豌豆。</color>\n\n<color=#3D1400>伤害：</color><color=#FF0000>300*6/1.5 seconds</color>\n<color=#3D1400>融合配方: </color><color=#FF0000>超级火焰机枪射手+火爆辣椒</color>\n<color=#3D1400>特点：</color><color=#FF0000>攻击有3%概率散射大量浴火豌豆，持续5秒；浴火豌豆默认具有两次穿透能力，可以赋予命中僵尸红温效果，大招的子弹不可被磁力坚果吸引。</color>\n\n<color=#3D1400>在植物大战僵尸的奇妙世界里，超级火辣机枪射手那可是响当当的 “大明星”。它一现身草坪，就跟摇滚巨星开演唱会似的，瞬间成为全场焦点。僵尸们对超级火辣机枪射手那是又怕又恨，每次看到它，都吓得浑身发抖。而植物们则对它崇拜得五体投地，它就是植物界的 “超级英雄”，用强大的火力守护着草坪，让僵尸们永远无机可乘，只能在失败的边缘疯狂试探，却始终无法跨越超级火辣机枪射手这道坚不可摧的防线。</color>");
	}
}
