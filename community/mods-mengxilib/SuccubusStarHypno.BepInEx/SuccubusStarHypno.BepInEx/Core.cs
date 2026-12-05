using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace SuccubusStarHypno.BepInEx;

[BepInPlugin("succubusstarhypno", "SuccubusStarHypno", "1.0.0")]
public class Core : BasePlugin
{
	public static ManualLogSource Logger;

	public const int PlantID = 4058;

	public const int RecipeA = 1365;

	public const int RecipeB = 1277;

	public static AssetBundle Ab;

	public static GameObject StarBoomPrefab;

	public static GameObject SolarPrefab;

	public static GameObject HypnoBombPrefab;

	public static int BuffEuphoriaFantasyId = -1;

	public static int BuffJoyDamageLinkId = -1;

	public static int BuffHeavenfallId = -1;

	public override void Load()
	{
		Logger = Log;
		new HarmonyLib.Harmony("succubusstarhypno").PatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<SuccubusStarHypnoComponent>();
		ClassInjector.RegisterTypeInIl2Cpp<SuccubusMinionShooter>();
		ClassInjector.RegisterTypeInIl2Cpp<StarBoomBehaviour>();
		RegisterTravelBuffs();
		try
		{
			Ab = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "succubusstarhypno" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Logger;
			if (logger != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(38, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[SuccubusStarHypno] AssetBundle 加载失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				logger.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
			return;
		}
		if (Ab == null)
		{
			Logger?.LogError("[SuccubusStarHypno] AssetBundle 为 null，终止注册");
			return;
		}
		GameObject asset = Ab.GetAsset<GameObject>("SuccubusStarHypnoPrefab");
		GameObject asset2 = Ab.GetAsset<GameObject>("SuccubusStarHypnoPreview");
		StarBoomPrefab = Ab.GetAsset<GameObject>("StarBoom");
		SolarPrefab = Ab.GetAsset<GameObject>("Solar");
		HypnoBombPrefab = Ab.GetAsset<GameObject>("HypnoBombParticle");
		if (asset == null || asset2 == null)
		{
			Logger?.LogError("[SuccubusStarHypno] Prefab/Preview 读取失败（请确认 AssetBundle 中资源名）");
			return;
		}
		if (StarBoomPrefab != null && StarBoomPrefab.GetComponent<StarBoomBehaviour>() == null)
		{
			StarBoomPrefab.AddComponent<StarBoomBehaviour>();
		}
		CustomCore.RegisterCustomPlant<StarHypno, SuccubusStarHypnoComponent>(4058, asset, asset2, new List<(int, int)>
		{
			(1365, 1277),
			(1277, 1365)
		}, 0f, 0f, 60, 300, 20f, 500);
		try
		{
			if (!CustomCore.TypeMgrExtra.IsNut.Contains((PlantType)4058))
			{
				CustomCore.TypeMgrExtra.IsNut.Add((PlantType)4058);
			}
		}
		catch
		{
		}
		CustomCore.AddPlantAlmanacStrings(4058, "魅魔王菇", "<color=#FF66CC>令繁星于极乐地狱升起，是危险却又美丽</color>\n<color=#3D1400>作者：</color><color=#FF99FF>梧萱梦汐X、橙源是咸鱼</color>\n<color=#3D1400>配方：</color><color=red>杨桃魅惑菇 + 毁灭杨桃</color>\n<color=#3D1400>韧性：</color><color=red>300</color>\n<color=#3D1400>特性：</color>\n<color=red>①被啃咬时消耗30点血量魅惑僵尸，并使其发射大量极乐星星子弹</color>\n<color=red>②场上存在魅魔王菇时，每5秒会索敌场上的非魅惑僵尸，在其附近引发一次极乐魅惑爆炸，对爆炸范围3×3内的僵尸造成1800伤害；其中血量低于50%的僵尸有30%概率被魅惑，若未被魅惑则同样受到1800伤害</color>\n<color=red>③每5秒召唤极乐陨星，优先索敌场上最左边的非魅惑僵尸，对落点3×3范围内的僵尸造成300伤害并有30%魅惑其中血量低于50%的僵尸，并使其发射大量极乐星星子弹</color>\n<color=red>④召唤的极乐陨星在全场累积命中50只僵尸后，会让所有魅魔王菇同时进入「魔王」状态6.6s；场上只会存在一颗极乐陨星，且极乐陨星与其分裂的极乐星星子弹伤害会随场上魅魔王菇数量等比例提升</color>\n<color=#3D1400>「魔王」状态下的特性：</color>\n<color=red>①免疫啃咬，被啃咬时将僵尸转化为使魔，使其永久发射大量极乐星星子弹</color>\n<color=red>②每3秒召唤极乐陨星，优先索敌场上最左边的非魅惑僵尸，对落点3×3范围内的僵尸造成300伤害并有90%转化其中血量低于50%的僵尸为使魔，使其永久发射大量极乐星星子弹</color>\n<color=red>③转化的僵尸发射的极乐星星子弹攻击力提升100%，并同样受场上魅魔王菇数量加成</color>\n<color=red>④极乐陨星命中魅惑僵尸时也会使其发射大量极乐星星子弹</color>\n<color=red>⑤每5秒会为自身周围3×3范围内种植魅惑菇</color>\n<color=red>⑥魅惑/杀死僵尸会延长3/5s「魔王」状态</color>\n\n<color=#3D1400>词条：</color>\n<color=red>极乐幻想：可以永久维持「魔王」状态</color>\n<color=red>欢娱惨舒：魅惑僵尸受到伤害时会使最近的僵尸受到同等伤害</color>\n<color=#3D1400>连携词条：</color>\n<color=red>天坠狱生：魅帝召唤间隔缩短至5秒，魅惑僵尸血量攻击力提升至300%，魅魔王菇转换僵尸发射的极乐子弹攻击提升至150%，场上存在魅魔王菇时每15秒召唤一颗大型极乐陨星（优先索敌场上最左边的非魅惑僵尸），落地后在全场召唤魅惑究极僵尸；这些魅惑究极僵尸会发射大量极乐星星子弹，但仅在场上存在魅魔王菇时该效果才会持续生效</color>\n\n<color=#3D1400>宝开语：</color><color=#996633>与魅帝相对的王，一为天国，二为地狱，就连幻灭菇曾经都是她的部下，只不过之后幻灭菇出去单干了</color>\n");
	}

	private static void RegisterTravelBuffs()
	{
		try
		{
			BuffEuphoriaFantasyId = CustomCore.RegisterCustomBuff("极乐幻想：可以永久维持「魔王」状态", (BuffType)1, () => true, 0, (PlantType)4058, 1, 0);
			BuffJoyDamageLinkId = CustomCore.RegisterCustomBuff("欢娱惨舒：魅惑僵尸受到伤害时会使最近的僵尸受到同等伤害", (BuffType)1, () => true, 0, (PlantType)4058, 1, 0);
			BuffHeavenfallId = CustomCore.RegisterCustomBuff("天坠狱生：魅帝召唤间隔缩短至5秒，魅惑僵尸血量攻击力提升至300%，魅魔王菇转换僵尸发射的极乐子弹攻击提升至150%，每15秒召唤一颗大型极乐陨星，落地后在全场召唤魅惑究极僵尸", (BuffType)1, () => (UnityEngine.Object)(object)TravelStore.Instance != null && Lawnf.TravelAdvanced((AdvBuff)73) && Lawnf.TravelAdvanced((AdvBuff)74) && (BuffEuphoriaFantasyId < 0 || Lawnf.TravelAdvanced((AdvBuff)BuffEuphoriaFantasyId)) && (BuffJoyDamageLinkId < 0 || Lawnf.TravelAdvanced((AdvBuff)BuffJoyDamageLinkId)), 12000, (PlantType)4058, 1, 0);
		}
		catch (Exception ex)
		{
			Console.WriteLine("[SuccubusStarHypno] 注册词条失败: " + ex.Message);
		}
	}
}
