using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace UltimateCherryGatlingBlover.BepInEx;

[HarmonyPatch(typeof(Plant), "Shootable")]
public static class Plant_Shootable_WarmUp_Patch
{
	[HarmonyPostfix]
	public static void Postfix(Plant __instance, ref bool __result)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((Object)(object)__instance != null && (int)__instance.thePlantType == 1722)
		{
			UltimateCherryGatlingBloverComponent component = ((Component)(object)__instance).GetComponent<UltimateCherryGatlingBloverComponent>();
			if (component != null && !component.IsCharged())
			{
				__result = false;
			}
		}
	}
}
