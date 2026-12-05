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

namespace HypnoDoomEmperor.BepInEx;

[BepInPlugin("likefengzi.HypnoDoomEmperor.BepInEx", "HypnoDoomEmperor", "1.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<HypnoDoomEmperor>();
		ClassInjector.RegisterTypeInIl2Cpp<PaperDoomZ95>();
		ClassInjector.RegisterTypeInIl2Cpp<Bullet_PaperDoomZ95_BigDoom>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "hypnodoomemperor" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		CustomCore.RegisterCustomPlant<HypnoQueen, HypnoDoomEmperor>(HypnoDoomEmperor.PlantID, assetBundle.GetAsset<GameObject>("HypnoDoomEmperorPrefab"), assetBundle.GetAsset<GameObject>("HypnoDoomEmperorPreview"), new List<(int, int)>
		{
			(900, 11),
			(11, 900)
		}, 30f, 0f, 0, 300, 20f, 2000);
		assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "paperdoomz95" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		HypnoDoomEmperor.DoomPaperZ95 = assetBundle.GetAsset<GameObject>("PaperDoomZ95");
		((Zombie)HypnoDoomEmperor.DoomPaperZ95.AddComponent<PaperCherryZ95>()).theZombieType = (ZombieType)203;
		HypnoDoomEmperor.DoomPaperZ95.AddComponent<PaperDoomZ95>();
		HypnoDoomEmperor.DoomPaperZ95.tag = "Zombie";
		int plantID = HypnoDoomEmperor.PlantID;
		string text = "魅皇菇(";
		CustomCore.AddPlantAlmanacStrings(plantID, text + ((object)(PlantType)HypnoDoomEmperor.PlantID/*cast due to constrained. prefix*/).ToString() + ")", "定期召唤毁灭类魅惑僵尸\n\n<color=#3D1400>作者：梧萱梦汐X、理科疯子、NOOG球弹维三</color>\n\n<color=#3D1400>韧性：</color><color=red>300</color>\n<color=#3D1400>融合配方：</color><color=red>魅帝菇+毁灭菇</color>\n<color=#3D1400>特点：</color><color=red>被啃咬5次消失，召唤魅惑读报毁灭机枪二爷僵尸</color>\n\n<color=#3D1400>有人好奇魅皇为什么戴着帽子还是那么黑？“也许是太阳角度太过刁钻了吧。”魅皇菇说，其实，她只是被毁灭机枪炸多了而已</color>");
	}
}
