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

namespace ElectricPeaReborn.BepInEx;

[BepInPlugin("inf75.electricpea", "ElectricPeaReborn", "1.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<ElectricPea>();
		ClassInjector.RegisterTypeInIl2Cpp<Bullet_electricPea>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "electricpea" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		CustomCore.RegisterCustomBullet<Bullet, Bullet_electricPea>((BulletType)903, assetBundle.GetAsset<GameObject>("ProjectileElectricPea"));
		CustomCore.RegisterCustomPlant<Shooter, ElectricPea>(4004, assetBundle.GetAsset<GameObject>("ElectricPeaPrefab"), assetBundle.GetAsset<GameObject>("ElectricPeaPreview"), new List<(int, int)>(2)
		{
			(1005, 1103),
			(1103, 1005)
		}, 3f, 0f, 20, 300, 7.5f, 300);
		CustomCore.AddPlantAlmanacStrings(4004, "电能豌豆（重生）(4004)", "电能豌豆发射具有穿透和帧伤能力的强力电能子弹。\n<color=#3D1400>伤害：</color><color=red>20/3x3帧伤</color>\n<color=#3D1400>融合配方：</color><color=red>超级樱桃射手+磁力仙人掌</color>\n<color=#3D1400>词条：</color><color=red>电涌穿透：电能豌豆的子弹每次攻击对本体额外造成总血量5%的伤害</color>\n<color=#3D1400>本是版本的弃子，本是时代的眼泪。电能豌豆本该在蓝飘飘的回收站里永远沉睡。没有人知道，某个夜晚，有个叫什么玩意75的人把它翻了出来拿去当做实验品。没有人知道，这个不该、不应、也不配被人们知道的废稿，成为了引领身后那些新面孔们进入这个游戏里的先驱。没有人知道，它才是融合世界第一个有自己id的二创植物：代号，4004。</color>");
		ElectricPea.Buff = CustomCore.RegisterCustomBuff("电涌穿透：电能豌豆的子弹每次攻击对本体额外造成总血量5%的伤害", (BuffType)1, () => Board.Instance.ObjectExist<ElectricPea>(), 36100, (PlantType)4004);
	}
}
