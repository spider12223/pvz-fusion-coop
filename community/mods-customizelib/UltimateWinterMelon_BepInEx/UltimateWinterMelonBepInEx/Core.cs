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

namespace UltimateWinterMelonBepInEx;

[BepInPlugin("salmon.ultimatewintermelon", "UltimateWinterMelon", "1.0")]
public class Core : BasePlugin
{
	public static GameObject ultimateWinterMelonParticlePrefab;

	public override void Load()
	{
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Console.OutputEncoding = Encoding.UTF8;
			HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly(), (string)null);
			AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "ultimatewintermelon");
			ultimateWinterMelonParticlePrefab = Extensions.GetAsset<GameObject>(assetBundle, "UltimateWinterMelonParicle");
			ClassInjector.RegisterTypeInIl2Cpp<UltimateWinterMelon>();
			ClassInjector.RegisterTypeInIl2Cpp<Bullet_ultimateWinterMelon>();
			ClassInjector.RegisterTypeInIl2Cpp<ZombieIceExtension>();
			CustomCore.RegisterCustomBullet<Bullet_winterMelon, Bullet_ultimateWinterMelon>((BulletType)Bullet_ultimateWinterMelon.Bullet_ID, Extensions.GetAsset<GameObject>(assetBundle, "Bullet_ultimateWinterMelonPrefab"));
			CustomCore.RegisterCustomPlant<WinterMelon, UltimateWinterMelon>(UltimateWinterMelon.PlantID, Extensions.GetAsset<GameObject>(assetBundle, "UltimateWinterMelonPrefab"), Extensions.GetAsset<GameObject>(assetBundle, "UltimateWinterMelonPreview"), new List<(int, int)>
			{
				(1116, 1214),
				(1214, 1116)
			}, 3f, 0f, 300, 300, 0f, 700);
			CustomCore.AddPlantAlmanacStrings(UltimateWinterMelon.PlantID, $"究极超时空西瓜投手({UltimateWinterMelon.PlantID})", "极寒与时空之力，僵尸越多，僵尸越少。\n\n<color=#3D1400>贴图作者：@林秋-AutumnLin</color>\n<color=#3D1400>伤害：</color><color=red>300*2/3秒</color>\n<color=#3D1400>融合配方：</color><color=red>超时空毁灭菇+冰瓜</color>\n<color=#3D1400>特点：</color><color=red>铁植物。子弹对一类防具的僵尸造成3倍伤害，攻击施加寒冷状态，对冻结状态的僵尸伤害x4。命中的僵尸有10%概率击退三格或者传送到本行最右侧。每次攻击有概率开大，开大时将子弹投掷到天上，在本行的每个僵尸降下1～3个超时空西瓜，初始概率为10%，每次攻击增加5%概率，开大后重置为10%，如果开大时本行没有僵尸则不重置开大概率。</color>\n<color=#3D1400>词条1：</color><color=red>凛冬将至：究极超时空西瓜投手每次攻击都会对攻击范围内的僵尸造成1点极冻值。</color>\n<color=#3D1400>词条2：</color><color=red>白洞：开大时有10%概率让本行所有僵尸移到本行最右侧，大招的子弹伤害×2。</color>\n<color=#3D1400>极冻值：</color><color=red>极冻值上限为75层。每拥有1层极冻值，僵尸减速5%，最低速度为30%。当僵尸拥有50层极冻值时，超时空西瓜将额外造成僵尸当前所有生命值的5%的伤害。当僵尸拥有75层极冻值时，超时空西瓜将额外造成僵尸当前所有生命值的15%的伤害。当僵尸减速效果消失时，极冻值归0。</color>\n\n<color=#3D1400>他诞生于宇宙的终焉，踏着时间的逆流溯游而行。他目睹了常人无法想象的奇景——文明的余烬重燃为璀璨的星火；散落的梦境碎片重新拼凑成完整的画卷；末日的灰烬倒卷回创世的黎明。而此刻，他将以这趟逆行之旅，将终焉的轨迹引向命定的彼岸。</color>");
			CustomCore.TypeMgrExtra.IsIcePlant.Add((PlantType)UltimateWinterMelon.PlantID);
			CustomCore.TypeMgrExtra.IsMagnetPlants.Add((PlantType)UltimateWinterMelon.PlantID);
			CustomCore.AddUltimatePlant((PlantType)UltimateWinterMelon.PlantID);
			UltimateWinterMelon.Buff1 = ((BuffID)(CustomCore.RegisterCustomBuff("凛冬将至：究极超时空西瓜对命中的僵尸附带1层极冻值。", (BuffType)1, (Func<bool>)(() => GameExtensions.ObjectExist<UltimateWinterMelon>(Board.Instance)), 5000, (PlantType)UltimateWinterMelon.PlantID, 1, default(BuffBgType))));
			UltimateWinterMelon.Buff2 = ((BuffID)(CustomCore.RegisterCustomBuff("白洞：开大时有10%概率让本行所有僵尸移到本行最右侧，大招的子弹伤害×2。", (BuffType)1, (Func<bool>)(() =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				//IL_0005: Unknown result type (might be due to invalid IL or missing references)
				return Lawnf.TravelAdvanced((AdvBuff)(UltimateWinterMelon.Buff1));
			}), 5000, (PlantType)UltimateWinterMelon.PlantID, 1, default(BuffBgType))));
			CustomCore.AddUltimatePlant((PlantType)UltimateWinterMelon.PlantID);
		}
		catch (Exception)
		{
		}
	}
}
