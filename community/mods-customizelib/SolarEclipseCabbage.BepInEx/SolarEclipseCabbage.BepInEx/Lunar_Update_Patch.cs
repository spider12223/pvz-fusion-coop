using GeneralExtensions = HarmonyLib.GeneralExtensions;
using Object = UnityEngine.Object;
using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Linq;
using CustomizeLib.MelonLoader;
using CustomizeLib.MelonLoader.ExtensionData.Basic;
using HarmonyLib;
using Unity.VisualScripting;
using UnityEngine;

namespace SolarEclipseCabbage.BepInEx;

[HarmonyPatch(typeof(Lunar), "Update")]
public static class Lunar_Update_Patch
{
	[HarmonyPostfix]
	public static void Postfix(Lunar __instance)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if (!__instance.red || (Object)(object)__instance.board == (Object)null || Lawnf.GetPlantCount((PlantType)302, __instance.board) <= 0 || Lawnf.GetPlantCount(SolarEclipseCabbage.PlantID, __instance.board) <= 0 || !Lawnf.TravelAdvanced(((BuffID)(SolarEclipseCabbage.BuffID))))
		{
			return;
		}
		List<Zombie> list = ((IEnumerable<Zombie>)__instance.board.zombieArray.ToArray()).Where((Zombie z) => (Object)(object)z != (Object)null && z.isMindControlled).ToList();
		foreach (Zombie item in list)
		{
			if (!((Object)(object)item != (Object)null) || UnityObjectUtility.IsDestroyed((Object)(object)item))
			{
				continue;
			}
			if (ExtensionData.GetData((Component)(object)item, "SolarEclipse_added_zombie") != null)
			{
				if (ExtensionData.GetData((Component)(object)item, "SolarEclipse_added_zombie") == null)
				{
					continue;
				}
				object data = ExtensionData.GetData((Component)(object)item, "SolarEclipse_added_zombie");
				if (!(data is bool) || (bool)data)
				{
					continue;
				}
			}
			int num = CalculateAddValue((int)System.Math.Clamp(System.Convert.ToInt64((object)item.theHealth), int.MinValue, int.MaxValue));
			num = ((item.theFirstArmorHealth + num < 0) ? (int.MaxValue - num) : num);
			item.theHealth += num;
			item.theMaxHealth += num;
			int num2 = CalculateAddValue(item.theFirstArmorHealth);
			num2 = ((item.theFirstArmorHealth + num2 < 0) ? (int.MaxValue - num2) : num2);
			item.theFirstArmorHealth += num2;
			item.theFirstArmorMaxHealth += num2;
			int num3 = CalculateAddValue(item.theFirstArmorHealth);
			num3 = ((item.theFirstArmorHealth + num3 < 0) ? (int.MaxValue - num3) : num3);
			item.theSecondArmorHealth += num3;
			item.theSecondArmorMaxHealth += num3;
			item.theAttackDamage *= 50;
			ExtensionData.SetData((Component)(object)item, "SolarEclipse_added_zombie", (object)true);
			item.UpdateHealthText();
		}
	}

	public static int CalculateAddValue(int health)
	{
		double num = health / 10000;
		double num2 = 1.0 + Math.Exp(0.2 * (num - 35.0));
		double num3 = num + 10.0 / num2;
		return (int)num3 * 10000;
	}
}
