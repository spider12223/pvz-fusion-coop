using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace UltimateBambooSpruce;

[HarmonyPatch(typeof(UltimateSpruce), "AttributeEvent")]
public static class UltimateSpruce_AttributeEvent_Patch
{
	[HarmonyPrefix]
	public static bool Prefix(UltimateSpruce __instance)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((Object)(object)__instance == null || (int)((Plant)__instance).thePlantType != UltimateBambooSpruceComponent.PlantID)
		{
			return true;
		}
		UltimateBambooSpruceComponent component = ((Component)(object)__instance).gameObject.GetComponent<UltimateBambooSpruceComponent>();
		if (component == null)
		{
			return true;
		}
		component.HandleAttributeEvent();
		return false;
	}
}
