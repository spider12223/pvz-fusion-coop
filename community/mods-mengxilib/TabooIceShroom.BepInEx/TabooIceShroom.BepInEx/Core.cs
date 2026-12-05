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

namespace TabooIceShroom.BepInEx;

[BepInPlugin("tabooiceshroom.bepinex", "TabooIceShroom", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantId = 5164;

	public const float GlobalFreezeSeconds = 30f;

	public const float GraveAreaFreezeSeconds = 4f;

	public const float GraveAuraTickSeconds = 0.5f;

	public const float GraveAuraColdDurationSeconds = 3f;

	public const int GraveAuraColdLevel = 1;

	public const int MaxHealth = 300;

	public const int SunCost = 0;

	public const float CardCooldown = 80f;

	public static readonly Color IceGraveTintMultiplier = new Color(0.22f, 0.32f, 0.55f, 1f);

	public static ManualLogSource PluginLogger { get; private set; }

	public override void Load()
	{
		PluginLogger = Log;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<TabooIceShroomBehaviour>();
		ClassInjector.RegisterTypeInIl2Cpp<TabooIceGraveMarker>();
		ClassInjector.RegisterTypeInIl2Cpp<TabooIceGraveAuraRunner>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "tabooiceshroom" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			Log.LogError("[TabooIceShroom] 无法加载内嵌 AssetBundle：tabooiceshroom");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("TabooIceShroomPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("TabooIceShroomPreview");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[TabooIceShroom] AssetBundle 中需包含 TabooIceShroomPrefab、TabooIceShroomPreview");
			return;
		}
		List<(int, int)> fusions = new List<(int, int)>();
		CustomCore.RegisterCustomPlant<IceShroom, TabooIceShroomBehaviour>(5164, asset, asset2, fusions, 0f, 0f, 0, 300, 80f, 0);
		CustomCore.RegisterCustomCardToColorfulCards((PlantType)5164);
		CustomCore.AddPlantAlmanacStrings(5164, "禁忌寒冰菇", "<color=#3D1400>作者：</color><color=red>梧萱梦汐X</color>\n\n<color=#3D1400>阳光：</color><color=red>0</color>\n<color=#3D1400>卡槽冷却：</color><color=red>80 秒</color>\n<color=#3D1400>韧性：</color><color=red>300</color>\n\n<color=#3D1400>特点：</color><color=red>彩卡。种植后释放寒冰菇效果，冻结全场僵尸 " + 30f + " 秒，并使场上僵尸获得亡语：死亡时在附近生成寒冰墓碑；寒冰墓碑在场期间对周围 3×3 僵尸持续施加寒冷效果，被破坏或消失后释放寒冰菇冻结效果。</color>");
		ManualLogSource log = Log;
		bool isEnabled = true;
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(29, 1, ref isEnabled);
		if (isEnabled)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[TabooIceShroom] 已加载 PlantID=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(5164);
		}
		log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
	}
}
