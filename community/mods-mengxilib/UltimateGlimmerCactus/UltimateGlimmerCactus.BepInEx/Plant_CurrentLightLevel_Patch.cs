using Il2Cpp;
using MelonLoader;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace UltimateGlimmerCactus.BepInEx;

public static class Plant_CurrentLightLevel_Patch
{
	public static void Postfix(Plant __instance)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Invalid comparison between Unknown and I4
		if ((Object)(object)__instance == null || __instance.isCrashed || (Object)(object)Board.Instance == null || Lawnf.GetAllPlants() == null)
		{
			return;
		}
		int thePlantColumn = __instance.thePlantColumn;
		int thePlantRow = __instance.thePlantRow;
		List<Plant> allPlants = Lawnf.GetAllPlants();
		for (int i = 0; i < allPlants.Count; i++)
		{
			Plant val = allPlants[i];
			if (!((Object)(object)val == null) && !val.isCrashed && ((Component)(object)val).gameObject.activeInHierarchy && (int)val.thePlantType == 1701 && !((Object)(object)val == (Object)(object)__instance))
			{
				int num = Mathf.Abs(val.thePlantColumn - thePlantColumn);
				int num2 = Mathf.Abs(val.thePlantRow - thePlantRow);
				if (num <= 1 && num2 <= 1)
				{
					__instance.currentLightLevel += 2;
					break;
				}
			}
		}
	}
}
