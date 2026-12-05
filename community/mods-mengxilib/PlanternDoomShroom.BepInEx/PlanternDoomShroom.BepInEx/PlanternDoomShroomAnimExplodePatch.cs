using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace PlanternDoomShroom.BepInEx;

[HarmonyPatch(typeof(DoomShroom), "AnimExplode")]
internal static class PlanternDoomShroomAnimExplodePatch
{
	[HarmonyPrefix]
	public static bool Prefix(DoomShroom __instance)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((Object)(object)__instance == null || (int)((Plant)__instance).thePlantType != 5157)
		{
			return true;
		}
		PlanternDoomShroomFieldEffect.Apply((Plant)(object)__instance);
		try
		{
			((Plant)__instance).Die((Plant.DieReason)0);
		}
		catch
		{
		}
		return false;
	}
}
