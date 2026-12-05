using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace SuperObsidianGatling2;

internal static class StarEffectHelper
{
	internal static bool IsRedirectingDamage;

	internal static System.Collections.Generic.HashSet<IntPtr> RedirectingPlants = new System.Collections.Generic.HashSet<IntPtr>();

	internal static Plant FindStarCarrierIn3x3(Plant centerPlant)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)centerPlant == null)
			{
				return null;
			}
			Il2CppSystem.Collections.Generic.List<Plant> rangePlants = Lawnf.GetRangePlants(centerPlant.thePlantColumn, centerPlant.thePlantRow, 1);
			if (rangePlants == null || rangePlants.Count <= 0)
			{
				return null;
			}
			for (int i = 0; i < rangePlants.Count; i++)
			{
				Plant val = rangePlants[i];
				if (!((UnityEngine.Object)(object)val == null) && (int)val.thePlantType == SuperObsidianGatling.PlantID && val.starUp && !val.isCrashed && val.thePlantHealth > 0)
				{
					return val;
				}
			}
		}
		catch
		{
		}
		return null;
	}
}
