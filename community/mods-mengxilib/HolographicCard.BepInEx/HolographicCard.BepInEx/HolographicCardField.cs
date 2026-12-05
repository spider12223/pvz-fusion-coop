using Il2Cpp;
using MelonLoader;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace HolographicCard.BepInEx;

internal static class HolographicCardField
{
	internal static int CountOnField()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Invalid comparison between Unknown and I4
		try
		{
			List<Plant> allPlants = Lawnf.GetAllPlants();
			if (allPlants == null)
			{
				return 0;
			}
			int num = 0;
			for (int i = 0; i < allPlants.Count; i++)
			{
				Plant val = allPlants[i];
				if (!((Object)(object)val == null) && !val.isCrashed && !val.hid && val.thePlantHealth > 0 && (int)val.thePlantType == 5168)
				{
					num++;
				}
			}
			return num;
		}
		catch
		{
			return 0;
		}
	}

	internal static int GetDynamicPlantCost(int existingCountOnField = -1)
	{
		int num = ((existingCountOnField >= 0) ? existingCountOnField : CountOnField());
		long num2 = 200L;
		for (int i = 0; i < num; i++)
		{
			num2 *= 2;
			if (num2 > int.MaxValue)
			{
				return int.MaxValue;
			}
		}
		return (int)num2;
	}

	internal static bool IsOurPlant(Plant plant)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		if ((Object)(object)plant == null)
		{
			return false;
		}
		try
		{
			return (int)plant.thePlantType == 5168;
		}
		catch
		{
			return false;
		}
	}

	internal static bool IsOurCardType(PlantType plantType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		return (int)plantType == 5168;
	}
}
