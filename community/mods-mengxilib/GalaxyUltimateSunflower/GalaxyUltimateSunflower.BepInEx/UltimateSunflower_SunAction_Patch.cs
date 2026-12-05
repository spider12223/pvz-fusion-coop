using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace GalaxyUltimateSunflower.BepInEx;

[HarmonyPatch(typeof(UltimateSunflower), "SunAction")]
public static class UltimateSunflower_SunAction_Patch
{
	[HarmonyPostfix]
	public static void Postfix(UltimateSunflower __instance, int value)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)((Plant)__instance).thePlantType != Core.PlantID || value <= 0)
		{
			return;
		}
		int num = 4 * ((Plant)__instance).attackDamage;
		if (Lawnf.TravelUltimate((UltiBuff)39))
		{
			num *= 3;
		}
		if (((Plant)__instance).attributeCount >= num)
		{
			int num2 = 15;
			if (Lawnf.TravelUltimate((UltiBuff)39))
			{
				num2 *= 3;
			}
			((Entity)__instance).board.GetSun((float)num2, true);
		}
		List<Plant> allPlants = Lawnf.GetAllPlants();
		if (allPlants == null)
		{
			return;
		}
		foreach (Plant item in allPlants)
		{
			if ((Object)(object)item != null && ((Component)(object)item).gameObject != null)
			{
				item.Recover(1f, (DamageType)0, true, false);
				int theShieldHealth = item.theShieldHealth;
				item.theShieldHealth = theShieldHealth + 1;
				item.UpdateText();
			}
		}
	}
}
