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
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace UltimateCherrySpruce;

[BepInPlugin("ultimate.cherryspruce", "UltimateCherrySpruce", "1.0")]
public class Core : BasePlugin
{
	[HarmonyPatch(typeof(GameAPP), "Start")]
	private static class GameAPPStart_DedupePrefabNamePatch
	{
		private static bool _done;

		private static void Prefix()
		{
			if (_done)
			{
				return;
			}
			_done = true;
			try
			{
				DedupeGameObjectNameGlobal("UltimateSunGatlingPuff", "UltimateSunGatlingPuff__dup");
			}
			catch
			{
			}
		}
	}

	[HarmonyPatch(typeof(PlantDataManager), "Init")]
	private static class PlantDataManagerInit_DedupePrefabNamePatch
	{
		private static void Prefix()
		{
			try
			{
				DedupeGameObjectNameGlobal("UltimateSunGatlingPuff", "UltimateSunGatlingPuff__dup");
			}
			catch
			{
			}
		}
	}

	[HarmonyPatch(typeof(PlantDataManager), "Init")]
	private static class PlantDataManagerInit_StrictSafeAddPatch
	{
		private static readonly MethodInfo StrictSafeAddOpenGeneric = typeof(PlantDataManagerInit_StrictSafeAddPatch).GetMethod("StrictSafeAddAnyKey", BindingFlags.Static | BindingFlags.NonPublic);

