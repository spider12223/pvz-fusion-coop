using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;

namespace SuperMachinePot.BepInEx;

[HarmonyPatch(typeof(Plant), "Crashed", new Type[]
{
	typeof(int),
	typeof(int),
	typeof(Zombie)
})]
public static class PlantCrashedPatch
{
	[HarmonyPrefix]
	public static bool Prefix(Plant __instance, int level, int soundID, Zombie zombie)
	{
		return PlantCrashedPatchCore.Handle(__instance, level, zombie);
	}
}
