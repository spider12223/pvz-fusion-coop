using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace JalaPuffSquash.BepInEx;

[HarmonyPatch(typeof(Plant), "Start")]
public static class PlantStartPatch
{
	[HarmonyPostfix]
	public static void Postfix(Plant __instance)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)__instance.thePlantType == 6000 && ((Component)(object)__instance).GetComponent<JalaPuffSquashComponent>() == null)
		{
			((Component)(object)__instance).gameObject.AddComponent<JalaPuffSquashComponent>();
		}
	}
}
