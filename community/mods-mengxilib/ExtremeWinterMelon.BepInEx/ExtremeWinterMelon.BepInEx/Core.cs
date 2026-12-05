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

namespace ExtremeWinterMelon.BepInEx;

[BepInPlugin("extremewintermelon.bepinex", "ExtremeWinterMelon", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantId = 5154;

	public const int FusionIceShroomId = 10;

	public const int FusionWinterMelonId = 1116;

	public const int MaxHealth = 300;

	public const int SunCost = 350;

	public const float CardCooldown = 15f;

	public const int AttackDamage = 100;

	public const float AttackIntervalSeconds = 3f;

	public const int BulletFreezeLevelOnHit = 100;

	public const float FrozenBonusDamageRatio = 0.3f;

	public const float AuraTickSeconds = 1f;

	public const float AuraColdDurationSeconds = 3f;

	public const int AuraColdLevel = 1;

	public const int AuraDirectFreezeChancePercent = 20;

	public const float AuraDirectFreezeDurationSeconds = 4f;

	public static readonly BulletType BulletTypeId = (BulletType)51541;

	public static ManualLogSource PluginLogger { get; private set; }

	public override void Load()
	{
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Expected I4, but got Unknown
		PluginLogger = Log;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<ExtremeWinterMelonBehaviour>();
		ClassInjector.RegisterTypeInIl2Cpp<ExtremeWinterMelonBulletTag>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "extremewintermelon" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			Log.LogError("[ExtremeWinterMelon] 无法加载内嵌 AssetBundle：extremewintermelon");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("ExtremeWinterMelonPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("ExtremeWinterMelonPreview");
		GameObject asset3 = assetBundle.GetAsset<GameObject>("Bullet_extremewintermelon");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[ExtremeWinterMelon] AssetBundle 中需包含 ExtremeWinterMelonPrefab、ExtremeWinterMelonPreview");
			return;
		}
		if (asset3 == null)
		{
			Log.LogError("[ExtremeWinterMelon] AssetBundle 中需包含 Bullet_extremewintermelon");
			return;
		}
		CustomCore.RegisterCustomBullet<Bullet_winterMelon_ultimate, ExtremeWinterMelonBulletTag>(BulletTypeId, asset3);
		List<(int, int)> fusions = new List<(int, int)>
		{
			(10, 1116),
			(1116, 10)
		};
		CustomCore.RegisterCustomPlant<WinterMelon, ExtremeWinterMelonBehaviour>(5154, asset, asset2, fusions, 3f, 0f, 100, 300, 15f, 350);
		PlantType item = (PlantType)5154;
		if (!CustomCore.TypeMgrExtra.IsIcePlant.Contains(item))
		{
			CustomCore.TypeMgrExtra.IsIcePlant.Add(item);
		}
		CustomCore.AddPlantAlmanacStrings(5154, "极寒冰瓜投手", "<color=#3D1400>作者：</color><color=red>梧萱梦汐X、碧蓝天空</color>\n<color=#3D1400>阳光：</color><color=red>350</color>\n<color=#3D1400>卡槽冷却：</color><color=red>15 秒</color>\n<color=#3D1400>韧性：</color><color=red>300</color>\n<color=#3D1400>伤害：</color><color=red>100 / 3 秒</color>\n<color=#3D1400>融合配方：</color><color=red>寒冰菇 + 冰瓜</color>\n<color=#3D1400>特点：</color><color=red>投掷极寒冰瓜子弹；命中附加 100 点冻结值，若目标已处于冻结状态则额外造成其当前生命值 30% 的伤害；每秒对周围 3×3 范围内僵尸施加寒冷，并有 20% 概率直接冻结。</color>");
		ManualLogSource log = Log;
		bool isEnabled = true;
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(43, 2, ref isEnabled);
		if (isEnabled)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[ExtremeWinterMelon] 已加载 PlantID=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(5154);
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
