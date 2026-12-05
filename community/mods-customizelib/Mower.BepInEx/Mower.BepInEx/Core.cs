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

namespace Mower.BepInEx;

[BepInPlugin("salmon.mower", "Mower", "1.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		Console.OutputEncoding = Encoding.UTF8;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly(), (string)null);
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "mower");
		ClassInjector.RegisterTypeInIl2Cpp<Mower>();
		CustomCore.RegisterCustomPlant<Plant, Mower>(((ID)(Mower.PlantID)), Extensions.GetAsset<GameObject>(assetBundle, "MowerPrefab"), Extensions.GetAsset<GameObject>(assetBundle, "MowerPreview"), new List<(int, int)>(), 0f, 0f, int.MaxValue, int.MaxValue, 300f, 950);
		CustomCore.AddPlantAlmanacStrings(((ID)(Mower.PlantID)), "小推车", "小推车可以清除一行的僵尸。\n\n<color=#3D1400>特点：</color><color=red>接触僵尸后会向前移动，秒杀路径上的所有僵尸。</color>\n\n<color=#3D1400>有人表示这辆割草机能对僵尸造成毁灭性打击。不过当事人并没有说什么，它没有意见。</color>\n\n<color=#955300>花费：<color=red>950</color>\n<color=#955300>冷却时间：<color=red>5分钟</color>");
		CustomCore.RegisterCustomCardToColorfulCards(((ID)(Mower.PlantID)), 1);
	}
}
