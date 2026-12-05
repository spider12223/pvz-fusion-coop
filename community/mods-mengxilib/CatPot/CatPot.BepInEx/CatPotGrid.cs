using Il2Cpp;
using MelonLoader;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace CatPot.BepInEx;

internal static class CatPotGrid
{
	internal static bool ShooterOnCatPot(Plant from)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Invalid comparison between Unknown and I4
		if ((Object)(object)from == null || from.isCrashed)
		{
			return false;
		}
		try
		{
			List<Plant> list = Lawnf.Get1x1Plants(from.thePlantColumn, from.thePlantRow);
			if (list == null)
			{
				return false;
			}
			for (int i = 0; i < list.Count; i++)
			{
				Plant val = list[i];
				if (!((Object)(object)val == null) && !val.isCrashed && (int)val.thePlantType == 5145)
				{
					return true;
				}
			}
		}
		catch
		{
		}
		return false;
	}
}
