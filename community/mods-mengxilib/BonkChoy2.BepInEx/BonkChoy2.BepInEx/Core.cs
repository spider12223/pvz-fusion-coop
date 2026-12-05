using Il2Cpp;
using MelonLoader;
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

namespace BonkChoy2.BepInEx;

[BepInPlugin("bonkchoy2.bepinex", "BonkChoy2", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantId = 5182;

	public const int MaxHealth = 300;

	public const int SunCost = 150;

	public const float CardCooldown = 7.5f;

	public const int AttackRangeColumns = 2;

	public const int AttackDamage = 15;

	public const int SuperSkillDamage = 60;

	public const float AttackIntervalSeconds = 0.75f;

	public const string AnimatorShootTriggerName = "shoot";

	public const string AnimatorSuperSkillTriggerName = "superskill";

	public const int SuperSkillMoneyCost = 1000;

	public const int SuperSkillAreaGridRange = 1;

	public static ManualLogSource PluginLogger { get; private set; }

	public override void Load()
	{
		PluginLogger = Log;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<BonkChoyComponent>();
		ClassInjector.RegisterTypeInIl2Cpp<BonkChoyAnimBridge>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "bonkchoy" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			Log.LogError("[BonkChoy2] 无法加载内嵌 AssetBundle：bonkchoy");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("BonkChoyPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("BonkChoyPreview");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[BonkChoy2] Bundle 需含 BonkChoyPrefab、BonkChoyPreview");
			return;
		}
		BonkChoyPlantSetup.PreparePrefab(asset, asset2);
		List<(int, int)> fusions = new List<(int, int)>();
		CustomCore.RegisterCustomPlant<Plant, BonkChoyComponent>(5182, asset, asset2, fusions, 0.75f, 0f, 15, 300, 7.5f, 150);
		CustomCore.RegisterCustomCardToColorfulCards((PlantType)5182);
		CustomCore.AddPlantAlmanacStrings(5182, $"菜问（原版数值）({5182})", "<color=#3D1400>作者：</color><color=red>梧萱梦汐X</color>\n\n<color=#3D1400>价格：</color><color=red>150</color>\n<color=#3D1400>韧性：</color><color=red>300</color>\n<color=#3D1400>冷却：</color><color=red>7.5 秒</color>\n<color=#3D1400>伤害：</color><color=red>15 / 60</color>\n<color=#3D1400>特点：</color><color=red>彩卡。\n对左右 2 格及自身格的僵尸挥拳，每次仅攻击 1 个目标，造成 15 伤害；\n花费 1000 金钱立即释放连续拳击并回满血：吸引周围僵尸向自身聚拢，对 3×3 范围内所有僵尸造成多段 60 伤害。</color>");
		ManualLogSource log = Log;
		bool isEnabled = true;
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(24, 1, ref isEnabled);
		if (isEnabled)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[BonkChoy2] 已加载，PlantId=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(5182);
		}
		log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
	}
}
