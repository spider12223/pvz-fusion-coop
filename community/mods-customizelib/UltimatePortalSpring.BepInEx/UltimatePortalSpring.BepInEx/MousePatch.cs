using Il2Cpp;
using MelonLoader;
using CustomizeLib.MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace UltimatePortalSpring.BepInEx;

[HarmonyPatch(typeof(Mouse))]
public static class MousePatch
{
	[HarmonyPatch("LeftClickWithSomeThing")]
	[HarmonyPostfix]
	public static void PostLeftClickWithSomeThing(Mouse __instance)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)__instance.theItemOnMouse != (Object)null && (Object)(object)__instance.cannonPlant != (Object)null && __instance.cannonPlant.thePlantType == ((ID)(UltimatePortalSpring.PlantID)) && ((Object)__instance.theItemOnMouse).name == "target_portal")
		{
			((Component)__instance.cannonPlant).GetComponent<UltimatePortalSpring>().SetShootTarget(((Vector2)(Camera.main.ScreenToWorldPoint(Input.mousePosition))));
			__instance.ClearItemOnMouse(true);
		}
	}
}
