using Il2Cpp;
using MelonLoader;
using System;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace SuperMachinePot.BepInEx;

public static class PlantHelper
{
	public const int SuperMachinePotPlantId = 1669;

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

	private static bool IsActiveSuperMachinePot(Plant plant)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)plant != null && !plant.isCrashed && plant.thePlantHealth > 0)
		{
			return (int)plant.thePlantType == 1669;
		}
		return false;
	}

	private static void ResolveGrid(Plant plant, out int column, out int row)
	{
		column = plant.thePlantColumn;
		row = plant.thePlantRow;
		if ((UnityEngine.Object)(object)Mouse.Instance == null)
		{
			return;
		}
		try
		{
			Transform transform = ((((Entity)plant).axis != null) ? ((Entity)plant).axis : ((Component)(object)plant).transform);
			if (transform != null)
			{
				int columnFromX = Mouse.Instance.GetColumnFromX(transform.position.x);
				if (columnFromX >= 0)
				{
					column = columnFromX;
				}
			}
		}
		catch
		{
		}
	}

	public static Plant FindSuperMachinePotProtector(Plant centerPlant)
	{
		if ((UnityEngine.Object)(object)centerPlant == null || (UnityEngine.Object)(object)Board.Instance == null)
		{
			return null;
		}
		if (IsActiveSuperMachinePot(centerPlant))
		{
			return centerPlant;
		}
		try
		{
			ResolveGrid(centerPlant, out var column, out var row);
			try
			{
				List<Plant> list = Lawnf.Get3x3Plants(column, row);
				if (list != null)
				{
					foreach (Plant item in list)
					{
						if (IsActiveSuperMachinePot(item))
						{
							return item;
						}
					}
				}
			}
			catch
			{
			}
			Plant[] allPlantsSafe = GetAllPlantsSafe();
			foreach (Plant val in allPlantsSafe)
			{
				if (IsActiveSuperMachinePot(val) && !((UnityEngine.Object)(object)val == (UnityEngine.Object)(object)centerPlant))
				{
					ResolveGrid(val, out var column2, out var row2);
					if (Math.Abs(column2 - column) <= 1 && Math.Abs(row2 - row) <= 1)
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

	public static Plant FindPlantIn3x3Range(Plant centerPlant, int targetPlantType)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Invalid comparison between Unknown and I4
		if (targetPlantType == 1669)
		{
			return FindSuperMachinePotProtector(centerPlant);
		}
		if ((UnityEngine.Object)(object)centerPlant == null || (UnityEngine.Object)(object)Board.Instance == null)
		{
			return null;
		}
		try
		{
			ResolveGrid(centerPlant, out var column, out var row);
			Plant[] allPlantsSafe = GetAllPlantsSafe();
			foreach (Plant val in allPlantsSafe)
			{
				if (!((UnityEngine.Object)(object)val == null) && !((UnityEngine.Object)(object)val == (UnityEngine.Object)(object)centerPlant) && !val.isCrashed && val.thePlantHealth > 0 && (int)val.thePlantType == targetPlantType)
				{
					ResolveGrid(val, out var column2, out var row2);
					if (Math.Abs(column2 - column) <= 1 && Math.Abs(row2 - row) <= 1)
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

	public static bool IsPlantIn3x3RangeOf(Plant plant, int protectorPlantType)
	{
		if (protectorPlantType == 1669)
		{
			return (UnityEngine.Object)(object)FindSuperMachinePotProtector(plant) != null;
		}
		return (UnityEngine.Object)(object)FindPlantIn3x3Range(plant, protectorPlantType) != null;
	}

	public static bool HasPlantOfType(int plantType)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		Plant[] allPlantsSafe = GetAllPlantsSafe();
		foreach (Plant val in allPlantsSafe)
		{
			if ((UnityEngine.Object)(object)val != null && !val.isCrashed && val.thePlantHealth > 0 && (int)val.thePlantType == plantType)
			{
				return true;
			}
		}
		return false;
	}

	public static int GetPlantCountOfType(int plantType)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Invalid comparison between Unknown and I4
		int num = 0;
		Plant[] allPlantsSafe = GetAllPlantsSafe();
		foreach (Plant val in allPlantsSafe)
		{
			if ((UnityEngine.Object)(object)val != null && !val.isCrashed && val.thePlantHealth > 0 && (int)val.thePlantType == plantType)
			{
				num++;
			}
		}
		return num;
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
