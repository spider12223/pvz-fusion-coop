using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace Regent.BepInEx;

[HarmonyPatch(typeof(Plant), "Crashed")]
public static class PlantCrashedPatch
{
	[HarmonyPrefix]
	public static bool Prefix(Plant __instance)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((Object)(object)__instance != null)
		{
			return (int)__instance.thePlantType != 5130;
		}
		return true;
	}
}
