using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace HypnoSquash.BepInEx;

[BepInPlugin("inf75.hypnosquash", "HypnoSquash", "1.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "hypnosquash" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		PlantPrefabNameFix.RenameConflictingGameObjectNamesInBundle(assetBundle, "ChomperSquash", "HypnoSquash__ChomperSquash");
		CustomCore.RegisterCustomPlant<Squash>(5302, assetBundle.GetAsset<GameObject>("HypnoSquashPrefab"), assetBundle.GetAsset<GameObject>("HypnoSquashPreview"), new List<(int, int)>(2)
		{
			(13, 8),
			(8, 13)
		}, 3f, 0f, 20, 300, 7.5f, 300);
		CustomCore.AddPlantAlmanacStrings(5302, "魅惑窝瓜(5302)", "魅惑砸到的僵尸。\n<color=#3D1400>贴图作者：@10000why</color>\n<color=#3D1400>伤害：</color><color=red>1800或魅惑</color>\n<color=#3D1400>融合配方：</color><color=red>窝瓜+魅惑菇</color>\n<color=#3D1400>魅惑窝瓜把自己涂得全身斑斓，只为完成秽土转生之术。尽管法术的祭品是他自己，他依然乐此不疲，“没有什么魔术比把被压扁的僵尸复活更有意思了”。</color>");
	}
}
