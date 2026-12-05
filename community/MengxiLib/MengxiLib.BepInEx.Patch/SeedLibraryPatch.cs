using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPatch(typeof(SeedLibrary))]
public static class SeedLibraryPatch
{
	[HarmonyPatch("Awake")]
	[HarmonyPriority(0)]
	[HarmonyPostfix]
	public static void PostAwake(SeedLibrary __instance)
	{
		SelectCustomPlants.InitButton();
		PatchMgr.ShowCustomCards((MonoBehaviour)(object)__instance);
	}
}
