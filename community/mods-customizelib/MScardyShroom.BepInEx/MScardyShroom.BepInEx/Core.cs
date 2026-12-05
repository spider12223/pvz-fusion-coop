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

namespace MScardyShroom.BepInEx;

[BepInPlugin("salmon.mscardyshroom", "MScardyShroom", "1.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		Console.OutputEncoding = Encoding.UTF8;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly(), (string)null);
		ClassInjector.RegisterTypeInIl2Cpp<MScardyShroom>();
		Console.OutputEncoding = Encoding.UTF8;
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "mscaredyshroom");
		CustomCore.RegisterCustomPlant<ScaredyShroom, MScardyShroom>(MScardyShroom.PlantID, Extensions.GetAsset<GameObject>(assetBundle, "MScaredyShroomPrefab"), Extensions.GetAsset<GameObject>(assetBundle, "MScaredyShroomPreview"), new List<(int, int)>(), 1f, 0f, 300, 300, 15f, 250);
		CustomCore.AddPlantAlmanacStrings(MScardyShroom.PlantID, $"猫娘胆小菇({MScardyShroom.PlantID})", "根据场上僵尸的数量，提高子弹伤害。\n\n<color=#3D1400>贴图作者：@林秋-AutumnLin</color>\n<color=#3D1400>伤害：</color><color=red>300/1秒</color>\n<color=#3D1400>特点：</color><color=red>当场上每生成1只僵尸时，永久增加10点伤害，猫娘胆小菇之间不共享伤害。</color>\n\n<color=#3D1400>“总所周知，红眼巨人十分脆弱，三两下就干倒了，真的太逊了。”猫娘</color>\n花费：<color=red>250</color>\n冷却时间：<color=red>15秒</color>\n\n<color=#3D1400>胆小菇说。至于为什么不直接上场战斗，“哎，你得先喂我亿点金坷垃在上场吧。”</color>\n\n\n\n\n\n\n\n\n花费：<color=red>250</color>\n冷却时间：<color=red>15秒</color>");
		CustomCore.RegisterCustomCardToColorfulCards((PlantType)MScardyShroom.PlantID, 1);
	}
}
