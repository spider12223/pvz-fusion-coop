using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace WildUltimateChomper.BepInEx;

[HarmonyPatch(typeof(TypeMgr), "UncrashablePlant")]
internal static class TypeMgrUncrashablePlantPatch
{
	private const int PlantId = 5187;

	[HarmonyPrefix]
	public static bool Prefix(ref Plant plant, ref bool __result)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		if ((Object)(object)plant != null && (int)plant.thePlantType == 5187)
		{
			__result = true;
			return false;
		}
		return true;
	}
}
