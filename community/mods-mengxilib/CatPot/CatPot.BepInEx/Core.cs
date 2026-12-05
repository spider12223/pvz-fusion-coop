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

namespace CatPot.BepInEx;

[BepInPlugin("CatPot.BepInEx", "CatPot", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantId = 5145;

	public const int CattailId = 1067;

	public const int FlowerPotId = 27;

	public const int MaxHealth = 300;

	public const int SunCost = 175;

	public const float CardCooldown = 40f;

	public const float AttackIntervalSeconds = 1.5f;

	public const float AttackIntervalStarGlimmerSeconds = 0.5f;

	public const int AttackDamagePerSpike = 20;

	public const int StarGlimmerRollPercent = 10;

	public const int StrikeDamageCellMaxMulNormal = 10;

	public const int StrikeDamageCellMaxMulStarGlimmer = 30;

	public const int StrikeDamageNonStarCap = 2000;

	public const float StackedPlantAttackCooldownBoostPerSecond = 0.4f;

	public const BulletType CatPotBulletType = (BulletType)37;

	public const BulletMoveWay CatPotOwnBulletMoveWay = (BulletMoveWay)3;

	public const string AnimatorShootTriggerName = "shoot";

	public const float InstanceVisualScale = 0.86f;

	public override void Load()
	{
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<CatPotComponent>();
		ClassInjector.RegisterTypeInIl2Cpp<CatPotAnimBridge>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "catpot" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			Log.LogError("[CatPot] 嵌入资源 catpot 加载失败。");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("CatPotPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("CatPotPreview");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[CatPot] 缺少 CatPotPrefab 或 CatPotPreview。");
			return;
		}
		List<(int, int)> fusions = new List<(int, int)>
		{
			(1067, 27),
			(27, 1067)
		};
		CustomCore.RegisterCustomPlant<Pot, CatPotComponent>(5145, asset, asset2, fusions, 1.5f, 0f, 20, 300, 40f, 175);
		if (!CustomCore.TypeMgrExtra.IsPot.Contains((PlantType)5145))
		{
			CustomCore.TypeMgrExtra.IsPot.Add((PlantType)5145);
		}
		CustomCore.AddPlantAlmanacStrings(5145, "猫砂盆", "作者：梧萱梦汐X\n\n<color=#3D1400>韧性：</color><color=red>300</color>\n<color=#3D1400>价格：</color><color=red>175</color>\n<color=#3D1400>冷却：</color><color=red>40秒</color>\n<color=#3D1400>自身基础攻击力：</color><color=red>20</color>\n\n<color=#3D1400>伤害：</color><color=red>本格内「最高攻击」植物的攻击力 × 10（星辉×30）/ 约 1.5 秒两发（星辉 0.5 秒两发）</color>\n<color=#3D1400>融合：</color><color=red>猫尾草 + 花盆</color>\n\n<color=#3D1400>特点：</color>\n<color=red>①花盆类，本体全场索敌射击，种植 10% 概率星辉</color>\n<color=red>②种在本盆同格上的植物攻速提升，猫砂盆子弹伤害 = 本格最高攻击 ×10（星辉×30）</color>\n<color=red>③单发子弹伤害上限：2000（星辉无上限）</color>");
		Log.LogInfo("[CatPot] 插件加载完成。");
	}
}
