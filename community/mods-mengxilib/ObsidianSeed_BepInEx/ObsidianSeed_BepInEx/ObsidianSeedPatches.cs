using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace ObsidianSeed_BepInEx;

[HarmonyPatch(typeof(Plant), "Start")]
public class ObsidianSeedPatches
{
	[HarmonyPostfix]
	public static void StartPostfix(Plant __instance)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)__instance.thePlantType == 266 && ((Component)(object)__instance).GetComponent<ObsidianSeed>() == null)
		{
			((Component)(object)__instance).gameObject.AddComponent<ObsidianSeed>();
		}
	}
}
