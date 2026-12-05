using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace UltimateDeathObsidianFume.BepInEx;

[HarmonyPatch(typeof(UltimateFume), "DisableParticle")]
internal static class UltimateFumeDisableParticlePatch
{
	private static void Postfix(UltimateFume __instance)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)((Plant)__instance).thePlantType == 1665)
		{
			UltimateDeathObsidianFumePlant component = ((Component)(object)__instance).GetComponent<UltimateDeathObsidianFumePlant>();
			if (!(component == null))
			{
				component.StopShoot();
			}
		}
	}
}
