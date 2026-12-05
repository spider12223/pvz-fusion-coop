using Il2Cpp;
using MelonLoader;
using Il2CppAlmanacData;
using HarmonyLib;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPatch(typeof(AlmanacDataLoader))]
internal static class AlmanacSnapshotCompat
{
	[HarmonyPatch("LoadPlantData")]
	[HarmonyPrefix]
	private static void PreLoadPlant()
	{
		AlmanacFixCompat.SnapPlant();
	}

	[HarmonyPatch("LoadPlantData")]
	[HarmonyPostfix]
	private static void PostLoadPlant()
	{
		AlmanacFixCompat.RestorePlant("LoadPlantData");
		AlmanacFixCompat.EnsureAllCustom();
	}

	[HarmonyPatch("LoadZombieData")]
	[HarmonyPrefix]
	private static void PreLoadZombie()
	{
		AlmanacFixCompat.SnapZombie();
	}

	[HarmonyPatch("LoadZombieData")]
	[HarmonyPostfix]
	private static void PostLoadZombie()
	{
		AlmanacFixCompat.RestoreZombie("LoadZombieData");
		AlmanacFixCompat.EnsureAllCustom();
	}

	[HarmonyPatch("Reload")]
	[HarmonyPrefix]
	private static void PreReload()
	{
		AlmanacFixCompat.SnapPlant();
		AlmanacFixCompat.SnapZombie();
	}

	[HarmonyPatch("Reload")]
	[HarmonyPostfix]
	private static void PostReload()
	{
		AlmanacFixCompat.RestorePlant("Reload");
		AlmanacFixCompat.RestoreZombie("Reload");
		AlmanacFixCompat.EnsureAllCustom();
	}
}
