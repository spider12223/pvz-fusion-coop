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

namespace SpongeBob;

[BepInPlugin("SpongeBob", "SpongeBob", "1.0.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		Console.OutputEncoding = Encoding.UTF8;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly(), (string)null);
		ClassInjector.RegisterTypeInIl2Cpp<SpongeBob>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "spongebob");
		CustomCore.RegisterCustomPlant<ObsidianWallNut, SpongeBob>(SpongeBob.PlantID, Extensions.GetAsset<GameObject>(assetBundle, "SpongeBobPrefab"), Extensions.GetAsset<GameObject>(assetBundle, "SpongeBobPreview"), new List<(int, int)>
		{
			(1235, 1189),
			(1189, 1235)
		}, 0f, 1f, 0, 8000, 20f, 2500);
		CustomCore.TypeMgrExtra.IsTallNut.Add((PlantType)SpongeBob.PlantID);
		CustomCore.AddPlantAlmanacStrings(SpongeBob.PlantID, "比基尼海滩三兄弟(" + SpongeBob.PlantID + ")", "暴怒的章鱼哥、冷酷的海绵宝宝、脚臭的派大星……你值得拥有！！！\n\n<color=#3D1400>作者:</color><color=red>慕容孤晴</color>\n<color=#3D1400>韧性:</color><color=red>8000，限伤1000</color>\n<color=#3D1400>特点:</color><color=red>不会被跳过的坚实壁垒，每15秒回血1500，免疫碾压并击退。</color>\n<color=#3D1400>融合配方:</color><color=red>火焰坚果+寒冰坚果</color>\n<color=#3D1400>专属技能:</color><color=red>每损失1/3血量会变换形态。</color>\n<color=blue>章鱼哥:</color><color=red>高于2/3血时上场，每0.5秒对前后半格内僵尸造成5点伤害并附加红温效果。</color>\n<color=blue>海绵宝宝:</color><color=red>1/3~2/3血时上场，每0.5秒对前后半格内僵尸附加25点冻结值。</color>\n<color=blue>派大星:</color><color=red>低于1/3血上场，每0.5秒对前后半格内僵尸附加1点蒜值。</color>\n\n<color=#3D1400>“海绵宝宝，我们去抓水母吧！”“我准备好了~我准备好了~”“够了你们两个家伙，能不能离我的房子远点！”类似的对话每一天都在发生，不可否认的是他们永远都会是彼此的好朋友，不是吗？</color>\n");
	}
}
