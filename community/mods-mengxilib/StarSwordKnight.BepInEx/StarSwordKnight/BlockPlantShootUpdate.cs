using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace StarSwordKnight;

[HarmonyPatch(typeof(Plant), "PlantShootUpdate")]
public static class BlockPlantShootUpdate
{
	private static bool Prefix(Plant __instance)
	{
		if ((Object)(object)__instance != null && ((Component)(object)__instance).GetComponent<StarSwordKnightBehaviour>() != null)
		{
			return false;
		}
		return true;
	}
}
