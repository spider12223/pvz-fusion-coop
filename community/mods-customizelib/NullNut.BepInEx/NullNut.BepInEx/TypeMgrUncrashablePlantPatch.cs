using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace NullNut.BepInEx;

[HarmonyPatch(typeof(TypeMgr), "UncrashablePlant")]
public class TypeMgrUncrashablePlantPatch
{
	[HarmonyPrefix]
	public static bool Prefix(ref Plant plant, ref bool __result)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		if (plant != null && (int)plant.thePlantType == NullNut.PlantID)
		{
			__result = true;
			return false;
		}
		return true;
	}
}
