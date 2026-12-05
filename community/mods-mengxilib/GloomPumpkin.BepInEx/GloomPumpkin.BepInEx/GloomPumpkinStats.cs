using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace GloomPumpkin.BepInEx;

internal static class GloomPumpkinStats
{
	internal static void ApplySpawnHealth(Plant plant, bool refreshText = true)
	{
		if ((Object)(object)plant == null)
		{
			return;
		}
		try
		{
			plant.thePlantMaxHealth = 4000;
			plant.thePlantHealth = 4000;
			if (refreshText)
			{
				plant.UpdateText();
			}
		}
		catch
		{
		}
	}
}
