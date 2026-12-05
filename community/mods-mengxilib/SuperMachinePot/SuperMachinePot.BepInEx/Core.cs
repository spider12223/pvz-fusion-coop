using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace SuperMachinePot.BepInEx;

[BepInPlugin("inf75.supermachinepot", "SuperMachinePot", "1.0.0")]
public class Core : BasePlugin
{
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
				if ((UnityEngine.Object)(object)__instance != null && (int)__instance.thePlantType == 1669 && !__instance.isCrashed)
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
				if ((UnityEngine.Object)(object)__instance != null && (int)__instance.thePlantType == 1669 && !__instance.isCrashed)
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

	public const int PlantID = 1669;

	public const int PotPlantID = 1311;

	public const int SuperMachineNutID = 1151;

	public const int PLANT_TOUGHNESS = 8000;

	public const int MAX_HEALTH = 1000000000;

	private const float PLANT_COOLDOWN = 30f;

	private const int PLANT_SUN_COST = 9999;

	private const int FERTILIZER_HEAL_AMOUNT = 120000;

	public static void OnFertilizerClick(Plant plant)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		try
		{
			if (!((UnityEngine.Object)(object)plant == null) && !plant.isCrashed && (int)plant.thePlantType == 1669)
			{
				plant.Recover(120000f, (DamageType)0, true, false);
				plant.UpdateText();
				SuperMachinePotComponent component = ((Component)(object)plant).GetComponent<SuperMachinePotComponent>();
				if (component != null)
				{
					component.UpdateHealthText();
				}
				try
				{
					global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(6, ((Component)(object)plant).transform.position, plant.thePlantRow, true);
					return;
				}
				catch
				{
					return;
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[SuperMachinePot] 肥料使用事件错误: " + ex.Message);
		}
	}

	public override void Load()
	{
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<SuperMachinePotComponent>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "supermachinepot" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			Log.LogError("[SuperMachinePot] 资源包 supermachinepot 加载失败——请确认已正确配置 EmbeddedResource。");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("SuperMachinePotPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("SuperMachinePotPreview");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[SuperMachinePot] 无法从 assetbundle 读取 SuperMachinePotPrefab/SuperMachinePotPreview，请检查资源名称。");
			return;
		}
		CustomCore.RegisterCustomPlant<Pot, SuperMachinePotComponent>(1669, asset, asset2, new List<(int, int)>
		{
			(1311, 1151),
			(1151, 1311)
		}, 0f, 0f, 0, 1000000000, 30f, 9999);
		if (!CustomCore.TypeMgrExtra.IsPot.Contains((PlantType)1669))
		{
			CustomCore.TypeMgrExtra.IsPot.Add((PlantType)1669);
		}
		if (!CustomCore.TypeMgrExtra.IsNut.Contains((PlantType)1669))
		{
			CustomCore.TypeMgrExtra.IsNut.Add((PlantType)1669);
		}
		CustomCore.RegisterCustomCardToColorfulCards((PlantType)1669);
		CustomCore.AddFusion((PlantType)1669, (PlantType)1311, (PlantType)1151);
		CustomCore.AddFusion((PlantType)1669, (PlantType)1151, (PlantType)1311);
		CustomCore.RegisterCustomUseFertilizeOnPlantEvent((PlantType)1669, (Action<Plant>)OnFertilizerClick);
		foreach (BucketType value in Enum.GetValues(typeof(BucketType)))
		{
			CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)1669, value, (Action<Plant>)((Plant plant) =>
			{
				plant.Recover(8000f, (DamageType)0, true, false);
			}));
		}
		string name = $"超级机械坚果盆 ({1669})";
		string description = "融合了超级机械坚果和坚果盆的强大防御植物。\n\n<color=#3D1400>作者：</color><color=red>梧萱梦汐X、橙源是咸鱼</color>\n<color=#3D1400>韧性：</color><color=red>640000（无血量上限）</color><color=#3D1400>，</color><color=red>开启血条显示时融合种植时才能创建血条显示</color>\n<color=#3D1400>融合配方：</color><color=red>坚果盆+ 超级机械坚果</color>\n\n<color=green>【特性】</color>\n1.为3×3的植物提供承伤并减伤33%\n2.以自身为中心3×3范围内的植物提供防碾压\n3.以自身为中心3×3范围内的植物提供防诅咒\n4.以自身为中心3×3范围内的植物提供防踩踏（僵王踩踏、D教授、大帅boss等）\n5.每1秒只能受到一次伤害\n6.使用肥料增加120000血量\n7.场上铁器消失时，为每株超级机械坚果盆恢复8000血量\n8.可投喂铁器恢复8000血量\n\n<color=#FFD700>宝开语：</color>\n别看超级机械坚果盆的个子小小的，但所有人都知道，浓缩才是精华！";
		CustomCore.AddPlantAlmanacStrings(1669, name, description);
		Log.LogInfo("[SuperMachinePot] 插件加载完成。");
	}
}
