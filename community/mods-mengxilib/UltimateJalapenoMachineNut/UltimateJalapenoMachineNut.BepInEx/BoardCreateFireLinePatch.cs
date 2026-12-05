using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace UltimateJalapenoMachineNut.BepInEx;

[HarmonyPatch(typeof(BoardAction), "CreateFireLine")]
public static class BoardCreateFireLinePatch
{
	[HarmonyPostfix]
	public static void Postfix(object[] __args)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Invalid comparison between Unknown and I4
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Invalid comparison between Unknown and I4
		try
		{
			PlantType val = (PlantType)(-1);
			if (__args != null)
			{
				foreach (object obj in __args)
				{
					if (obj is PlantType)
					{
						val = (PlantType)obj;
						break;
					}
				}
			}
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
					if ((int)val == 977)
					{
						num = 3000;
					}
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
			Debug.LogError("[UltimateJalapenoMachineNut] BoardCreateFireLinePatch错误: " + ex.Message);
		}
	}
}
