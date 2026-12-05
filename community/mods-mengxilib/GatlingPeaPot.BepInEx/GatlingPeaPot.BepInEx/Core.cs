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

namespace GatlingPeaPot.BepInEx;

[BepInPlugin("gatlingpeapot.bepinex", "GatlingPeaPot", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantId = 5156;

	public const int FlowerPotId = 27;

	public const int GatlingPeaId = 1032;

	public const int MaxHealth = 300;

	public const int SunCost = 225;

	public const float CardCooldown = 25f;

	public const int AttackDamage = 20;

	public const float AttackIntervalSeconds = 1.5f;

	public const float PrefabRootScaleMultiplier = 1.4f;

	public const float StackedPlantAttackCooldownBoostPerSecond = 0.4f;

	public const BulletType BulletType = (BulletType)0;

	public const BulletMoveWay BulletMoveWay = (BulletMoveWay)0;

	public const string AnimatorShootTriggerName = "shoot";

	public override void Load()
	{
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<GatlingPeaPotComponent>();
		ClassInjector.RegisterTypeInIl2Cpp<GatlingPeaPotAnimBridge>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "gatlingpeapot" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			Log.LogError("[GatlingPeaPot] 嵌入资源 gatlingpeapot 加载失败。");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("GatlingPeaPotPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("GatlingPeaPotPreview");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[GatlingPeaPot] 缺少 GatlingPeaPotPrefab 或 GatlingPeaPotPreview。");
			return;
		}
		MulRootScale(asset, 1.4f);
		List<(int, int)> fusions = new List<(int, int)>
		{
			(27, 1032),
			(1032, 27)
		};
		CustomCore.RegisterCustomPlant<Pot, GatlingPeaPotComponent>(5156, asset, asset2, fusions, 1.5f, 0f, 20, 300, 25f, 225);
		if (!CustomCore.TypeMgrExtra.IsPot.Contains((PlantType)5156))
		{
			CustomCore.TypeMgrExtra.IsPot.Add((PlantType)5156);
		}
		CustomCore.AddPlantAlmanacStrings(5156, "机枪花盆", "<color=#3D1400>作者：</color><color=red>梧萱梦汐X、碧蓝天空</color>\n\n<color=#3D1400>阳光：</color><color=red>225</color>\n<color=#3D1400>卡槽冷却：</color><color=red>25 秒</color>\n<color=#3D1400>韧性：</color><color=red>300</color>\n<color=#3D1400>自身攻击力：</color><color=red>20</color>\n<color=#3D1400>融合：</color><color=red>花盆 + 机枪射手</color>\n\n<color=#3D1400>特点：</color>\n<color=red>① 花盆</color>\n<color=red>② 向右发射4发豌豆，伤害为本格最高攻击力植物的攻击力</color>\n<color=red>③ 上方植物攻速提升</color>");
		ManualLogSource log = Log;
		bool isEnabled = true;
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(28, 1, ref isEnabled);
		if (isEnabled)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[GatlingPeaPot] 已加载 PlantID=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(5156);
		}
		log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
	}

	private static void MulRootScale(GameObject go, float factor)
	{
		go.transform.localScale *= factor;
	}
}
