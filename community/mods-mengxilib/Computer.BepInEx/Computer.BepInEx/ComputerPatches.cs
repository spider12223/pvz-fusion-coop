using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace Computer.BepInEx;

internal static class ComputerPatches
{
	[HarmonyPatch(typeof(Producer), "ProduceSun")]
	internal static class ComputerBlockProduceSunPatch
	{
		[HarmonyPrefix]
		private static bool Prefix(Producer __instance)
		{
			return !IsComputerProducer(__instance);
		}
	}

	[HarmonyPatch(typeof(Producer), "ProduceSunWithNoSound")]
	internal static class ComputerBlockProduceSunNoSoundPatch
	{
		[HarmonyPrefix]
		private static bool Prefix(Producer __instance)
		{
			return !IsComputerProducer(__instance);
		}
	}

	[HarmonyPatch(typeof(Board), "Start")]
	internal static class ComputerBoardStartPatch
	{
		[HarmonyPostfix]
		private static void Postfix()
		{
			ComputerZombieFreeze.ResetLevel();
		}
	}

	[HarmonyPatch(typeof(Board), "Update")]
	internal static class ComputerBoardUpdatePatch
	{
		[HarmonyPostfix]
		private static void Postfix()
		{
			ComputerZombieFreeze.Tick();
		}
	}

	[HarmonyPatch(typeof(Zombie), "Die")]
	internal static class ComputerZombieDieReleaseFreezePatch
	{
		[HarmonyPrefix]
		private static void Prefix(Zombie __instance)
		{
			ComputerZombieFreeze.ReleaseOnDeath(__instance);
		}
	}

	private static bool IsComputerProducer(Producer p)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((Object)(object)p != null)
		{
			return (int)((Plant)p).thePlantType == 5161;
		}
		return false;
	}
}
