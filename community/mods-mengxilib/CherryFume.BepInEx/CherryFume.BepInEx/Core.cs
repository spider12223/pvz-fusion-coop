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

namespace CherryFume.BepInEx;

[BepInPlugin("cherryfume.bepinex", "CherryFume", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantId = 5179;

	public const int FusionFumeShroomId = 7;

	public const int FusionCherryBombId = 2;

	public const int MaxHealth = 300;

	public const int SunCost = 250;

	public const float CardCooldown = 15f;

	public const int AttackDamage = 60;

	public const float AttackIntervalSeconds = 1.5f;

	public const float ForwardRangeWorldX = 7f;

	public const int SprayReachTiles = 6;

	public const int FumeShroomShootSoundId = 58;

	public const float FumeShootSoundVolume = 0.5f;

	public const float FumeShootSoundPitch = 1f;

	public const float SprayTravelSeconds = 0.6f;

	public const int SpraySegmentCount = 6;

	public const float SpraySpreadYOffset = 0.28f;

	public const float SprayFarScaleMultiplier = 1.35f;

	public const float CherrySporeDurationSeconds = 3f;

	public const int DeathExplosionDamage = 200;

	public const int PlantDeathExplosionDamage = 1800;

	public static ManualLogSource PluginLogger { get; private set; }

	public static GameObject SprayPrefabTemplate { get; private set; }

	public override void Load()
	{
		PluginLogger = Log;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<CherryFumeComponent>();
		ClassInjector.RegisterTypeInIl2Cpp<CherrySporeDebuff>();
		ClassInjector.RegisterTypeInIl2Cpp<CherryFumeSprayMover>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "cherryfume" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			Log.LogError("[CherryFume] 无法加载内嵌 AssetBundle：cherryfume");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("CherryFumePrefab");
		GameObject preview = assetBundle.GetAsset<GameObject>("CherryFumePreview") ?? asset;
		SprayPrefabTemplate = assetBundle.GetAsset<GameObject>("CherryFume");
		if (asset == null)
		{
			Log.LogError("[CherryFume] Bundle 需含 CherryFumePrefab");
			return;
		}
		if (SprayPrefabTemplate == null)
		{
			Log.LogWarning("[CherryFume] Bundle 未找到 CherryFume 喷雾预制体，攻击特效可能缺失");
		}
		List<(int, int)> fusions = new List<(int, int)>
		{
			(7, 2),
			(2, 7)
		};
		CherryFumePlantUtil.ResolveShootTransform((Plant)(((object)asset.GetComponent<Plant>()) ?? ((object)asset.GetComponent<FumeShroom>())));
		CustomCore.RegisterCustomPlant<FumeShroom, CherryFumeComponent>(5179, asset, preview, fusions, 1.5f, 0f, 60, 300, 15f, 250);
		CustomCore.AddPlantAlmanacStrings(5179, $"樱桃大喷菇({5179})", "樱桃大喷菇\n\n<color=#3D1400>作者：</color><color=red>梧萱梦汐X</color>\n<color=#3D1400>价格：</color><color=red>250</color>\n<color=#3D1400>韧性：</color><color=red>300</color>\n<color=#3D1400>冷却：</color><color=red>15 秒</color>\n<color=#3D1400>伤害：</color><color=red>60 / 1.5 秒</color>\n<color=#3D1400>特点：</color><color=red>每 1.5 秒向右喷射樱桃孢子云，对前方四格内僵尸造成 60 伤害并施加【樱桃孢子】（深红色，持续 3 秒）。处于【樱桃孢子】的僵尸死亡时，在原地触发 3×3 樱桃爆炸，对范围内僵尸造成 200 伤害。自身死亡时触发 1800 伤害的樱桃爆炸。</color>\n<color=#3D1400>融合配方：</color><color=red>大喷菇 + 樱桃炸弹</color>");
		ManualLogSource log = Log;
		bool isEnabled = true;
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(25, 1, ref isEnabled);
		if (isEnabled)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[CherryFume] 已加载，PlantId=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(5179);
		}
		log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
	}
}
