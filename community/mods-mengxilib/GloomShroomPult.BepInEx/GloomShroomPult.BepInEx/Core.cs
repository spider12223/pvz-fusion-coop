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

namespace GloomShroomPult.BepInEx;

[BepInPlugin("gloomshroompult.bepinex", "GloomShroomPult", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantId = 5155;

	public const int FusionGloomShroomId = 1070;

	public const int FusionMelonPultId = 32;

	public const int MaxHealth = 300;

	public const int SunCost = 225;

	public const float CardCooldown = 15f;

	public const int AttackDamage = 200;

	public const float AttackIntervalSeconds = 1.5f;

	public const float MeleeDetectRadius = 3f;

	public const int GloomParticleId = 37;

	public const int BulletGloomBurstCount = 4;

	public const int BulletAreaGridRange = 1;

	public const float BulletGloomBurstInterval = 0.2f;

	public const int GloomSpraySoundId = 1;

	public const float GloomSpraySoundVolume = 0.5f;

	public const float GloomSpraySoundPitch = 1f;

	public static readonly BulletType BulletTypeId = (BulletType)51551;

	public static ManualLogSource PluginLogger { get; private set; }

	public override void Load()
	{
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Expected I4, but got Unknown
		PluginLogger = Log;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<GloomShroomPultBehaviour>();
		ClassInjector.RegisterTypeInIl2Cpp<GloomShroomPultAnimBridge>();
		ClassInjector.RegisterTypeInIl2Cpp<GloomShroomPultBulletTag>();
		ClassInjector.RegisterTypeInIl2Cpp<GloomShroomPultBurstRunner>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "gloomshroompult" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			Log.LogError("[GloomShroomPult] 无法加载内嵌 AssetBundle：gloomshroompult");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("GloomShroomPultPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("GloomShroomPultPreview");
		GameObject asset3 = assetBundle.GetAsset<GameObject>("Bullet_gloomshroompult");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[GloomShroomPult] AssetBundle 中需包含 GloomShroomPultPrefab、GloomShroomPultPreview");
			return;
		}
		if (asset3 == null)
		{
			Log.LogError("[GloomShroomPult] AssetBundle 中需包含 Bullet_gloomshroompult");
			return;
		}
		CustomCore.RegisterCustomBullet<Bullet_cabbage, GloomShroomPultBulletTag>(BulletTypeId, asset3);
		List<(int, int)> fusions = new List<(int, int)>
		{
			(1070, 32),
			(32, 1070)
		};
		CustomCore.RegisterCustomPlant<GloomShroom, GloomShroomPultBehaviour>(5155, asset, asset2, fusions, 1.5f, 0f, 200, 300, 15f, 225);
		CustomCore.AddPlantAlmanacStrings(5155, "忧郁菇投手", "<color=#3D1400>作者：</color><color=red>梧萱梦汐X、碧蓝天空</color>\n<color=#3D1400>阳光：</color><color=red>225</color>\n<color=#3D1400>卡槽冷却：</color><color=red>15 秒</color>\n<color=#3D1400>韧性：</color><color=red>300</color>\n<color=#3D1400>伤害：</color><color=red>200</color>\n<color=#3D1400>融合配方：</color><color=red>忧郁菇 + 西瓜投手</color>\n\n<color=#3D1400>特点：</color>\n<color=red>自身周围有僵尸时向周围喷射烟雾；\n周围无僵尸且前方有目标时投掷子弹，小概率连射四次，子弹命中后向周围喷射烟雾。</color>");
		ManualLogSource log = Log;
		bool isEnabled = true;
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(40, 2, ref isEnabled);
		if (isEnabled)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[GloomShroomPult] 已加载 PlantID=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(5155);
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral(" BulletID=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted((int)BulletTypeId);
		}
		log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
	}

	static Core()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
	}
}
