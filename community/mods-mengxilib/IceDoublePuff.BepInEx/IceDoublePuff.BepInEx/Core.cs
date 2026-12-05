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

namespace IceDoublePuff.BepInEx;

[BepInPlugin("icedoublepuff.plugin", "IceDoublePuff", "1.0")]
public class Core : BasePlugin
{
	public static Core Instance { get; private set; }

	public override void Load()
	{
		Instance = this;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<IceDoublePuff>();
		ClassInjector.RegisterTypeInIl2Cpp<IceSplitPuff>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "icedoublepuff" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		AssetBundle assetBundle2 = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "icesplitpuff" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		List<(int, int)> fusions = new List<(int, int)>
		{
			(1105, 6),
			(6, 1105),
			(1019, 10),
			(10, 1019),
			(1035, 0),
			(0, 1035)
		};
		CustomCore.RegisterCustomPlant<PeaShooter, IceDoublePuff>(IceDoublePuff.PlantID, assetBundle.GetAsset<GameObject>("IceDoublePuffPrefab"), assetBundle.GetAsset<GameObject>("IceDoublePuffPreview"), fusions, 2.25f, 0f, 20, 300, 0f, 0);
		CustomCore.TypeMgrExtra.IsPuff.Add((PlantType)IceDoublePuff.PlantID);
		CustomCore.TypeMgrExtra.IsIcePlant.Add((PlantType)IceDoublePuff.PlantID);
		CustomCore.AddFusion(908, IceDoublePuff.PlantID, 1030);
		CustomCore.AddFusion(908, 1030, IceDoublePuff.PlantID);
		CustomCore.AddPlantAlmanacStrings(IceDoublePuff.PlantID, $"寒冰双发小喷菇({IceDoublePuff.PlantID})", "寒冰双发小喷菇\n\n<color=#3D1400>作者：</color><color=red>梧萱梦汐X、碧蓝天空</color>\n\n<color=#3D1400>特点：</color>\n<color=red>一次发射两颗小冰豌豆</color>\n\n伤害：<color=red>20×2/2.25秒</color>\n特点：<color=red>低矮，可密植</color>");
		List<(int, int)> fusions2 = new List<(int, int)>
		{
			(1107, 6),
			(6, 1107),
			(1153, 10),
			(10, 1153),
			(5085, 0),
			(0, 5085)
		};
		CustomCore.RegisterCustomPlant<SplitPuff, IceSplitPuff>(IceSplitPuff.PlantID, assetBundle2.GetAsset<GameObject>("IceSplitPuffPrefab"), assetBundle2.GetAsset<GameObject>("IceSplitPuffPreview"), fusions2, 2.25f, 0f, 20, 300, 0f, 0);
		CustomCore.TypeMgrExtra.IsPuff.Add((PlantType)IceSplitPuff.PlantID);
		CustomCore.TypeMgrExtra.IsIcePlant.Add((PlantType)IceSplitPuff.PlantID);
		CustomCore.AddFusion(908, IceSplitPuff.PlantID, 0);
		CustomCore.AddFusion(908, 0, IceSplitPuff.PlantID);
		CustomCore.AddPlantAlmanacStrings(IceSplitPuff.PlantID, $"寒冰裂荚小喷菇({IceSplitPuff.PlantID})", "寒冰裂荚小喷菇\n\n<color=#3D1400>作者：</color><color=red>梧萱梦汐X、碧蓝天空</color>\n\n<color=#3D1400>特点：</color>\n<color=red>发射三颗小冰豌豆</color>\n\n伤害：<color=red>20×3/2.25秒</color>\n特点：<color=red>低矮，可密植</color>");
		Log.LogInfo("寒冰双发小喷菇和寒冰裂荚小喷菇插件加载完成");
	}
}
