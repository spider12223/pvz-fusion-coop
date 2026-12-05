using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace UltimateGlimmerCactus.BepInEx;

[HarmonyPatch(typeof(UltimateCactus), "OnFixedUpdate")]
public static class UltimateCactus_Update_Patch
{
	[HarmonyPrefix]
	public static bool Prefix(UltimateCactus __instance)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		if ((Object)(object)__instance == null || (int)((Plant)__instance).thePlantType != 1701)
		{
			return true;
		}
		if ((int)((Plant)__instance).theStatus == 13)
		{
			((Plant)__instance).theStatus = (PlantStatus)0;
		}
		return true;
	}
}
