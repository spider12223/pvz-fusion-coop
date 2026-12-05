using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace UltimateGlimmerCactus.BepInEx;

[HarmonyPatch(typeof(UltimateCactus), "KillZombie")]
public static class UltimateCactus_KillZombie_Patch
{
	[HarmonyPostfix]
	public static void Postfix(UltimateCactus __instance, Zombie zombie)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if (!((Object)(object)__instance == null) && (int)((Plant)__instance).thePlantType == 1701)
		{
			UltimateGlimmerCactusComponent component = ((Component)(object)__instance).GetComponent<UltimateGlimmerCactusComponent>();
			if (component != null)
			{
				component.OnKillZombie(zombie);
			}
		}
	}
}
