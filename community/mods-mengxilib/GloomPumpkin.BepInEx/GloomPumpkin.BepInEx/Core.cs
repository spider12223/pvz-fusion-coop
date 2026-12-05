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

namespace GloomPumpkin.BepInEx;

[BepInPlugin("gloompumpkin.bepinex", "GloomPumpkin", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantId = 5165;

	public const int FusionGloomShroomId = 1070;

	public const int FusionPumpkinId = 24;

	public const int MaxHealth = 4000;

	public const int SunCost = 300;

	public const float CardCooldown = 50f;

	public const int AttackDamage = 200;

	public const float AttackIntervalSeconds = 1.5f;

	public const float MeleeDetectRadius = 3f;

	public const int GloomParticleId = 37;

	public const int BulletAreaGridRange = 1;

	public const int GloomSpraySoundId = 1;

	public const float GloomSpraySoundVolume = 0.5f;

	public const float GloomSpraySoundPitch = 1f;

	public static ManualLogSource PluginLogger { get; private set; }

	public override void Load()
	{
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		PluginLogger = Log;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<GloomPumpkinBehaviour>();
		ClassInjector.RegisterTypeInIl2Cpp<GloomPumpkinAnimBridge>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "gloompumpkin" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			Log.LogError("[GloomPumpkin] 无法加载内嵌 AssetBundle：gloompumpkin");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("GloomPumpkinPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("GloomPumpkinPreview");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[GloomPumpkin] AssetBundle 中需包含 GloomPumpkinPrefab、GloomPumpkinPreview");
			return;
		}
		List<(int, int)> fusions = new List<(int, int)>
		{
			(1070, 24),
			(24, 1070)
		};
		CustomCore.RegisterCustomPlant<GloomShroom, GloomPumpkinBehaviour>(5165, asset, asset2, fusions, 1.5f, 0f, 200, 4000, 50f, 300);
		GloomPumpkinPrefabSetup.PreparePrefab(asset);
		PlantType item = (PlantType)5165;
		if (!CustomCore.TypeMgrExtra.IsNut.Contains(item))
		{
			CustomCore.TypeMgrExtra.IsNut.Add(item);
		}
		if (!CustomCore.TypeMgrExtra.IsPumpkin.Contains(item))
		{
			CustomCore.TypeMgrExtra.IsPumpkin.Add(item);
		}
		CustomCore.AddPlantAlmanacStrings(5165, "忧郁南瓜壳", "<color=#3D1400>作者：</color><color=red>梧萱梦汐X</color>\n\n<color=#3D1400>阳光：</color><color=red>300</color>\n<color=#3D1400>卡槽冷却：</color><color=red>50 秒</color>\n<color=#3D1400>韧性：</color><color=red>4000</color>\n<color=#3D1400>伤害：</color><color=red>200</color>\n<color=#3D1400>融合配方：</color><color=red>忧郁菇 + 南瓜</color>\n\n<color=#3D1400>特点：</color><color=red>南瓜类。自身周围 3×3 有僵尸时，向周围喷射四次烟雾攻击。</color>");
		ManualLogSource log = Log;
		bool isEnabled = true;
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(27, 1, ref isEnabled);
		if (isEnabled)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[GloomPumpkin] 已加载 PlantID=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(5165);
		}
		log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
	}
}
