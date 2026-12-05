using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace SuperIceNut.BepInEx;

[HarmonyPatch(typeof(Plant), "Die")]
public static class SuperGoldNut_Die
{
	[HarmonyPrefix]
	public static bool Prefix(Plant __instance, Plant.DieReason reason)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)__instance.thePlantType == SuperIceNut.PlantID)
		{
			((Component)(object)__instance).gameObject.GetComponent<SuperIceNut>().SummonBigNut();
		}
		return true;
	}
}
