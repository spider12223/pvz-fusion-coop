using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace UltimatePortalTallNut.BepInEx;

[HarmonyPatch(typeof(TypeMgr), "UncrashablePlant")]
internal static class TypeMgrUncrashablePlantPatch
{
	[HarmonyPrefix]
	private static bool Prefix(Plant plant, ref bool __result)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		try
		{
			if ((Object)(object)plant != null && (int)plant.thePlantType == 5125)
			{
				__result = true;
				return false;
			}
		}
		catch
		{
		}
		return true;
	}
}
