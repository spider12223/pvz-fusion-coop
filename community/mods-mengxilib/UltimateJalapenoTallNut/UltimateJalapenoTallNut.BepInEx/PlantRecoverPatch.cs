using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace UltimateJalapenoTallNut.BepInEx;

[HarmonyPatch(typeof(Plant), "Recover")]
public static class PlantRecoverPatch
{
	[HarmonyPostfix]
	public static void Postfix(Plant __instance, float health, DamageType damageType, bool particle)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)__instance != null && (int)__instance.thePlantType == 5111 && !__instance.isCrashed && __instance.thePlantHealth > 96000)
			{
				__instance.thePlantHealth = 96000;
				__instance.UpdateText();
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[UltimateJalapenoTallNut] PlantRecoverPatch错误: " + ex.Message);
		}
	}
}
