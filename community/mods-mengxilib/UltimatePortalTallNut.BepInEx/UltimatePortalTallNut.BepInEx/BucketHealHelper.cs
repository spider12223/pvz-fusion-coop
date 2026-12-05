using Il2Cpp;
using MelonLoader;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace UltimatePortalTallNut.BepInEx;

internal static class BucketHealHelper
{
	internal static void ApplyHealToAllUltimatePortalTallNut()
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
			if ((Object)(object)item == null || item.isCrashed || (int)item.thePlantType != 5125)
			{
				continue;
			}
			int thePlantHealth = item.thePlantHealth;
			int num = ((item.thePlantMaxHealth > 0) ? item.thePlantMaxHealth : 32000);
			int num2 = thePlantHealth + 500;
			if (num2 > num)
			{
				num2 = num;
			}
			if (num2 > thePlantHealth)
			{
				item.thePlantHealth = num2;
				item.UpdateText();
				try
				{
					item.ReplaceSprite();
				}
				catch
				{
				}
			}
		}
	}
}
