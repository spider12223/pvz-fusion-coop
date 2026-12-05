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

namespace VolcanicRockFume.BepInEx;

[BepInPlugin("salmon.volcanicrockfume", "VolcanicRockFume", "1.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<VolcanicRockFume>();
		ClassInjector.RegisterTypeInIl2Cpp<LavaSporeDebuff>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "volcanicrockfume" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		CustomCore.RegisterCustomPlant<FireFume, VolcanicRockFume>(VolcanicRockFume.PlantID, assetBundle.GetAsset<GameObject>("VolcanicRockFumePrefab"), assetBundle.GetAsset<GameObject>("VolcanicRockFumePreview"), new List<(int, int)>
		{
			(1193, 1179),
			(1179, 1193)
		}, 1.5f, 0f, 300, 300, 0f, 750);
		CustomCore.AddPlantAlmanacStrings(VolcanicRockFume.PlantID, "火山岩大喷菇", "喷射附着熔岩孢子的高温孢子云，对前方四格造成范围伤害并施加红温状态。\n\n<color=#3D1400>伤害：</color><color=red>300 / 1.5 秒</color>\n<color=#3D1400>作者：</color><color=red>梧萱梦汐X、Dawgness_MF、NVAT、残破-樱流伞</color>\n<color=#3D1400>特点：</color><color=red>攻击对前方四格造成范围伤害，施加红温状态并附着熔岩孢子（每秒150伤害，持续6秒，无法与寒冰状态共存）；攻击会积攒能量，达到20点后进入持续攻击状态，攻速提高10倍，持续10秒（持续攻击期间不叠加能量）。</color>\n<color=#3D1400>融合配方：</color><color=red>火焰大喷菇 + 樱桃辣椒</color>\n\n<color=#3D1400>词条1 - 活火山：</color><color=red>攻击范围提升至一整行，攻击速度×3；持续攻击的持续时间提升至15秒且只需要15点能量。</color>\n<color=#3D1400>词条2 - 易爆品：</color><color=red>对持有熔岩孢子的僵尸造成伤害时，会额外在该僵尸位置触发一次樱桃子弹爆炸。</color>\n\n<color=#3D1400>宝开语：</color><color=red>作为究极火神弹弹菇的朋友，火山岩大喷菇同样精通于火焰和爆发。但不同的是，火山岩大喷菇更喜欢在平时的攻击里积攒能量，并在一个时间突然爆发出来。据他所说，这是在将攻击产生的动能和热能转化为其他能量来给僵尸们来个狠的。“你们不觉得这很浪漫吗？”火山岩大喷菇经常这么问道，但周围的植物都认为他只是“火山喷发”了。</color>");
		VolcanicRockFume.BuffHotVolcano = BuffCompat.RegisterCustomBuff("活火山：火山岩大喷菇攻击范围提升至一整行，攻击速度×3，持续攻击时间+5秒且只需15点能量触发。", (BuffType)1, () => (Object)(object)Board.Instance != null && Board.Instance.ObjectExist<VolcanicRockFume>(), 5000, (PlantType)VolcanicRockFume.PlantID, 1, BuffBgType.Night, (ZombieType)(-1), 419001, (PlantType)(-1), addProbability: false);
		VolcanicRockFume.BuffExplosive = BuffCompat.RegisterCustomBuff("易爆品：火山岩大喷菇对持有熔岩孢子的僵尸造成伤害时，在其位置触发一次樱桃爆炸。", (BuffType)1, () => (Object)(object)Board.Instance != null && Board.Instance.ObjectExist<VolcanicRockFume>(), 5000, (PlantType)VolcanicRockFume.PlantID, 1, BuffBgType.Night, (ZombieType)(-1), 419002, (PlantType)(-1), addProbability: false);
		CustomCore.TypeMgrExtra.IsFirePlant.Add((PlantType)VolcanicRockFume.PlantID);
	}
}
