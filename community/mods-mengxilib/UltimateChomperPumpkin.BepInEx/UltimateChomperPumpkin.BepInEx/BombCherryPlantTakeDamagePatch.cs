using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace UltimateChomperPumpkin.BepInEx;

[HarmonyPatch(typeof(BombCherry), "PlantTakeDamage")]
internal static class BombCherryPlantTakeDamagePatch
{
	[HarmonyPrefix]
	public static bool Prefix(ref Plant plant)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		if ((Object)(object)plant == null)
		{
			return true;
		}
		if ((int)plant.thePlantType != 1790)
		{
			return true;
		}
		if (((Component)(object)plant).gameObject == null)
		{
			return true;
		}
		UltimateChomperPumpkinComponent component = ((Component)(object)plant).gameObject.GetComponent<UltimateChomperPumpkinComponent>();
		if (component != null)
		{
			component.HealFromCherryExplosion(plant);
		}
		return false;
	}
}
