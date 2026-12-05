using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace OlivionLunarCabbage.BepInEx;

[HarmonyPatch(typeof(Zombie), "SetFreeze")]
public static class ZombieSetFreezePatch
{
	[HarmonyPrefix]
	public static void Prefix(Zombie __instance, ref float time, int theFreezeLevel)
	{
		if (Core.Buff1Id >= 0 && Lawnf.TravelAdvanced((AdvBuff)Core.Buff1Id) && FrostMoonlightHelper.IsActive())
		{
			time *= 2f;
		}
	}
}
