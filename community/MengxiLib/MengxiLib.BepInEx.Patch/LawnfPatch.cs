using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using MengxiLib.MelonLoader.ExtensionData.Basic;
using UnityEngine;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPatch(typeof(Lawnf))]
public class LawnfPatch
{
	[HarmonyPatch("GetUpgradedPlantCost")]
	[HarmonyPrefix]
	public static bool Prefix(ref PlantType thePlantType, ref int targetLevel, ref int __result)
	{
		if (CustomCore.CustomUltimatePlants.Contains(thePlantType))
		{
			__result = 1500 * targetLevel * (targetLevel + 1) / 2;
			return false;
		}
		return true;
	}

	[HarmonyPatch("IsUltiPlant")]
	[HarmonyPrefix]
	public static bool Prefix(ref PlantType thePlantType, ref bool __result)
	{
		if (CustomCore.CustomPlantTypes.Contains(thePlantType))
		{
			__result = CustomCore.CustomUltimatePlants.Contains(thePlantType);
			return false;
		}
		return true;
	}

	[HarmonyPatch("GetUltimatePlants")]
	[HarmonyPostfix]
	public static void Postfix(ref List<PlantType> __result)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		foreach (PlantType customUltimatePlant in CustomCore.CustomUltimatePlants)
		{
			if (!__result.Contains(customUltimatePlant))
			{
				__result.Add(customUltimatePlant);
			}
		}
	}

	[HarmonyPatch("GetName", new Type[] { typeof(PlantType) })]
	[HarmonyPrefix]
	public static bool PreGetName(PlantType thePlantType, ref string __result)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (CustomCore.CustomPlantNames.ContainsKey(thePlantType))
		{
			__result = CustomCore.CustomPlantNames[thePlantType];
			return false;
		}
		return true;
	}

	[HarmonyPatch("GetName", new Type[] { typeof(ZombieType) })]
	[HarmonyPrefix]
	public static bool PreGetName_Zombie(ZombieType theZombieType, ref string __result)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (CustomCore.CustomZombieNames.ContainsKey(theZombieType))
		{
			__result = CustomCore.CustomZombieNames[theZombieType];
			return false;
		}
		return true;
	}

	[HarmonyPatch("TravelAdvanced")]
	[HarmonyPostfix]
	public static void PostTravelAdvanced_0(ref AdvBuff buff, ref bool __result)
	{
		(bool, int) tuple = MultiLevelBuff.IsMultiLevelBuff((BuffType)1, (int)buff);
		if (!tuple.Item1)
		{
			return;
		}
		int item = tuple.Item2;
		if (!((UnityEngine.Object)(object)TravelMgr.Instance == null))
		{
			int[] data = ((Component)(object)TravelMgr.Instance).GetData<int[]>("CustomBuffsLevel");
			if (data != null && item < data.Length)
			{
				__result = data[item] > 0;
			}
		}
	}

	[HarmonyPatch("TravelUltimate")]
	[HarmonyPostfix]
	public static void PostTravelUltimate_0(ref UltiBuff buff, ref bool __result)
	{
		(bool, int) tuple = MultiLevelBuff.IsMultiLevelBuff((BuffType)2, (int)buff);
		if (!tuple.Item1)
		{
			return;
		}
		int item = tuple.Item2;
		if (!((UnityEngine.Object)(object)TravelMgr.Instance == null))
		{
			int[] data = ((Component)(object)TravelMgr.Instance).GetData<int[]>("CustomBuffsLevel");
			if (data != null && item < data.Length)
			{
				__result = data[item] > 0;
			}
		}
	}

	[HarmonyPatch("TravelUltimateLevel")]
	[HarmonyPostfix]
	public static void PostTravelUltimateLevel(ref UltiBuff buff, ref int __result)
	{
		(bool, int) tuple = MultiLevelBuff.IsMultiLevelBuff((BuffType)2, (int)buff);
		if (!tuple.Item1)
		{
			return;
		}
		int item = tuple.Item2;
		if (!((UnityEngine.Object)(object)TravelMgr.Instance == null))
		{
			int[] data = ((Component)(object)TravelMgr.Instance).GetData<int[]>("CustomBuffsLevel");
			if (data != null && (int)buff < data.Length)
			{
				__result = data[item];
			}
		}
	}

	[HarmonyPatch("TravelDebuff", new Type[] { typeof(TravelDebuff) })]
	[HarmonyPostfix]
	public static void PostTravelDebuff_1(ref TravelDebuff buff, ref bool __result)
	{
		(bool, int) tuple = MultiLevelBuff.IsMultiLevelBuff((BuffType)3, (int)buff);
		if (!tuple.Item1)
		{
			return;
		}
		int item = tuple.Item2;
		if (!((UnityEngine.Object)(object)TravelMgr.Instance == null))
		{
			int[] data = ((Component)(object)TravelMgr.Instance).GetData<int[]>("CustomBuffsLevel");
			if (data != null && item < data.Length)
			{
				__result = data[item] > 0;
			}
		}
	}
}
