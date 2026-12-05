using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace UltimateJalapenoMachineNut.BepInEx;

[HarmonyPatch(typeof(Plant), "UpdateText")]
public static class PlantUpdateTextPatch
{
	[HarmonyPrefix]
	private static void Prefix(Plant __instance, ref int __state)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		try
		{
			if ((Object)(object)__instance != null && (int)__instance.thePlantType == 5110 && !__instance.isCrashed)
			{
				__state = __instance.thePlantMaxHealth;
				__instance.thePlantMaxHealth = 32000;
			}
		}
		catch
		{
		}
	}

	[HarmonyPostfix]
	private static void Postfix(Plant __instance, int __state)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		try
		{
			if ((Object)(object)__instance != null && (int)__instance.thePlantType == 5110 && !__instance.isCrashed)
			{
				if (__state > 0)
				{
					__instance.thePlantMaxHealth = __state;
				}
				else
				{
					__instance.thePlantMaxHealth = 1000000000;
				}
			}
		}
		catch
		{
		}
	}
}
