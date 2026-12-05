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

namespace IceDoomCherryJalapeno.BepInEx;

[BepInPlugin("inf75.icedoomcherryjalapeno", "IceDoomCherryJalapeno", "1.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "icedoomcherryjalapeno" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<IceDoomCherryJalapeno>();
		CustomCore.RegisterCustomPlant<CherryJalapeno, IceDoomCherryJalapeno>(177, assetBundle.GetAsset<GameObject>("IceDoomCherryJalapenoPrefab"), assetBundle.GetAsset<GameObject>("IceDoomCherryJalapenoPreview"), new List<(int, int)>(2)
		{
			(1040, 1179),
			(1179, 1040)
		}, 3f, 0f, 300, 300, 7.5f, 700);
		CustomCore.RegisterCustomParticle((ParticleType)203, assetBundle.GetAsset<GameObject>("IceDoomCloudSmall"));
		CustomCore.TypeMgrExtra.IsIcePlant.Add((PlantType)177);
		CustomCore.AddPlantAlmanacStrings(177, "冰毁爆竹(177)", "炸伤并冰冻碰到的僵尸，每碰到5个僵尸生成一次冰毁爆炸\n<color=#3D1400>贴图作者：@仨硝基甲苯_ @屑红leong </color>\n<color=#3D1400>伤害：</color><color=red>300(同烈焰爆竹),1800(全屏)</color>\n<color=#3D1400>融合配方：</color><color=red>烈焰爆竹+寒冰毁灭菇</color>\n<color=#3D1400>作为远近闻名的艺术家，冰毁爆竹的炸弹配方一直是商业机密，想要的人不在少数，“想要？站前面看着吧。”不巧的是此时他真正进行行为艺术《艺术就是……》</color>");
	}
}
