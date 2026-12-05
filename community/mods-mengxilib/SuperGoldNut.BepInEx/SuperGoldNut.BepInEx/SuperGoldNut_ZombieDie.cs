using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace SuperGoldNut.BepInEx;

[HarmonyPatch(typeof(Zombie), "Die")]
public static class SuperGoldNut_ZombieDie
{
	[HarmonyPostfix]
	public static void Postfix(Zombie __instance)
	{
		SummonedZombieTracker.OnZombieRemoved(__instance, grantReward: true);
	}
}
