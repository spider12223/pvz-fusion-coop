using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace RedRainLotusAloes.BepInEx;

[HarmonyPatch(typeof(Plant), "GetDamage")]
internal static class Plant_GetDamage_RedRainLotusAloes_Patch
{
	private static void Postfix(Plant __instance, ref int __result)
	{
		try
		{
			if (RedRainLotusAloesComponent.IsBuffActive && !((UnityEngine.Object)(object)__instance == null) && __instance.thePlantHealth > 0)
			{
				Math.Max(1, __instance.thePlantMaxHealth);
				_ = __instance.thePlantHealth;
			}
		}
		catch
		{
		}
	}
}
