using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace SuperMachineObsidianJalapeno.BepInEx;

[HarmonyPatch(typeof(ObsidianJalapeno), "AttributeEvent")]
public static class ObsidianJalapenoAttributeEventPatch
{
	[HarmonyPrefix]
	public static bool Prefix(ObsidianJalapeno __instance)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if (!((Object)(object)__instance == null))
		{
			return (int)((Plant)__instance).thePlantType != 5120;
		}
		return true;
	}
}
