using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace WaterPot.BepInEx;

[HarmonyPatch(typeof(Mouse), "GetPlantsOnMouse")]
internal static class Mouse_GetPlantsOnMouse_FilterWaterPotPatch
{
	[HarmonyPostfix]
	public static void Postfix(ref List<Plant> __result)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Invalid comparison between Unknown and I4
		if (__result == null || __result.Count <= 1)
		{
			return;
		}
		for (int num = __result.Count - 1; num >= 0; num--)
		{
			Plant val = __result[num];
			if (!((Object)(object)val == null) && (int)val.thePlantType == 2012)
			{
				bool flag = false;
				for (int i = 0; i < __result.Count; i++)
				{
					if (num != i)
					{
						Plant val2 = __result[i];
						if (!((Object)(object)val2 == null) && val2.thePlantColumn == val.thePlantColumn && val2.thePlantRow == val.thePlantRow)
						{
							flag = true;
							break;
						}
					}
				}
				if (flag)
				{
					__result.RemoveAt(num);
				}
			}
		}
	}
}
