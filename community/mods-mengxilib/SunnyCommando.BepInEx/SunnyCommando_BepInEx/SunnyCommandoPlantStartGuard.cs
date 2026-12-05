using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace SunnyCommando_BepInEx;

[HarmonyPatch(typeof(Plant))]
internal static class SunnyCommandoPlantStartGuard
{
	[HarmonyPrefix]
	[HarmonyPatch("Start")]
	private static bool Prefix(Plant __instance)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		if ((Object)(object)__instance == null)
		{
			return true;
		}
		if ((int)__instance.thePlantType != 806)
		{
			return true;
		}
		if (((Entity)__instance).axis == null)
		{
			((Entity)__instance).axis = ((Component)(object)__instance).transform;
		}
		return !((Object)(object)((Entity)__instance).board == null);
	}
}
