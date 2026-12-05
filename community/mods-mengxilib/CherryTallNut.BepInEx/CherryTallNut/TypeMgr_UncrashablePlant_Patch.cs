using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace CherryTallNut;

[HarmonyPatch(typeof(TypeMgr), "UncrashablePlant")]
public static class TypeMgr_UncrashablePlant_Patch
{
	[HarmonyPrefix]
	public static bool Prefix(ref Plant plant, ref bool __result)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		try
		{
			if ((Object)(object)plant != null && (int)plant.thePlantType == CherryTallNut.PlantID)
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
