using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace GoldApple.BepInEx;

public static class StarUpUsageExamples
{
	[HarmonyPatch(typeof(Plant), "TakeDamage")]
	public static class PlantTakeDamageStarUpExample
	{
		[HarmonyPostfix]
		public static void Postfix(Plant __instance, int damage)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Invalid comparison between Unknown and I4
			if (((int)__instance.thePlantType != 4035 || !StarUpHelper.HasStarUp(__instance)) && !StarUpHelper.HasStarUp(__instance) && (UnityEngine.Object)(object)PlantHelperExtensions.FindStarUpGoldAppleIn3x3Range(__instance) != null)
			{
				StarUpHelper.ApplyStarUp(__instance);
			}
		}
	}

	[HarmonyPatch(typeof(Money), "ReinforcePlant", new Type[] { typeof(Plant) })]
	public static class MoneyReinforceStarUpExample
	{
		[HarmonyPostfix]
		public static void Postfix(Plant plant)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Invalid comparison between Unknown and I4
			if (!((UnityEngine.Object)(object)plant == null) && (int)plant.thePlantType == 4035 && StarUpHelper.HasStarUp(plant))
			{
				StarUpHelper.ApplyStarUpTo3x3Range(plant);
			}
		}
	}

	[HarmonyPatch(typeof(Plant), "Start")]
	public static class PlantStartStarUpExample
	{
		[HarmonyPostfix]
		public static void Postfix(Plant __instance)
		{
		}
	}

	public static void Example1_ApplyStarUpInSkill()
	{
	}
}
