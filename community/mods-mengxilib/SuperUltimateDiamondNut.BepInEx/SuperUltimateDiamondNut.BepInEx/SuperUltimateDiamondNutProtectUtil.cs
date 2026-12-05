using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace SuperUltimateDiamondNut.BepInEx;

internal static class SuperUltimateDiamondNutProtectUtil
{
	public static bool IsProtectedPlant(Plant plant)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		if ((Object)(object)plant == null)
		{
			return false;
		}
		PlantType thePlantType = plant.thePlantType;
		if ((int)thePlantType != 5126 && (int)thePlantType != 5128 && (int)thePlantType != 5127)
		{
			return (int)thePlantType == 5129;
		}
		return true;
	}
}
