using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace UltimateDoomMinigun.BepInEx;

[HarmonyPatch(typeof(Plant), "Shootable")]
public static class Plant_Shootable_Patch
{
	[HarmonyPostfix]
	public static void Postfix(Plant __instance, ref bool __result)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		if ((Object)(object)__instance != (Object)null && (int)__instance.thePlantType == UltimateDoomMinigun.PlantID && (Lawnf.TravelAdvanced((AdvBuff)2) & __result))
		{
			((Entity)__instance).anim.Play("shooting");
		}
	}
}
