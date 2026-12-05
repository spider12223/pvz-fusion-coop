using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace LaserIceUmbrella.BepInEx;

[HarmonyPatch(typeof(LaserUmbrella), "DieEventMustExecute")]
public static class LaserIceUmbrellaDieEventPatch
{
	public static bool Prefix(LaserUmbrella __instance, Plant.DieReason reason)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((Object)(object)__instance != null && (int)((Plant)__instance).thePlantType == 816)
		{
			try
			{
				if (((Plant)__instance).thePlantHealth > 0)
				{
					((Plant)__instance).thePlantHealth = 0;
				}
			}
			catch
			{
			}
			return false;
		}
		return true;
	}
}
