using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace SolarHypno.BepInEx;

[HarmonyPatch(typeof(UltimateFootballZombie), "AttackEffect")]
public static class UltimateFootballZombie_Patch
{
	[HarmonyPrefix]
	public static bool Prefix(ref Plant plant)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)plant != (Object)null && plant.thePlantType == SolarHypno.PlantID)
		{
			return false;
		}
		return true;
	}
}
