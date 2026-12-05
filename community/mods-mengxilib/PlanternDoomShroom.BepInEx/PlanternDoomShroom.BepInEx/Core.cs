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

namespace PlanternDoomShroom.BepInEx;

[BepInPlugin("plantern.doomshroom", "PlanternDoomShroom", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantId = 5157;

	public const int DoomShroomId = 11;

	public const int TriplePlanternId = 1379;

	public const int PlanternId = 20;

	public const int ExplosionAshDamage = 5400;

	public const int LightLevelBonus = 3;

	public const float LightAttackBonusPerLevel = 0.5f;

	public const int DoomExplosionParticleId = 98;

	public const int DoomExplosionSoundId = 41;

	public const float DoomExplosionSoundVolume = 1.8f;

	public const int MaxHealth = 300;

	public const int SunCost = 200;

	public const float CardCooldown = 80f;

	public static ManualLogSource PluginLogger { get; private set; }

	public override void Load()
	{
		PluginLogger = Log;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<PlanternDoomShroomBehaviour>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "planterndoomshroom" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			Log.LogError("[PlanternDoomShroom] 无法加载内嵌 AssetBundle：planterndoomshroom");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("PlanternDoomShroomPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("PlanternDoomShroomPreview");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[PlanternDoomShroom] AssetBundle 中缺少 PlanternDoomShroomPrefab / PlanternDoomShroomPreview");
			return;
		}
		List<(int, int)> fusions = new List<(int, int)>
		{
			(11, 1379),
			(1379, 11)
		};
		CustomCore.RegisterCustomPlant<DoomShroom, PlanternDoomShroomBehaviour>(5157, asset, asset2, fusions, 1.5f, 0f, 5400, 300, 80f, 200);
		CustomCore.AddPlantAlmanacStrings(5157, "路灯毁灭菇", "<color=#3D1400>作者：</color><color=red>梧萱梦汐X</color>\n\n<color=#3D1400>阳光：</color><color=red>200</color>\n<color=#3D1400>卡槽冷却：</color><color=red>80 秒</color>\n<color=#3D1400>韧性：</color><color=red>300</color>\n<color=#3D1400>融合：</color><color=red>毁灭菇 + 三线路灯花</color>\n\n<color=#3D1400>特点：</color><color=red>爆炸后对全场僵尸造成 5400 灰烬伤害，不留坑洞；全场光照等级 +3（本局持续）,本局永久照亮雾霾；为全场合成路径中任意环节含路灯花的植物提供当前场上光照等级×0.5的攻击力加成。</color>");
		ManualLogSource log = Log;
		bool isEnabled = true;
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(33, 1, ref isEnabled);
		if (isEnabled)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[PlanternDoomShroom] 已加载 PlantID=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(5157);
		}
		log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
	}
}
