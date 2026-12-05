using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace GiftMachine.BepInEx;

[HarmonyPatch(typeof(Producer), "ProduceSunWithNoSound")]
internal static class GiftMachineBlockProduceSunNoSoundPatch
{
	[HarmonyPrefix]
	public static bool Prefix(Producer __instance)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		try
		{
			if ((Object)(object)__instance != null && (int)((Plant)__instance).thePlantType == 5146)
			{
				return false;
			}
		}
		catch
		{
		}
		return true;
	}
}
