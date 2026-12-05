using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace UltimateJalapenoMachineNut.BepInEx;

[HarmonyPatch(typeof(Zombie), "Die")]
public static class ZombieDiePatch
{
	private static int zombieDeathCount;

	[HarmonyPostfix]
	public static void Postfix(Zombie __instance)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Invalid comparison between Unknown and I4
		try
		{
			if (Core.Trait2ID < 0 || !Lawnf.TravelUltimate((UltiBuff)Core.Trait2ID))
			{
				return;
			}
			zombieDeathCount++;
			if (zombieDeathCount < 500)
			{
				return;
			}
			zombieDeathCount = 0;
			List<Plant> allPlants = Lawnf.GetAllPlants();
			if (allPlants == null)
			{
				return;
			}
			int num = 96000;
			foreach (Plant item in allPlants)
			{
				if ((UnityEngine.Object)(object)item != null && !item.isCrashed && (int)item.thePlantType == 5110)
				{
					item.Recover((float)num, (DamageType)0, true, false);
					item.UpdateText();
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[UltimateJalapenoMachineNut] ZombieDiePatch错误: " + ex.Message);
		}
	}
}
