using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace SuperMachineObsidianJalapeno.BepInEx;

[HarmonyPatch(typeof(BoardAction), "CreateFreeze")]
public static class FreezeHealPatch
{
	[HarmonyPostfix]
	public static void Postfix()
	{
		HealAllSuperPlants();
	}

	internal static void HealAllSuperPlants()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Invalid comparison between Unknown and I4
		List<Plant> allPlants = Lawnf.GetAllPlants();
		if (allPlants == null)
		{
			return;
		}
		foreach (Plant item in allPlants)
		{
			if (!((Object)(object)item == null) && !item.isCrashed && (int)item.thePlantType == 5120)
			{
				item.Recover(32000f, (DamageType)0, true, false);
				item.UpdateText();
			}
		}
	}
}
