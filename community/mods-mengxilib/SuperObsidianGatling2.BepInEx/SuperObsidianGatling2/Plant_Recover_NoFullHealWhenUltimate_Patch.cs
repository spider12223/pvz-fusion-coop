using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace SuperObsidianGatling2;

[HarmonyPatch(typeof(Plant), "Recover", new Type[]
{
	typeof(float),
	typeof(DamageType),
	typeof(bool),
	typeof(bool)
})]
internal static class Plant_Recover_NoFullHealWhenUltimate_Patch
{
	[HarmonyPrefix]
	private static bool Prefix(Plant __instance, ref float health, DamageType damageType, bool particle, bool continuous)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)__instance == null)
			{
				return true;
			}
			if ((int)__instance.thePlantType != SuperObsidianGatling.PlantID)
			{
				return true;
			}
			if (__instance.starUp)
			{
				return true;
			}
			int thePlantMaxHealth = __instance.thePlantMaxHealth;
			if (thePlantMaxHealth <= 0)
			{
				return true;
			}
			if (health >= (float)thePlantMaxHealth - 0.01f && __instance.thePlantHealth < thePlantMaxHealth)
			{
				return false;
			}
		}
		catch
		{
		}
		return true;
	}
}
