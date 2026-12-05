using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using CustomizeLib.MelonLoader;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace IceDoomGatlingBepInEx;

[BepInPlugin("salmon.icedoomgatling", "IceDoomGatling", "1.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		Console.OutputEncoding = Encoding.UTF8;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly(), (string)null);
		ClassInjector.RegisterTypeInIl2Cpp<Bullet_iceDoomGatling_doom>();
		ClassInjector.RegisterTypeInIl2Cpp<Bullet_iceDoomGatling_doomBig>();
		ClassInjector.RegisterTypeInIl2Cpp<IceDoomGatling>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "icedoomgatling");
		CustomCore.RegisterCustomBullet<Bullet_doom, Bullet_iceDoomGatling_doom>((BulletType)Bullet_iceDoomGatling_doom.Bullet_ID, Extensions.GetAsset<GameObject>(assetBundle, "Bullet_iceDoomGatling_doom"));
		CustomCore.RegisterCustomBullet<Bullet_doom, Bullet_iceDoomGatling_doomBig>((BulletType)Bullet_iceDoomGatling_doomBig.Bullet_ID, Extensions.GetAsset<GameObject>(assetBundle, "Bullet_iceDoomGatling_doomBig"));
		CustomCore.RegisterCustomPlant<DoomGatling, IceDoomGatling>(IceDoomGatling.PlantID, Extensions.GetAsset<GameObject>(assetBundle, "IceDoomGatlingPrefab"), Extensions.GetAsset<GameObject>(assetBundle, "IceDoomGatlingPreview"), new List<(int, int)>
		{
			(907, 10),
			(10, 907),
			(1106, 11),
			(11, 1106),
			(1107, 1194),
			(1194, 1107)
		}, 1.5f, 0f, 300, 300, 0f, 600);
		CustomCore.RegisterCustomPlantSkin<DoomGatling, IceDoomGatling>(IceDoomGatling.PlantID, Extensions.GetAsset<GameObject>(assetBundle, "IceDoomGatlingSkinPrefab"), Extensions.GetAsset<GameObject>(assetBundle, "IceDoomGatlingSkinPreview"), new List<(int, int)>
		{
			(907, 10),
			(10, 907),
			(1106, 11),
			(11, 1106),
			(1107, 1194),
			(1194, 1107),
			(1032, 1040),
			(1040, 1032)
		}, 1.5f, 0f, 300, 300, 0f, 600, (List<(BulletType, List<GameObject>)>)null);
		CustomCore.TypeMgrExtra.IsIcePlant.Add((PlantType)IceDoomGatling.PlantID);
		CustomCore.AddPlantAlmanacStrings(IceDoomGatling.PlantID, "寒冰毁灭菇机枪射手", "如同死神一般的力量...\n\n<color=#3D1400>贴图作者：@林秋-AutumnLin</color>\n<color=#3D1400>伤害：</color><color=red>300×4/1.5秒，1800</color>\n<color=#3D1400>融合配方：</color><color=red>豌豆射手×4+寒冰菇+毁灭菇</color>\n<color=#3D1400>特点：</color><color=red>发射小寒冰毁灭菇子弹造成10点冻结值和10秒减速。第8发子弹改为大寒冰毁灭菇子弹，伤害1800并造成100点冻结值，半径3格无衰减溅射，对直击僵尸造成10秒减速，并在直击僵尸处生成伤害为1800的不冻结关卡的寒冰毁灭菇效果，然后休息3秒</color>\n<color=#3D1400>词条1：</color><color=red>枕戈待旦：发射完大寒冰毁灭菇子弹后不会休息。</color>\n<color=#3D1400>词条2：</color><color=red>核能威慑：每第4发子弹改为大寒冰毁灭菇子弹。</color>\n\n<color=#3D1400>“冰冻三尺非一日之寒”，寒冰毁灭菇机枪射手低调的外形下藏着一颗冰冷的心，对僵尸们来说就是“温柔杀手”，因为杀僵不见血。</color>");
		CustomCore.AddUltimatePlant((PlantType)IceDoomGatling.PlantID);
	}
}
