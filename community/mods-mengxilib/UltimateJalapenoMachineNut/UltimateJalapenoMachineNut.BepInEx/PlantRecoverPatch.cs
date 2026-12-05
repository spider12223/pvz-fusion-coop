using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace UltimateJalapenoMachineNut.BepInEx;

[HarmonyPatch(typeof(Plant), "Recover")]
public static class PlantRecoverPatch
{
	[HarmonyPrefix]
	public static void Prefix(Plant __instance, ref float health, DamageType damageType, bool particle)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)__instance != null && (int)__instance.thePlantType == 5110 && !__instance.isCrashed)
			{
				float num = __instance.thePlantMaxHealth;
				if (health >= 100000f || Math.Abs(health - num) < 1000f)
				{
					float num2 = ((!(Math.Abs(health - num) < 1000f)) ? (health / num) : 1f);
					health = 32000f * num2;
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[UltimateJalapenoMachineNut] PlantRecoverPatch Prefix错误: " + ex.Message);
		}
	}
}
