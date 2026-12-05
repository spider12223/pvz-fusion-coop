using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace PlanternDoomShroom.BepInEx;

internal static class PlanternFusionAttackPatches
{
	[HarmonyPatch(typeof(Plant), "GetDamage", new Type[] { typeof(int) })]
	internal static class Plant_GetDamage_PlanternFusionBuff
	{
		[HarmonyPostfix]
		private static void Postfix(Plant __instance, ref int __result)
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			if (PlanternDoomShroomGameState.ExplosionEffectsActive && !((UnityEngine.Object)(object)__instance == null) && PlanternFusionRegistry.ContainsPlanternInFusionRecipe(__instance.thePlantType))
			{
				int currentAttackBonus = PlanternFusionAttackBuff.GetCurrentAttackBonus();
				if (currentAttackBonus > 0)
				{
					__result += currentAttackBonus;
				}
			}
		}
	}
}
