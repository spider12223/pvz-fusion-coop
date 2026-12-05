using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace ThunderCreeper;

[HarmonyPatch(typeof(TypeMgr), "UncrashablePlant")]
public class TypeMgrUncrashablePlantPatch
{
	[HarmonyPrefix]
	public static bool Prefix(ref Plant plant, ref bool __result)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		if ((Object)(object)plant != (Object)null && (int)plant.thePlantType == ThunderCreeper.PlantID)
		{
			__result = true;
			return false;
		}
		return true;
	}
}
