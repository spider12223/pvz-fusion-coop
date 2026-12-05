using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace HypnoSquash.BepInEx;

[HarmonyPatch(typeof(PlantDataManager), "Init")]
internal static class PlantDataManagerInit_DedupeChomperSquashPatch
{
	private static void Prefix()
	{
		try
		{
			PlantPrefabNameFix.DedupeGameObjectNameGlobal("ChomperSquash", "ChomperSquash__dup");
		}
		catch
		{
		}
	}
}
