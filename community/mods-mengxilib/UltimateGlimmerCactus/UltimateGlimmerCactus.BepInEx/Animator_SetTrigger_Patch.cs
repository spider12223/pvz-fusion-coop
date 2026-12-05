using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace UltimateGlimmerCactus.BepInEx;

[HarmonyPatch(typeof(Animator), "SetTrigger", new Type[] { typeof(string) })]
public static class Animator_SetTrigger_Patch
{
	[HarmonyPrefix]
	public static bool Prefix(Animator __instance, string name)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Invalid comparison between Unknown and I4
		if (name != "superskill")
		{
			return true;
		}
		if (__instance == null || __instance.gameObject == null)
		{
			return true;
		}
		Plant component = __instance.gameObject.GetComponent<Plant>();
		if ((UnityEngine.Object)(object)component == null || (int)component.thePlantType != 1701)
		{
			return true;
		}
		UltimateGlimmerCactusComponent component2 = __instance.gameObject.GetComponent<UltimateGlimmerCactusComponent>();
		if (component2 == null)
		{
			return false;
		}
		return component2.IsSuperSkillAnimationAllowed();
	}
}
