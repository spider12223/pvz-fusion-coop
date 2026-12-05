using Il2Cpp;
using MelonLoader;
using System;
using UnityEngine;

namespace SuperMachineTallNut.BepInEx;

public static class PlantHelper
{
	public static Plant[] GetAllPlantsSafe()
	{
		if ((UnityEngine.Object)(object)Board.Instance == null)
		{
			return Array.Empty<Plant>();
		}
		try
		{
			return ((Component)(object)Board.Instance).GetComponentsInChildren<Plant>();
		}
		catch
		{
			return Array.Empty<Plant>();
		}
	}

	public static Plant FindPlantIn3x3Range(Plant centerPlant, int targetPlantType)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)centerPlant == null || (UnityEngine.Object)(object)Board.Instance == null)
		{
			return null;
		}
		try
		{
			int thePlantColumn = centerPlant.thePlantColumn;
			int thePlantRow = centerPlant.thePlantRow;
			Plant[] allPlantsSafe = GetAllPlantsSafe();
			foreach (Plant val in allPlantsSafe)
			{
				if (!((UnityEngine.Object)(object)val == null) && !((UnityEngine.Object)(object)val == (UnityEngine.Object)(object)centerPlant) && !val.isCrashed && val.thePlantHealth > 0 && (int)val.thePlantType == targetPlantType)
				{
					int num = Math.Abs(val.thePlantColumn - thePlantColumn);
					int num2 = Math.Abs(val.thePlantRow - thePlantRow);
					if (num <= 1 && num2 <= 1)
					{
						return val;
					}
				}
			}
		}
		catch
		{
		}
		return null;
	}

	public static void ApplyDamage(Plant plant, int damage)
	{
		if (!((UnityEngine.Object)(object)plant == null) && damage > 0)
		{
			plant.thePlantHealth -= damage;
			plant.UpdateText();
			if (plant.thePlantHealth <= 0)
			{
				plant.thePlantHealth = 0;
				plant.Broken();
			}
		}
	}
}
