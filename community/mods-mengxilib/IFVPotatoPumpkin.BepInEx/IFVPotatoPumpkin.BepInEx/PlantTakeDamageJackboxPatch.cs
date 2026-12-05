using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace IFVPotatoPumpkin.BepInEx;

[HarmonyPatch(typeof(Plant), "TakeDamage")]
internal static class PlantTakeDamageJackboxPatch
{
	[HarmonyPrefix]
	public static bool Prefix(Plant __instance, int damage, DamageType damageType)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Invalid comparison between Unknown and I4
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Invalid comparison between Unknown and I4
		try
		{
			if ((Object)(object)__instance == null)
			{
				return true;
			}
			if ((int)damageType != 2)
			{
				return true;
			}
			PlantType thePlantType;
			try
			{
				thePlantType = __instance.thePlantType;
			}
			catch
			{
				return true;
			}
			if ((int)thePlantType == 1791)
			{
				return false;
			}
			try
			{
				List<Plant> allPlants = Lawnf.GetAllPlants();
				if (allPlants != null)
				{
					foreach (Plant item in allPlants)
					{
						if ((Object)(object)item == null || item.isCrashed || (int)item.thePlantType != 1791)
						{
							continue;
						}
						List<Plant> plants = MagnetSystem.GetPlants(item);
						if (plants == null)
						{
							continue;
						}
						foreach (Plant item2 in plants)
						{
							if ((Object)(object)item2 == (Object)(object)__instance)
							{
								return false;
							}
						}
					}
				}
			}
			catch
			{
			}
		}
		catch
		{
		}
		return true;
	}
}
