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

namespace SichuanCabbagePult.BepInEx;

[BepInPlugin("sichuancabbagepult.bepinex", "SichuanCabbagePult", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantId = 5153;

	public const int FusionJalapenoId = 16;

	public const int FusionFireCabbagePultId = 1398;

	public const int MaxHealth = 300;

	public const int SunCost = 325;

	public const float CardCooldown = 30f;

	public const int AttackDamage = 1200;

	public const float AttackIntervalSeconds = 1.5f;

	public const int FireDamagePerFrame = 100;

	public const float FireDurationSeconds = 1.5f;

	public const int JalapenoRowChancePercent = 20;

	public const int JalapenoLineDamage = 1800;

	public const float BulletSpriteScale = 1.75f;

	public const float FireSpawnOffsetY = 0.45f;

	public static readonly BulletType BulletTypeId = (BulletType)51531;

	public static GameObject FirePrefabTemplate { get; private set; }

	public static ManualLogSource PluginLogger { get; private set; }

	public override void Load()
	{
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Expected I4, but got Unknown
		PluginLogger = Log;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<SichuanCabbagePultBehaviour>();
		ClassInjector.RegisterTypeInIl2Cpp<SichuanCabbagePultBulletTag>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "sichuancabbagepult" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			Log.LogError("[SichuanCabbagePult] 无法加载内嵌 AssetBundle：sichuancabbagepult");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("SichuanCabbagepultPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("SichuanCabbagepultPreview");
		GameObject asset3 = assetBundle.GetAsset<GameObject>("Bullet_sichuancabbagepult");
		FirePrefabTemplate = assetBundle.GetAsset<GameObject>("FirePrefab");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[SichuanCabbagePult] AssetBundle 中需包含 SichuanCabbagepultPrefab、SichuanCabbagepultPreview");
			return;
		}
		if (asset3 == null)
		{
			Log.LogError("[SichuanCabbagePult] AssetBundle 中需包含 Bullet_sichuancabbagepult");
			return;
		}
		if (FirePrefabTemplate == null)
		{
			Log.LogWarning("[SichuanCabbagePult] 未找到 FirePrefab，火焰格特效将跳过");
		}
		CustomCore.RegisterCustomBullet<Bullet_cabbage_fire, SichuanCabbagePultBulletTag>(BulletTypeId, asset3);
		List<(int, int)> fusions = new List<(int, int)>
		{
			(16, 1398),
			(1398, 16)
		};
		CustomCore.RegisterCustomPlant<Cabbage, SichuanCabbagePultBehaviour>(5153, asset, asset2, fusions, 1.5f, 0f, 1200, 300, 30f, 325);
		PlantType item = (PlantType)5153;
		if (!CustomCore.TypeMgrExtra.IsFirePlant.Contains(item))
		{
			CustomCore.TypeMgrExtra.IsFirePlant.Add(item);
		}
		CustomCore.AddPlantAlmanacStrings(5153, "川菜投手", "<color=#3D1400>作者：</color><color=red>梧萱梦汐X</color>\n\n<color=#3D1400>阳光：</color><color=red>325</color>\n<color=#3D1400>卡槽冷却：</color><color=red>30 秒</color>\n<color=#3D1400>韧性：</color><color=red>300</color>\n<color=#3D1400>伤害：</color><color=red>1200 / 1.5 秒</color>\n<color=#3D1400>融合配方：</color><color=red>火爆辣椒 + 火爆卷心菜投手</color>\n<color=#3D1400>特点：</color><color=red>投掷川菜子弹，命中僵尸后分裂为9个小的川菜子弹子弹命中僵尸后：对僵尸赋予红温效果，并在当格生成火焰（1.5 秒，每帧 100 伤害）， 20% 概率在本行释放一行火爆辣椒效果。</color>");
		ManualLogSource log = Log;
		bool isEnabled = true;
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(43, 2, ref isEnabled);
		if (isEnabled)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[SichuanCabbagePult] 已加载 PlantID=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(5153);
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
