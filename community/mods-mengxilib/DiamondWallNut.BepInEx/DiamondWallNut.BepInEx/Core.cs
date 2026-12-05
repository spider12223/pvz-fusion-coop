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

namespace DiamondWallNut.BepInEx;

[BepInPlugin("diamondwallnut.bepinex", "DiamondWallNut", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantId = 5152;

	public const int FusionWallNutId = 3;

	public const int FusionDiamondPotatoNutId = 234;

	public const int MaxHealth = 4000;

	public const int SunCost = 400;

	public const float CardCooldown = 30f;

	public const int DamageCapPerHit = 10;

	public const int DamagePerDiamondDrop = 500;

	public static ManualLogSource PluginLogger { get; private set; }

	public override void Load()
	{
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		PluginLogger = Log;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<DiamondWallNutBehaviour>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "diamondwallnut" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			Log.LogError("[DiamondWallNut] 无法加载内嵌 AssetBundle：diamondwallnut");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("DiamondWallNutPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("DiamondWallNutPreview");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[DiamondWallNut] AssetBundle 中需包含 DiamondWallNutPrefab、DiamondWallNutPreview");
			return;
		}
		List<(int, int)> fusions = new List<(int, int)>
		{
			(3, 234),
			(234, 3)
		};
		CustomCore.RegisterCustomPlant<SunFlower, DiamondWallNutBehaviour>(5152, asset, asset2, fusions, 0f, 0f, 0, 4000, 30f, 400);
		PlantType item = (PlantType)5152;
		if (!CustomCore.TypeMgrExtra.IsNut.Contains(item))
		{
			CustomCore.TypeMgrExtra.IsNut.Add(item);
		}
		CustomCore.AddPlantAlmanacStrings(5152, "钻石坚果", "<color=#3D1400>作者：</color><color=red>梧萱梦汐X</color>\n\n<color=#3D1400>阳光：</color><color=red>400</color>\n<color=#3D1400>卡槽冷却：</color><color=red>30 秒</color>\n<color=#3D1400>韧性：</color><color=red>4000</color>\n<color=#3D1400>融合配方：</color><color=red>坚果 + 钻石土豆坚果</color>\n<color=#3D1400>特点：</color><color=red>坚果，免疫碾压，自身限伤 10；每累计受伤 500 在自身位置掉落 1 颗钻石。</color>");
		ManualLogSource log = Log;
		bool isEnabled = true;
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(29, 1, ref isEnabled);
		if (isEnabled)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[DiamondWallNut] 已加载 PlantID=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(5152);
		}
		log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
	}
}
