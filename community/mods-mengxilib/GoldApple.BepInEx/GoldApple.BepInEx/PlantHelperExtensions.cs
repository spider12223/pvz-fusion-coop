using Il2Cpp;
using MelonLoader;
using System;
using UnityEngine;

namespace GoldApple.BepInEx;

public static class PlantHelperExtensions
{
	public static Plant FindStarUpGoldAppleIn3x3Range(Plant centerPlant)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)centerPlant == null || (UnityEngine.Object)(object)Board.Instance == null)
		{
			return null;
		}
		try
		{
			int thePlantColumn = centerPlant.thePlantColumn;
			int thePlantRow = centerPlant.thePlantRow;
			Plant[] allPlantsSafe = PlantHelper.GetAllPlantsSafe();
			foreach (Plant val in allPlantsSafe)
			{
				if (!((UnityEngine.Object)(object)val == null) && !((UnityEngine.Object)(object)val == (UnityEngine.Object)(object)centerPlant) && !val.isCrashed && val.thePlantHealth > 0 && (int)val.thePlantType == 4035 && StarUpHelper.HasStarUp(val))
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
}
