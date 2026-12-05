using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace UltimateStarGatling.BepInEx;

internal static class UltimateStarGatlingSupernovaPatches
{
	[HarmonyPatch(typeof(SpriteRenderer), "set_color")]
	private static class SpriteRenderer_SetColor_Patch
	{
		[HarmonyPrefix]
		private static void Prefix(SpriteRenderer __instance, ref Color value)
		{
			if (UltimateStarGatlingSupernova._colorPatchDepth <= 0 && UltimateStarGatlingSupernova.ActiveTintTargetCount > 0 && !(__instance == null) && UltimateStarGatlingSupernova.IsTintTarget(__instance.Pointer))
			{
				value = UltimateStarGatlingSupernova.ApplyFullTint(value);
			}
		}
	}
}
