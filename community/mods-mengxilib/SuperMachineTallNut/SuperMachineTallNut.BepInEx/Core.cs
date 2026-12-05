using Il2Cpp;
using MelonLoader;
using System;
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

namespace SuperMachineTallNut.BepInEx;

[BepInPlugin("SuperMachineTallNut.BepInEx", "SuperMachineTallNut", "1.0.0")]
public class Core : BasePlugin
{
	[HarmonyPatch(typeof(Plant), "GetShield")]
	private static class PlantGetShieldPatch
	{
		[HarmonyPrefix]
		private static void Prefix(Plant __instance, ref float __0)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Invalid comparison between Unknown and I4
			try
			{
				if ((UnityEngine.Object)(object)__instance != null && (int)__instance.thePlantType == 5191 && !__instance.isCrashed && __0 > 210f)
				{
					__0 = 210f;
				}
			}
			catch
			{
			}
		}
	}

	[HarmonyPatch(typeof(Plant), "UpdateText")]
	private static class PlantUpdateTextPatch
	{
		[HarmonyPrefix]
		private static void Prefix(Plant __instance, ref int __state)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Invalid comparison between Unknown and I4
			try
			{
				if ((UnityEngine.Object)(object)__instance != null && (int)__instance.thePlantType == 5191 && !__instance.isCrashed)
				{
					__state = __instance.thePlantMaxHealth;
					__instance.thePlantMaxHealth = 8000;
				}
			}
			catch
			{
			}
		}

		[HarmonyPostfix]
		private static void Postfix(Plant __instance, int __state)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Invalid comparison between Unknown and I4
			try
			{
				if ((UnityEngine.Object)(object)__instance != null && (int)__instance.thePlantType == 5191 && !__instance.isCrashed)
				{
					if (__state > 0)
					{
						__instance.thePlantMaxHealth = __state;
					}
					else
					{
						__instance.thePlantMaxHealth = 1000000000;
					}
				}
			}
			catch
			{
			}
		}
	}

	public const int PlantID = 5191;

	public const int TallNutID = 1027;

	public const int SuperMachineNutID = 1151;

	public const int SuperMachineBucketType = 5;

	public const int PLANT_TOUGHNESS = 8000;

	public const int DAMAGE_LIMIT = 4000;

	public const int MAX_HEALTH = 1000000000;

	private const float PLANT_COOLDOWN = 30f;

	private const int PLANT_SUN_COST = 800;

	internal static BasePlugin Instance;

	public override void Load()
	{
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		Instance = this;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<SuperMachineTallNutComponent>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "supermachinetallnut" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			Log.LogError("[SuperMachineTallNut] 资源包 supermachinetallnut 加载失败——请确认已正确配置 EmbeddedResource。");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("SuperMachineTallNutPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("SuperMachineTallNutPreview");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[SuperMachineTallNut] 无法从 assetbundle 读取 SuperMachineTallNutPrefab/SuperMachineTallNutPreview，请检查资源名称。");
			return;
		}
		List<(int, int)> fusions = new List<(int, int)>
		{
			(1151, 1027),
			(1027, 1151)
		};
		CustomCore.RegisterCustomPlant<WallNut, SuperMachineTallNutComponent>(5191, asset, asset2, fusions, 0f, 0f, 0, 1000000000, 30f, 800);
		if (!CustomCore.TypeMgrExtra.IsNut.Contains((PlantType)5191))
		{
			CustomCore.TypeMgrExtra.IsNut.Add((PlantType)5191);
		}
		if (!CustomCore.TypeMgrExtra.IsTallNut.Contains((PlantType)5191))
		{
			CustomCore.TypeMgrExtra.IsTallNut.Add((PlantType)5191);
		}
		if (!CustomCore.TypeMgrExtra.IsFirePlant.Contains((PlantType)5191))
		{
			CustomCore.TypeMgrExtra.IsFirePlant.Add((PlantType)5191);
		}
		foreach (BucketType value in Enum.GetValues(typeof(BucketType)))
		{
			CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)5191, value, (Action<Plant>)((Plant plant) =>
			{
				plant.Recover(8000f, (DamageType)0, true, false);
			}));
		}
		CustomCore.RegisterCustomUseFertilizeOnPlantEvent((PlantType)5191, (Action<Plant>)((Plant plant) =>
		{
			try
			{
				if ((UnityEngine.Object)(object)plant != null && !plant.isCrashed)
				{
					plant.Recover(8000f, (DamageType)0, true, false);
					plant.UpdateText();
					SuperMachineTallNutComponent component = ((Component)(object)plant).GetComponent<SuperMachineTallNutComponent>();
					if (component != null)
					{
						component.UpdateSpriteBasedOnHealth(plant.thePlantHealth);
					}
				}
			}
			catch (Exception ex)
			{
				ManualLogSource log = Log;
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(32, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[SuperMachineTallNut] 肥料使用事件错误: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}));
		CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)1027, (BucketType)5, (PlantType)5191);
		CustomCore.RegisterCustomUseFertilizeOnPlantEvent((PlantType)1151, (PlantType)5191);
		string name = "超级机械高坚果";
		string description = "<color=#8B4513>难以逾越的高大机械坚果，可以为周围植物承伤</color>\n\n<color=#3D1400>作者：</color>\n<color=red>林秋_AutumnLin</color>\n<color=#3D1400>韧性：</color><color=red>8000，限伤1/2倍韧性</color>\n\n<color=#3D1400>特点：</color>\n<color=red>①铁植物，免疫碾压并击退</color>\n<color=red>②出场时血量为160倍韧性</color>\n<color=red>③为3×3植物承伤。消耗铁器回复1倍韧性的血量</color>\n<color=red>④场上的铁器自动消失时，回复（1/全场超级机械高坚果数量）倍韧性的血量</color>\n<color=red>⑤场上铁器消失时，每株超级机械高坚果回复4800血量</color>\n\n<color=#3D1400>融合配方：</color><color=red>超级机械坚果+高坚果；高坚果+超级机械碎片；超级机械坚果+化肥</color>";
		CustomCore.AddPlantAlmanacStrings(5191, name, description);
		Log.LogInfo("[SuperMachineTallNut] 插件加载完成。");
	}
}
