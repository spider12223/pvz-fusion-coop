using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace SuperDoomSqualour.BepInEx;

[HarmonyPatch(typeof(CattailLour))]
public static class CattailLourPatch
{
	[HarmonyPatch("Shoot1")]
	[HarmonyPrefix]
	public static bool PreShoot1(CattailLour __instance, ref Bullet __result)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)((Plant)__instance).thePlantType != 178 || !((Component)(object)__instance).TryGetComponent(out SuperHypnoDoomCattailLour component))
		{
			return true;
		}
		__result = component.Shoot();
		return false;
	}
}
