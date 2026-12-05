using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using HarmonyLib;
using MengxiLib.MelonLoader.ExtensionData.Basic;
using UnityEngine;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPatch(typeof(Board))]
public static class Board_Patch
{
	[HarmonyPatch("Start")]
	[HarmonyPostfix]
	public static void PostStart()
	{
		if (!((UnityEngine.Object)(object)TravelMgr.Instance == null))
		{
			if (((Component)(object)TravelMgr.Instance).GetData("LoadByEndless") == null)
			{
				((Component)(object)TravelMgr.Instance).SetData("LoadByEndless", false);
			}
			if ((((Component)(object)TravelMgr.Instance).GetData("CustomBuffsLevel") == null || (((Component)(object)TravelMgr.Instance).GetData("CustomBuffsLevel") != null && ((Component)(object)TravelMgr.Instance).GetData<int[]>("CustomBuffsLevel").SequenceEqual(new int[CustomCore.CustomAdvancedBuffs.Count]))) && !((Component)(object)TravelMgr.Instance).GetData<bool>("LoadByEndless"))
			{
				((Component)(object)TravelMgr.Instance).SetData("CustomBuffsLevel", new int[CustomCore.CustomAdvancedBuffs.Count]);
			}
		}
	}

	[HarmonyPatch("OnDestroy")]
	[HarmonyPostfix]
	public static void PostOnDestroy()
	{
		try
		{
			if (!((UnityEngine.Object)(object)TravelMgr.Instance == null))
			{
				if (((Component)(object)TravelMgr.Instance).GetData("LoadByEndless") == null)
				{
					((Component)(object)TravelMgr.Instance).SetData("LoadByEndless", false);
				}
				if ((((Component)(object)TravelMgr.Instance).GetData("CustomBuffsLevel") == null || (((Component)(object)TravelMgr.Instance).GetData("CustomBuffsLevel") != null && ((Component)(object)TravelMgr.Instance).GetData<int[]>("CustomBuffsLevel").SequenceEqual(new int[CustomCore.CustomAdvancedBuffs.Count]))) && !((Component)(object)TravelMgr.Instance).GetData<bool>("LoadByEndless"))
				{
					((Component)(object)TravelMgr.Instance).SetData("CustomBuffsLevel", new int[CustomCore.CustomAdvancedBuffs.Count]);
				}
			}
		}
		catch
		{
		}
	}

	[HarmonyPatch("Update")]
	[HarmonyPostfix]
	public static void PostUpdate()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected I4, but got Unknown
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)TravelMgr.Instance == null)
		{
			return;
		}
		try
		{
			int[] array = (int[])((Component)(object)TravelMgr.Instance).GetData("CustomBuffsLevel");
			if (array == null)
			{
				return;
			}
			foreach (var (tuple3, _) in CustomCore.CustomBuffsLevel)
			{
				(bool, int) tuple4 = MultiLevelBuff.IsMultiLevelBuff(tuple3.Item1, tuple3.Item2);
				if (!tuple4.Item1)
				{
					continue;
				}
				int item = tuple4.Item2;
				if (item >= array.Length)
				{
					continue;
				}
				TravelData data = TravelMgr.Instance.data;
				BuffID buffID = new BuffID(tuple3.Item2);
				var (val, _) = tuple3;
				switch ((int)val)
				{
				case 1:
					if (!data.advBuffs.Contains(buffID))
					{
						array[item] = 0;
					}
					if (array[item] <= 0 && data.advBuffs.Contains(buffID))
					{
						array[item] = 1;
					}
					break;
				case 2:
					if (!data.ultiBuffs.Contains(buffID) && !data.ultiBuffs_lv2.Contains(buffID))
					{
						array[item] = 0;
					}
					if (array[item] <= 0 && data.ultiBuffs.Contains(buffID))
					{
						array[item] = 1;
					}
					if (array[item] <= 0 && data.ultiBuffs_lv2.Contains(buffID))
					{
						array[item] = 2;
					}
					break;
				case 3:
					if (!data.travelDebuffs.Contains(buffID))
					{
						array[item] = 0;
					}
					if (array[item] <= 0 && data.travelDebuffs.Contains(buffID))
					{
						array[item] = 1;
					}
					break;
				case 0:
					if (!data.unlockedPlants.Contains(buffID))
					{
						array[item] = 0;
					}
					if (array[item] <= 0 && data.unlockedPlants.Contains(buffID))
					{
						array[item] = 1;
					}
					break;
				}
				((Component)(object)TravelMgr.Instance).SetData("CustomBuffsLevel", array);
			}
		}
		catch (ArgumentException)
		{
		}
	}

	[HarmonyPatch("WheatLimit")]
	[HarmonyPrefix]
	public static bool PreWheatLimit(ref PlantType plantType, ref bool __result)
	{
		if (CustomCore.CustomUltimatePlants.Contains(plantType))
		{
			__result = true;
			return false;
		}
		return true;
	}
}
