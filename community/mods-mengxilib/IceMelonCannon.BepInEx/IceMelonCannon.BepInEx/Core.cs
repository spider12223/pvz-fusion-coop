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

namespace IceMelonCannon.BepInEx;

[BepInPlugin("inf75.icemeloncannon", "IceMelonCannon", "1.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "icemeloncannon" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<IceMelonCannon>();
		CustomCore.RegisterCustomPlant<MelonCannon, IceMelonCannon>(4002, assetBundle.GetAsset<GameObject>("IceMelonCannonPrefab"), assetBundle.GetAsset<GameObject>("IceMelonCannonPreview"), new List<(int, int)>(1) { (1132, 10) }, 24f, 30f, 120, 1000, 30f, 900);
		CustomCore.TypeMgrExtra.IsIcePlant.Add((PlantType)4002);
		CustomCore.TypeMgrExtra.DoubleBoxPlants.Add((PlantType)4002);
		CustomCore.RegisterCustomBullet<Bullet_melonCannon>((BulletType)IceMelonCannon.BulletId, assetBundle.GetAsset<GameObject>("ProjectileCannon_wintermelon"));
		CustomCore.AddPlantAlmanacStrings(4002, "冰瓜加农炮(4002)", "手动发射大量冰瓜砸向僵尸\n<color=#3D1400>贴图作者：@屑红leong @仨硝基甲苯_ </color>\n<color=#3D1400>伤害：</color><color=red>120*40，3×3无衰减，受到伤害的僵尸增加50点冻结值，子弹落点为5×3随机</color>\n<color=#3D1400>装填时间：</color><color=red>24秒</color>\n<color=#3D1400>融合配方：</color><color=red>西瓜加农炮+寒冰菇</color>\n<color=#3D1400>“冰瓜炮曾经是我最好的战友，直到他讲出比寒冰毁灭菇还要冷的笑话，他离我而去，我则被他冰冻。”说完冰炮跑回战场，而冰瓜炮正在举办冰西瓜大胃王比赛。其他植物表示，为什么冰瓜炮的西瓜比其他的还要更冷，但实际上，冰瓜炮是不小心喝到液氮，才变成这副模样。</color>");
	}
}
