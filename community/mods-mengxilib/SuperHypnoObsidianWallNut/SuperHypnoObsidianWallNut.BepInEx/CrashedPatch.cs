using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace SuperHypnoObsidianWallNut.BepInEx;

[HarmonyPatch(typeof(Plant), "Crashed")]
public static class CrashedPatch
{
	[HarmonyPrefix]
	public static bool Prefix(Plant __instance, int level, int soundID, Zombie zombie)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)__instance.thePlantType == SuperHypnoObsidianWallNut.PlantID)
		{
			SuperHypnoObsidianWallNut component = ((Component)(object)__instance).gameObject.GetComponent<SuperHypnoObsidianWallNut>();
			if (component != null)
			{
				component.HandleTireCrash(zombie);
				return false;
			}
		}
		return true;
	}
}
