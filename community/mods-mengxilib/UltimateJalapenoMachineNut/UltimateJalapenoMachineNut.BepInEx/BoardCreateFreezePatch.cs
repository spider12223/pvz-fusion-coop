using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace UltimateJalapenoMachineNut.BepInEx;

[HarmonyPatch(typeof(BoardAction), "CreateFreeze")]
public static class BoardCreateFreezePatch
{
	[HarmonyPostfix]
	public static void Postfix()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Invalid comparison between Unknown and I4
		try
		{
			List<Plant> allPlants = Lawnf.GetAllPlants();
			if (allPlants == null)
			{
				return;
			}
			foreach (Plant item in allPlants)
			{
				if (!((UnityEngine.Object)(object)item == null) && !item.isCrashed && (int)item.thePlantType == 5110 && ((Component)(object)item).GetComponent<UltimateJalapenoMachineNutComponent>() != null)
				{
					int num = 1500;
					if (Core.Trait1ID >= 0 && Lawnf.TravelUltimate((UltiBuff)Core.Trait1ID))
					{
						num *= 2;
					}
					item.Recover((float)num, (DamageType)0, true, false);
					item.UpdateText();
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[UltimateJalapenoMachineNut] BoardCreateFreezePatch错误: " + ex.Message);
		}
	}
}
