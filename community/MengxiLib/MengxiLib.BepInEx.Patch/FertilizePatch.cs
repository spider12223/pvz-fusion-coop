using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using UnityEngine;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPatch(typeof(Fertilize))]
public static class FertilizePatch
{
	[HarmonyPatch("Upgrade")]
	[HarmonyPostfix]
	public static void PostUpgrade(Fertilize __instance)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)__instance == null || (Object)(object)__instance.theTargetPlant == null)
		{
			return;
		}
		int thePlantColumn = __instance.theTargetPlant.thePlantColumn;
		int thePlantRow = __instance.theTargetPlant.thePlantRow;
		List<Plant> list = Lawnf.Get1x1Plants(thePlantColumn, thePlantRow).ToArray().ToList();
		if (list == null)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			Plant val = list[i];
			if (!((Object)(object)val == null) && val.thePlantColumn == thePlantColumn && val.thePlantRow == thePlantRow)
			{
				if ((Object)(object)Board.Instance == null)
				{
					return;
				}
				if (CustomCore.CustomUseFertilize.ContainsKey(val.thePlantType))
				{
					CustomCore.CustomUseFertilize[val.thePlantType](val);
				}
			}
		}
		Object.Destroy(((Component)(object)__instance).gameObject);
	}
}
