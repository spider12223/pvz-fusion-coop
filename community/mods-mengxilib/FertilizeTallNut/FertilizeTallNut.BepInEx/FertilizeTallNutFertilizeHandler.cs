using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace FertilizeTallNut.BepInEx;

internal static class FertilizeTallNutFertilizeHandler
{
	internal static void OnFertilizeOnTallNutSlot(Plant plant)
	{
		if (!((Object)(object)plant == null) && !plant.isCrashed && FertilizeTallNutFertilizeTargetGate.HasFertilizeUseContext && FertilizeTallNutFertilizeTargetGate.CellHadNativeTallNutBeforeFertilize)
		{
			plant.Die((Plant.DieReason)0);
			if ((Object)(object)CreatePlant.Instance != null)
			{
				CreatePlant.Instance.SetPlant(plant.thePlantColumn, plant.thePlantRow, (PlantType)5144, (Plant)null, default(Vector2), false, true, (Plant)null);
			}
		}
	}
}
