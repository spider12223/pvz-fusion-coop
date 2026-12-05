using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace OlivionLunarCabbage.BepInEx;

public static class FrostMoonlightHelper
{
	public static bool IsActive()
	{
		if (!((Object)(object)Lunar.Instance == null) && !(((Component)(object)Lunar.Instance).gameObject == null) && ((Component)(object)Lunar.Instance).gameObject.activeInHierarchy && !((Object)(object)Board.Instance == null))
		{
			return Lawnf.GetPlantCount((PlantType)OblivionLunarCabbageComponent.PlantID, Board.Instance) > 0;
		}
		return false;
	}
}
