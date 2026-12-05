using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace SuperUltimateDiamondNut.BepInEx;

[HarmonyPatch(typeof(TypeMgr), "UncrashablePlant")]
internal static class SuperUltimateDiamondNutUncrashablePlantPatch
{
	[HarmonyPrefix]
	private static bool Prefix(ref Plant plant, ref bool __result)
	{
		if ((Object)(object)plant != null && SuperUltimateDiamondNutProtectUtil.IsProtectedPlant(plant))
		{
			__result = true;
			return false;
		}
		return true;
	}
}
