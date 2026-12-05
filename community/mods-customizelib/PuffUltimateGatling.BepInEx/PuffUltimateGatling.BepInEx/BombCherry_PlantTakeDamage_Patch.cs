using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace PuffUltimateGatling.BepInEx;

[HarmonyPatch(typeof(BombCherry), "PlantTakeDamage")]
public static class BombCherry_PlantTakeDamage_Patch
{
	[HarmonyPrefix]
	public static bool Prefix(ref Plant plant)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)plant != (Object)null && plant.thePlantType == PuffUltimateGatling.PlantID)
		{
			return false;
		}
		return true;
	}
}
