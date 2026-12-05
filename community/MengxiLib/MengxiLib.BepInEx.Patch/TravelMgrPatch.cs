using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using HarmonyLib;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using MengxiLib.MelonLoader.ExtensionData.Basic;
using UnityEngine;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPatch(typeof(TravelMgr))]
public static class TravelMgrPatch
{
	[HarmonyPatch("OnBoardStart")]
	[HarmonyPostfix]
	public static void PostOnBoardStart(TravelMgr __instance)
	{
		if (((Component)(object)__instance).GetData("CustomBuffsLevel") == null)
		{
			((Component)(object)__instance).SetData("CustomBuffsLevel", new int[CustomCore.CustomBuffsLevel.Count]);
		}
		if (((Component)(object)__instance).GetData("LoadByEndless") == null)
		{
			((Component)(object)__instance).SetData("LoadByEndless", false);
		}
		if (!((Component)(object)__instance).GetData<bool>("LoadByEndless"))
		{
			((Component)(object)__instance).SetData("CustomBuffsLevel", new int[CustomCore.CustomBuffsLevel.Count]);
		}
		((Component)(object)TravelMgr.Instance).SetData("LoadByEndless", false);
	}

	[HarmonyPatch("GetAdvancedBuffPool")]
	[HarmonyPostfix]
	public static void PostGetAdvancedBuffPool(ref Il2CppSystem.Collections.Generic.List<AdvBuff> __result)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Invalid comparison between Unknown and I4
		foreach (System.Collections.Generic.KeyValuePair<int, (PlantType, string, System.Func<bool>, int)> customAdvancedBuff in CustomCore.CustomAdvancedBuffs)
		{
			customAdvancedBuff.Deconstruct(out var key, out var value);
			int num = key;
			if (value.Item3() && !TravelMgr.Instance.data.advBuffs.Contains((AdvBuff)num))
			{
				__result.Add((AdvBuff)num);
			}
		}
		foreach (var (val2, list2) in CustomCore.CustomPlantInfo)
		{
			if (Lawnf.GetPlantCount(val2, Board.Instance) <= 0 || !__result.Contains((AdvBuff)val2))
			{
				continue;
			}
			foreach (var (val3, num2) in list2)
			{
				if ((int)val3 == 1 && __result.Contains((AdvBuff)num2))
				{
					for (int i = 0; i < __result.Count / 8; i++)
					{
						__result.Add((AdvBuff)num2);
					}
				}
			}
		}
	}

	[HarmonyPatch("GetDebuffPool")]
	[HarmonyPostfix]
	public static void GetDebuffPool(ref Il2CppSystem.Collections.Generic.List<TravelDebuff> __result)
	{
		foreach (System.Collections.Generic.KeyValuePair<int, (string, ZombieType, System.Func<bool>)> customDebuff in CustomCore.CustomDebuffs)
		{
			customDebuff.Deconstruct(out var key, out var value);
			int num = key;
			if (value.Item3() && !TravelMgr.Instance.data.travelDebuffs.Contains((TravelDebuff)num))
			{
				__result.Add((TravelDebuff)num);
			}
		}
	}

	[HarmonyPatch("GetText")]
	[HarmonyPostfix]
	public static void PostGetText(Il2CppSystem.Object buff, ref string __result)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		var (item, item2) = TravelExtensions.GetTypeAndID(buff);
		if (CustomCore.CustomBuffText.ContainsKey((item, item2)))
		{
			__result = CustomCore.CustomBuffText[(item, item2)];
		}
	}
}
