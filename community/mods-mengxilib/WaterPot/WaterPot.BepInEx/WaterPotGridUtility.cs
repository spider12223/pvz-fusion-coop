using Il2Cpp;
using MelonLoader;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace WaterPot.BepInEx;

internal static class WaterPotGridUtility
{
	public static bool ContainsWaterPotAt(int column, int row)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Invalid comparison between Unknown and I4
		if (column < 0 || row < 0)
		{
			return false;
		}
		List<Plant> list = null;
		try
		{
			list = Lawnf.Get1x1Plants(column, row);
		}
		catch
		{
			return false;
		}
		if (list == null || list.Count == 0)
		{
			return false;
		}
		for (int num = list.Count - 1; num >= 0; num--)
		{
			Plant val = list[num];
			if (!((Object)(object)val == null) && (int)val.thePlantType == 2012)
			{
				return true;
			}
		}
		return false;
	}

	public static bool HasWaterPotNearby(int column, int row, int detectionRange = 1)
	{
		if ((Object)(object)Board.Instance == null)
		{
			return false;
		}
		if (detectionRange < 0)
		{
			detectionRange = 0;
		}
		for (int i = -detectionRange; i <= detectionRange; i++)
		{
			for (int j = -detectionRange; j <= detectionRange; j++)
			{
				if (ContainsWaterPotAt(column + i, row + j))
				{
					return true;
				}
			}
		}
		return false;
	}
}
