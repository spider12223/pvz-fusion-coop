using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using UnityEngine;

namespace CherryFume.BepInEx;

internal static class CherryFumePlantDeath
{
	private static readonly HashSet<int> ExplodedPlantIds = new HashSet<int>();

	internal static void Clear()
	{
		ExplodedPlantIds.Clear();
	}

	internal static void TryExplodeOnDeath(Plant plant)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if (!((Object)(object)plant == null) && (int)plant.thePlantType == 5179 && ExplodedPlantIds.Add(((Object)(object)plant).GetInstanceID()))
		{
			CherryFumeExplosionUtil.TriggerCherryExplodeAtPlant(plant, 1800);
		}
	}
}
