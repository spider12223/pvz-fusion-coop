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

namespace IronPeasExtra.BepInEx;

[BepInPlugin("inf75.ironpeas", "IronPeasExtra", "1.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<BigIronGatlingPea>();
		ClassInjector.RegisterTypeInIl2Cpp<SuperIronGatling>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "ironpeas" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		CustomCore.RegisterCustomPlant<BigGatling, BigIronGatlingPea>(1680, assetBundle.GetAsset<GameObject>("BigIronGatlingPeaPrefab"), assetBundle.GetAsset<GameObject>("BigIronGatlingPeaPreview"), new List<(int, int)>(), 0.3f, 0f, 80, 2500, 15f, 1000);
		CustomCore.RegisterCustomPlant<SuperSnowGatling, SuperIronGatling>(163, assetBundle.GetAsset<GameObject>("SuperIronGatlingPrefab"), assetBundle.GetAsset<GameObject>("SuperIronGatlingPreview"), new List<(int, int)>
		{
			(1168, 1020),
			(1020, 1168)
		}, 0.3f, 0f, 80, 2500, 15f, 800);
		CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)1161, (BucketType)0, (PlantType)1680);
		CustomCore.TypeMgrExtra.DoubleBoxPlants.Add((PlantType)1680);
		CustomCore.AddPlantAlmanacStrings(1680, "铁桶机枪豌豆炮台(1680)", "会发射铁豌豆的巨型豌豆炮台\n<color=#3D1400>贴图作者：@屑红leong</color>\n<color=#3D1400>伤害：</color><color=red>80</color>\n<color=#3D1400>融合配方：</color><color=red>巨型豌豆炮台+铁桶</color>\n<color=#3D1400>铁桶机枪豌豆炮台认为，身上的每一处缺口，每一道磨痕，都象征着一场艰苦的战斗。每一次打磨，都是为了在下一场战斗中更加无坚不摧。</color>");
		CustomCore.AddPlantAlmanacStrings(163, "超级铁豌豆机枪(163)", "会发射铁豌豆的超级机枪射手\n<color=#3D1400>贴图作者：@屑红leong</color>\n<color=#3D1400>伤害：</color><color=red>80</color>\n<color=#3D1400>融合配方：</color><color=red>超级机枪射手+铁豌豆</color>\n<color=#3D1400>词条：</color><color=red>炽热铁豆：超级铁豌豆机枪发射红色铁豆，6倍伤害(解锁条件：场上存在超级铁豌豆机枪)</color>\n<color=#3D1400>超级铁豌豆机枪站在前线，像一支军队般横扫着战场上的敌人。僵尸们或许以为自己能冲破防线，但很快就会发现，面对钢铁子弹的洪流，他们毫无胜算。</color>");
	}
}
