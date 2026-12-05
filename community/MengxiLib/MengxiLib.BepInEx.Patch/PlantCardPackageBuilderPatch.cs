using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPatch(typeof(PlantCardPackageBuilder))]
public static class PlantCardPackageBuilderPatch
{
	[HarmonyPatch("Start")]
	[HarmonyPriority(0)]
	[HarmonyPostfix]
	public static void PostStart(PlantCardPackageBuilder __instance)
	{
		SelectCustomPlants.InitButton();
		PatchMgr.ShowCustomCards((MonoBehaviour)(object)__instance);
	}
}
