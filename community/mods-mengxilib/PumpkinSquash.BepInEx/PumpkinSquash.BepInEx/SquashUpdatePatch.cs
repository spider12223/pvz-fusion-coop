using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace PumpkinSquash.BepInEx;

[HarmonyPatch(typeof(Squash), "SquashUpdate")]
public static class SquashUpdatePatch
{
	[HarmonyPrefix]
	public static bool Prefix(Squash __instance)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)((Plant)__instance).thePlantType != 5082)
		{
			return true;
		}
		if (((Component)(object)__instance).GetComponent<PumpkinSquashComponent>() == null)
		{
			((Component)(object)__instance).gameObject.AddComponent<PumpkinSquashComponent>();
		}
		return false;
	}
}
