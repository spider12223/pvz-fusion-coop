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

namespace IceSunShroom.BepInEx;

[BepInPlugin("icesunshroom.bepinex", "IceSunShroom", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantId = 5140;

	public const int FusionSunShroomId = 1031;

	public const int FusionIceShroomId = 10;

	public static ManualLogSource PluginLogger { get; private set; }

	public override void Load()
	{
		PluginLogger = Log;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<IceSunShroomBehaviour>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "icesunshroom" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			Log.LogError("[IceSunShroom] 无法加载内嵌 AssetBundle：icesunshroom");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("IceSunShroomPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("IceSunShroomPreview");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[IceSunShroom] AssetBundle 中需包含 IceSunShroomPrefab、IceSunShroomPreview");
			return;
		}
		List<(int, int)> fusions = new List<(int, int)>
		{
			(1031, 10),
			(10, 1031)
		};
		CustomCore.RegisterCustomPlant<IceShroom, IceSunShroomBehaviour>(5140, asset, asset2, fusions, 0f, 0f, 0, 300, 80f, 200);
		CustomCore.AddPlantAlmanacStrings(5140, "寒光菇", "<color=#3D1400>作者：</color><color=red>梧萱梦汐X</color>\n\n<color=#3D1400>阳光：</color><color=red>200</color>\n<color=#3D1400>卡槽冷却：</color><color=red>80 秒</color>\n<color=#3D1400>融合配方：</color><color=red>阳光菇 + 寒冰菇</color>\n<color=#3D1400>特点：</color><color=red>种植消失释放寒冰菇效果，并在每个僵尸所在格生产15阳光。</color>");
		ManualLogSource log = Log;
		bool isEnabled = true;
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(27, 1, ref isEnabled);
		if (isEnabled)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[IceSunShroom] 已加载，PlantID=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(5140);
		}
		log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
	}
}
