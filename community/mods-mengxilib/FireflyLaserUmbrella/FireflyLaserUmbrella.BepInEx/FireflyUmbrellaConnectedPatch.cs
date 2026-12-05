using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace FireflyLaserUmbrella.BepInEx;

[HarmonyPatch(typeof(LaserUmbrella), "Connected")]
public static class FireflyUmbrellaConnectedPatch
{
	public static bool Prefix(LaserUmbrella __instance, Plant plant)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if (!((Object)(object)__instance == null))
		{
			return (int)((Plant)__instance).thePlantType != 573;
		}
		return true;
	}
}
