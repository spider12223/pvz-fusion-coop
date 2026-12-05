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

namespace SuperGoldNut.BepInEx;

[BepInPlugin("likefengzi.SuperGoldNut.BepInEx", "SuperGoldNut", "1.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<SuperGoldNut>();
		ClassInjector.RegisterTypeInIl2Cpp<MyUpdate>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "supergoldnut" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		CustomCore.RegisterCustomPlant<WallNut, SuperGoldNut>(SuperGoldNut.PlantID, assetBundle.GetAsset<GameObject>("Prefab"), assetBundle.GetAsset<GameObject>("Preview"), new List<(int, int)>
		{
			(905, 1140),
			(1140, 905)
		}, 30f, 0f, 0, 4000, 20f, 2000);
		CustomCore.AddFusion(905, SuperGoldNut.PlantID, 1);
		CustomCore.AddFusion(905, 1, SuperGoldNut.PlantID);
		int plantID = SuperGoldNut.PlantID;
		string text = "贪欲帝果(";
		CustomCore.AddPlantAlmanacStrings(plantID, text + ((object)(PlantType)SuperGoldNut.PlantID/*cast due to constrained. prefix*/).ToString() + ")", "回收或风险，任你挑选\n\n<color=#3D1400>作者：梧萱梦汐X、理科疯子、NVAT</color>\n\n<color=#3D1400>韧性：</color><color=red>4000</color>\n<color=#3D1400>融合配方：</color><color=red>阳光帝果+双子金盏花</color>\n<color=#3D1400>特点：</color><color=red>无论受到什么伤害固定扣血50点，被啃咬时获得5积分。且无论如何通过这种方式单轮内至多获得400积分</color>\n合成出来固定是回收模式 使用右键长按换成风险模式 回收模式\n在「风险」状态下点击时，消耗500积分，等待两秒后在地图最右边召唤究极僵尸，召唤的僵尸免疫魅惑 击杀获得奖励，在此期间可以重复点击，增加难度与奖励。每局至多召唤一次，若已经召唤过则返还积分。\n点击一次：在本行召唤6只黑橄榄高坚果，使其提升 200%生命值 400%伤害。每击杀一只获得150积分。\n点击两次：在所有行都召唤4只黑橄榄高坚果僵尸与4只小丑跳跳王，使其提升 600%生命值 800%伤害。每击杀一只获得45积分\n点击三次：在所有行都召唤3只基洛夫飞艇，3只小丑跳跳王，3只舞王冰车，5只阿尔法小队，使其 1800%生命值 1600%伤害 每击杀一只获得60积分。\n如果遇到水路则将无法存在于水上的僵尸替换为超级机械海豚僵尸\n（以上所有增血与旅行模式本身的血量增加按照乘算）\n在「回收」状态下点击时，消耗500积分，并召唤一颗贪欲保龄球向前滚动，碰到僵尸时每帧造成3600点伤害。\n（该植物不可使用阳光帝果的词条）\n\n<color=#3D1400>贪欲帝果从不在意雇佣的对象，正如同他那把钱贴在身上招摇的外形，那是在向所有植物与僵尸表达：我有很多钱，而有钱能使鬼推磨！</color>");
		if (!ClassInjector.IsTypeRegisteredInIl2Cpp<MyUpdate>())
		{
			ClassInjector.RegisterTypeInIl2Cpp<MyUpdate>();
		}
		GameObject gameObject = new GameObject(typeof(MyUpdate).Name);
		UnityEngine.Object.DontDestroyOnLoad(gameObject);
		gameObject.hideFlags = HideFlags.HideAndDontSave;
		gameObject.AddComponent<MyUpdate>();
	}
}
