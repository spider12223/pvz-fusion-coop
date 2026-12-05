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

namespace IceShroomKing.BepInEx;

[BepInPlugin("iceshroomking.bepinex", "IceShroomKing", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantId = 5139;

	public const float RegisteredCardCdSeconds = 25f;

	public static ManualLogSource PluginLogger { get; private set; }

	public override void Load()
	{
		PluginLogger = Log;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<IceShroomKingBehaviour>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "iceshroomking" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			Log.LogError("[IceShroomKing] 无法加载内嵌 AssetBundle：iceshroomking");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("IceShroomKingPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("IceShroomKingPreview");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[IceShroomKing] AssetBundle 中需包含 IceShroomKingPrefab、IceShroomKingPreview");
			return;
		}
		List<(int, int)> fusions = new List<(int, int)>();
		CustomCore.RegisterCustomPlant<IceShroom, IceShroomKingBehaviour>(5139, asset, asset2, fusions, 0f, 0f, 0, 300, 25f, 325);
		CustomCore.RegisterCustomCardToColorfulCards((PlantType)5139);
		CustomCore.AddPlantAlmanacStrings(5139, "寒冰菇王", "<color=#3D1400>作者：</color><color=red>梧萱梦汐X</color>\n\n<color=#3D1400>阳光：</color><color=red>325</color>\n<color=#3D1400>卡槽冷却：</color><color=red>25 秒</color><color=#3D1400>（局内每次发动技能后 +25 秒）</color>\n<color=#3D1400>特点：</color><color=red>彩卡，种植释放寒冰菇效果，并为全场僵尸附加 1000 冻结值，同时清除场上除寒冰菇王外的所有卡槽冷却，寒冰菇王重新进入冷却，本局此后寒冰菇王卡槽冷却每次增加25 秒。</color>");
		ManualLogSource log = Log;
		bool isEnabled = true;
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(28, 1, ref isEnabled);
		if (isEnabled)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[IceShroomKing] 已加载，PlantID=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(5139);
		}
		log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
	}
}
