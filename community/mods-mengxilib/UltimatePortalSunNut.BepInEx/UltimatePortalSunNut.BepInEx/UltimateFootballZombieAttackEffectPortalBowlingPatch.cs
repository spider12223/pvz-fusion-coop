using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace UltimatePortalSunNut.BepInEx;

[HarmonyPatch(typeof(UltimateFootballZombie), "AttackEffect")]
public static class UltimateFootballZombieAttackEffectPortalBowlingPatch
{
	[HarmonyPrefix]
	public static bool Prefix(Plant plant)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((Object)(object)plant != null)
		{
			return (int)plant.thePlantType != 5088;
		}
		return true;
	}
}
