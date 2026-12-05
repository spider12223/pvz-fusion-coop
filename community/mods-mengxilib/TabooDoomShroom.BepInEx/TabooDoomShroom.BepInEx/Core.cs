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

namespace TabooDoomShroom.BepInEx;

[BepInPlugin("taboo.doomshroom", "TabooDoomShroom", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantId = 5135;

	public static ManualLogSource PluginLogger { get; private set; }

	public override void Load()
	{
		PluginLogger = Log;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<TabooDoomShroomBehaviour>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "taboodoomshroom" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			Log.LogError("[TabooDoomShroom] 无法加载内嵌 AssetBundle：taboodoomshroom");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("TabooDoomShroomPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("TabooDoomShroomPreview");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[TabooDoomShroom] AssetBundle 中缺少 TabooDoomShroomPrefab / TabooDoomShroomPreview");
			return;
		}
		CustomCore.RegisterCustomPlant<DoomShroom, TabooDoomShroomBehaviour>(5135, asset, asset2, new List<(int, int)>(), 1.5f, 0f, 99999999, 300, 200f, 200);
		CustomCore.RegisterCustomCardToColorfulCards((PlantType)5135);
		CustomCore.AddPlantAlmanacStrings(5135, $"禁忌毁灭菇（{5135}）", "<color=#3D1400>以禁忌之名，将场上杂兵与灰烬、弹坑一并写进终局</color>\n\n<color=#3D1400>作者：</color><color=red>梧萱梦汐X</color>\n<color=#955300>阳光：</color><color=red>200</color>\n<color=#955300>冷却：</color><color=red>200 秒</color>\n\n<color=#3D1400>特点：</color><color=red>彩卡，种植后释放爆炸，秒杀全场除僵王外的所有僵尸，并在每个僵尸的位置释放一次毁灭菇爆炸并留下毁灭菇坑洞。</color>");
		ManualLogSource log = Log;
		bool isEnabled = true;
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(30, 1, ref isEnabled);
		if (isEnabled)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[TabooDoomShroom] 已加载，PlantID=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(5135);
		}
		log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
	}
}