		private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
		{
			List<CodeInstruction> list = new List<CodeInstruction>(instructions);
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].operand is MethodInfo { Name: "Add" } methodInfo && methodInfo.DeclaringType != null && methodInfo.DeclaringType.IsGenericType && methodInfo.DeclaringType.GetGenericTypeDefinition() == typeof(Dictionary<, >))
				{
					Type[] genericArguments = methodInfo.DeclaringType.GetGenericArguments();
					list[i].operand = StrictSafeAddOpenGeneric.MakeGenericMethod(genericArguments[0], genericArguments[1]);
				}
			}
			return list;
		}

		private static void StrictSafeAddAnyKey<TKey, TValue>(Dictionary<TKey, TValue> dict, TKey key, TValue value)
		{
			try
			{
				dict.Add(key, value);
			}
			catch (ArgumentException)
			{
				if (!(key is string a) || !string.Equals(a, "UltimateSunGatlingPuff", StringComparison.Ordinal))
				{
					throw;
				}
			}
		}
	}

	[HarmonyPatch(typeof(CreatePlant), "SetPlant", new Type[]
	{
		typeof(int),
		typeof(int),
		typeof(PlantType),
		typeof(Plant),
		typeof(Vector2),
		typeof(bool),
		typeof(bool),
		typeof(Plant)
	})]
	private static class CreatePlantSetPlant_BackfillPlantDataPatch
	{
		private static void Prefix(PlantType theSeedType)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				EnsurePlantDataExists(theSeedType);
			}
			catch
			{
			}
		}

		private static void EnsurePlantDataExists(PlantType plantType)
		{
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Expected Obj, but got Unknown
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Expected Obj, but got Unknown
			if (PlantDataManager.PlantData_Default != null && PlantDataManager.PlantData_Default.TryGetValue(plantType, out var value) && value != null)
			{
				return;
			}
			PlantDataManager.PlantData val = null;
			try
			{
				if (CustomCore.CustomPlants != null && CustomCore.CustomPlants.TryGetValue(plantType, out var value2) && value2.PlantData != null)
				{
					val = value2.PlantData;
				}
			}
			catch
			{
			}
			if (val == null)
			{
				try
				{
					ResourcesManager resourcesManager = GameAPP.resourcesManager;
					GameObject gameObject = ((resourcesManager != null) ? resourcesManager.plantPrefabs[plantType] : null);
					Plant val2 = ((gameObject != null) ? gameObject.GetComponent<Plant>() : null);
					if ((UnityEngine.Object)(object)val2 != null)
					{
						val = new PlantDataManager.PlantData
						{
							thePlantType = plantType,
							attackDamage = val2.attackDamage,
							attackInterval = ((val2.thePlantAttackInterval > 0f) ? val2.thePlantAttackInterval : 1f),
							produceInterval = 0f,
							maxHealth = Math.Max(1, val2.thePlantMaxHealth),
							cd = 0f,
							cost = 0
						};
					}
				}
				catch
				{
				}
			}
			if (val == null)
			{
				val = new PlantDataManager.PlantData
				{
					thePlantType = plantType,
					attackDamage = 20,
					attackInterval = 1f,
					produceInterval = 0f,
					maxHealth = 300,
					cd = 0f,
					cost = 0
				};
			}
			if (PlantDataManager.PlantData_Default != null)
			{
				try
				{
					PlantDataManager.PlantData_Default.Add(plantType, val);
				}
				catch
				{
					PlantDataManager.PlantData_Default[plantType] = val;
				}
			}
		}
	}

	public static int TravelBuffWord1Id = -1;

	public static int TravelBuffWord2Id = -1;

	public const string BuffWord1Text = "聚爆飞刃：樱桃爆炸间隔变为0.5秒，且樱桃爆炸伤害变为3600（无视减伤）";

	public const string BuffWord2Text = "爆破新生：护盾与治疗效果提升10倍，并对全场植物生效（能量平分给全场，护盾与治疗均等于被分配的能量）";

	public override void Load()
	{
		Log.LogWarning("[终极爆破云杉] 已临时禁用该模组加载逻辑，以规避 PlantDataManager.Init 重复 key 报错（UltimateSunGatlingPuff）。");
	}

	private void RenameConflictingGameObjectNamesInBundle(AssetBundle ab, string conflictName, string newName)
	{
		if (ab == null || string.IsNullOrEmpty(conflictName) || string.IsNullOrEmpty(newName))
		{
			return;
		}
		int num = 0;
		try
		{
			Il2CppReferenceArray<UnityEngine.Object> il2CppReferenceArray = ab.LoadAllAssets();
			if (il2CppReferenceArray == null)
			{
				return;
			}
			foreach (UnityEngine.Object item in il2CppReferenceArray)
			{
				GameObject gameObject = item as GameObject;
				if (gameObject == null)
				{
					continue;
				}
				if (string.Equals(gameObject.name, conflictName, StringComparison.Ordinal))
				{
					gameObject.name = newName;
					num++;
				}
				try
				{
					Il2CppArrayBase<Transform> componentsInChildren = gameObject.GetComponentsInChildren<Transform>(includeInactive: true);
					if (componentsInChildren == null)
					{
						continue;
					}
					foreach (Transform item2 in componentsInChildren)
					{
						if (!(item2 == null) && string.Equals(item2.gameObject.name, conflictName, StringComparison.Ordinal))
						{
							item2.gameObject.name = newName;
							num++;
						}
					}
				}
				catch
				{
				}
			}
		}
		finally
		{
			if (num > 0)
			{
				ManualLogSource log = Log;
				bool isEnabled = true;
				BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(36, 3, ref isEnabled);
				if (isEnabled)
				{
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[终极爆破云杉] 已重命名冲突 GameObject: ");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(conflictName);
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral(" -> ");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(newName);
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral("，数量=");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(num);
				}
				log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			}
		}
	}

	private void RegisterTravelBuffs()
	{
		try
		{
			TravelBuffWord1Id = CustomCore.RegisterCustomBuff("聚爆飞刃：樱桃爆炸间隔变为0.5秒，且樱桃爆炸伤害变为3600（无视减伤）", (BuffType)1, () => true, 0, (PlantType)UltimateCherrySpruceComponent.PlantID, 1, BuffBgType.Day, (ZombieType)(-1), 755001, (PlantType)(-1));
			TravelBuffWord2Id = CustomCore.RegisterCustomBuff("爆破新生：护盾与治疗效果提升10倍，并对全场植物生效（能量平分给全场，护盾与治疗均等于被分配的能量）", (BuffType)1, () => true, 0, (PlantType)UltimateCherrySpruceComponent.PlantID, 1, BuffBgType.Day, (ZombieType)(-1), 755002, (PlantType)(-1));
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(32, 2, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[终极爆破云杉] 词条注册完成：词条1 ID=");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(TravelBuffWord1Id);
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral(", 词条2 ID=");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(TravelBuffWord2Id);
			}
			log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		}
		catch (Exception ex)
		{
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(18, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[终极爆破云杉] 注册旅行词条失败：");
				bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log2.LogWarning(bepInExWarningLogInterpolatedStringHandler);
		}
	}

	private static int GetBuffIdByText(string text)
	{
		try
		{
			if (CustomCore.CustomAdvancedBuffs != null)
			{
				foreach (KeyValuePair<int, (PlantType, string, Func<bool>, int)> customAdvancedBuff in CustomCore.CustomAdvancedBuffs)
				{
					if (customAdvancedBuff.Value.Item2 == text)
					{
						return customAdvancedBuff.Key;
					}
				}
			}
			return -1;
		}
		catch
		{
			return -1;
		}
	}

	public static bool HasWord1Buff()
	{
		int num = ((TravelBuffWord1Id >= 0) ? TravelBuffWord1Id : GetBuffIdByText("聚爆飞刃：樱桃爆炸间隔变为0.5秒，且樱桃爆炸伤害变为3600（无视减伤）"));
		if (num < 0)
		{
			return false;
		}
		try
		{
			return Lawnf.TravelAdvanced((AdvBuff)num);
		}
		catch
		{
			return false;
		}
	}

	public static bool HasWord2Buff()
	{
		int num = ((TravelBuffWord2Id >= 0) ? TravelBuffWord2Id : GetBuffIdByText("爆破新生：护盾与治疗效果提升10倍，并对全场植物生效（能量平分给全场，护盾与治疗均等于被分配的能量）"));
		if (num < 0)
		{
			return false;
		}
		try
		{
			return Lawnf.TravelAdvanced((AdvBuff)num);
		}
		catch
		{
			return false;
		}
	}

	private static void DedupeGameObjectNameGlobal(string targetName, string suffixPrefix)
	{
		if (string.IsNullOrEmpty(targetName))
		{
			return;
		}
		Il2CppArrayBase<GameObject> il2CppArrayBase = Resources.FindObjectsOfTypeAll<GameObject>();
		if (il2CppArrayBase == null || il2CppArrayBase.Length == 0)
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < il2CppArrayBase.Length; i++)
		{
			GameObject gameObject = il2CppArrayBase[i];
			if (!(gameObject == null) && string.Equals(gameObject.name, targetName, StringComparison.Ordinal))
			{
				if (num == 0)
				{
					num++;
					continue;
				}
				gameObject.name = $"{suffixPrefix}{num}";
				num++;
			}
		}
		if (num <= 1)
		{
			return;
		}
		try
		{
			Debug.Log($"[UltimateCherrySpruce] Dedupe GameObject.name '{targetName}', duplicates fixed: {num - 1}");
		}
		catch
		{
		}
	}
}
