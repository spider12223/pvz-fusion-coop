using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace SuperObsidianGatling2;

[HarmonyPatch(typeof(SuperSnowGatling), "TakeDamage")]
internal static class SuperSnowGatling_TakeDamage_Patch
{
	[HarmonyPrefix]
	private static void Prefix(SuperSnowGatling __instance, ref int damage, DamageType damageType)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)__instance == null || (int)((Plant)__instance).thePlantType != SuperObsidianGatling.PlantID)
			{
				return;
			}
			if (damage > 0)
			{
				damage = (int)Math.Ceiling((double)damage * 0.05);
				if (damage < 1)
				{
					damage = 1;
				}
			}
			if (damage > 200)
			{
				damage = 200;
			}
		}
		catch
		{
		}
	}
}
