using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace StarSwordKnight;

[HarmonyPatch(typeof(AlmanacCardUI), "OnPointerClick")]
public static class CardClickFix
{
	private static void Postfix(AlmanacCardUI __instance)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		try
		{
			if ((int)__instance.PlantType == 2100)
			{
				AlmanacPlantMenu val = UnityEngine.Object.FindObjectOfType<AlmanacPlantMenu>();
				if ((UnityEngine.Object)(object)val != null)
				{
					val.SelectCard(__instance);
				}
			}
		}
		catch (Exception ex)
		{
			Core.Err("[邪剑仙] CardClickFix: " + ex.Message);
		}
	}
}
