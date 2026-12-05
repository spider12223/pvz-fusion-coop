using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace CherryPepperSuperHypnoDoom.BepInEx;

[HarmonyPatch(typeof(Plant))]
public static class PlantPatch
{
	[HarmonyPatch("Die")]
	[HarmonyPrefix]
	public static bool PreDie(Plant __instance, Plant.DieReason reason)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)__instance.thePlantType == 5188 && ((Component)(object)__instance).TryGetComponent(out CherryPepperSuperHypnoDoomMono component) && component != null && !component.hasExploded && ((Entity)__instance).axis != null)
		{
			component.AnimExplode();
		}
		return true;
	}
}
