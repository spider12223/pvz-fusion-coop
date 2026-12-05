using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace OlivionLunarCabbage.BepInEx;

[HarmonyPatch(typeof(Zombie), "AddfreezeLevel")]
public static class ZombieAddfreezeLevelPatch
{
	[HarmonyPrefix]
	public static void Prefix(Zombie __instance, ref int level)
	{
		if (Core.Buff1Id >= 0 && Lawnf.TravelAdvanced((AdvBuff)Core.Buff1Id) && FrostMoonlightHelper.IsActive())
		{
			level *= 2;
		}
	}
}
