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

namespace GarlicBoom.BepInEx;

[BepInPlugin("garlic.boom", "GarlicBoom", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantId = 5136;

	public static ManualLogSource PluginLogger { get; private set; }

	public override void Load()
	{
		PluginLogger = Log;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<GarlicBoomBehaviour>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "garlicboom" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			Log.LogError("[GarlicBoom] 无法加载内嵌 AssetBundle：garlicboom");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("CherryBombPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("CherryBombPreview");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[GarlicBoom] AssetBundle 中需包含 CherryBombPrefab、CherryBombPreview（与 M 版 Ideas Custom 一致）");
			return;
		}
		List<(int, int)> fusions = new List<(int, int)>
		{
			(2, 29),
			(29, 2)
		};
		CustomCore.RegisterCustomPlant<CherryBomb, GarlicBoomBehaviour>(5136, asset, asset2, fusions, 0f, 0f, 1800, 300, 50f, 175);
		CustomCore.AddPlantAlmanacStrings(5136, $"蒜香炸弹（{5136}）", "<color=#3D1400>爆炸并赋予僵尸蒜值</color>\n\n<color=#3D1400>作者：</color><color=red>梧萱梦汐X</color>\n<color=#3D1400>伤害：</color><color=red>1800</color>\n<color=#3D1400>特点：</color><color=red> 爆炸波及僵尸赋予5蒜值</color>\n<color=#3D1400>融合配方：</color><color=red>大蒜 + 樱桃炸弹</color>\n\n<color=#3D1400>这个炸弹怎么一股大蒜味？</color>");
		ManualLogSource log = Log;
		bool isEnabled = true;
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(25, 1, ref isEnabled);
		if (isEnabled)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[GarlicBoom] 已加载，PlantID=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(5136);
		}
		log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
	}
}
