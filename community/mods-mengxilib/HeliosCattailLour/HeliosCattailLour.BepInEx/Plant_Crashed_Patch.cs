using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace HeliosCattailLour.BepInEx;

[HarmonyPatch(typeof(Plant), "Crashed")]
public static class Plant_Crashed_Patch
{
	[HarmonyPrefix]
	public static void PreCrashed(Plant __instance)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		try
		{
			if ((int)__instance.thePlantType == 1707)
			{
				Debug.Log("HeliosCattailLour: Plant crashed detected for HeliosCattailLour");
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("HeliosCattailLour: Error in Plant_Crashed_Patch.PreCrashed: " + ex.Message);
		}
	}
}
