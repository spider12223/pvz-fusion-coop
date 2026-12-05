using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace UltimateJalapenoTallNut.BepInEx;

[HarmonyPatch(typeof(Zombie), "Die")]
public static class ZombieDiePatch
{
	private static int zombieDeathCount;

	[HarmonyPostfix]
	public static void Postfix(Zombie __instance)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Invalid comparison between Unknown and I4
		try
		{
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
			foreach (Plant item in allPlants)
			{
				if (!((UnityEngine.Object)(object)item == null) && !item.isCrashed && (int)item.thePlantType == 5111)
				{
					UltimateJalapenoTallNutComponent component = ((Component)(object)item).GetComponent<UltimateJalapenoTallNutComponent>();
					if (component != null)
					{
						component.AddEnergy(5);
					}
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[UltimateJalapenoTallNut] ZombieDiePatch错误: " + ex.Message);
		}
	}
}
