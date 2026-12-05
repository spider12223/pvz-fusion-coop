using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace UltimateCherryGatlingBlover.BepInEx;

[HarmonyPatch(typeof(UltimateGatlingBlover), "AttributeEvent")]
public static class UltimateGatlingBlover_AttributeEvent_Patch
{
	[HarmonyPrefix]
	public static bool Prefix(UltimateGatlingBlover __instance)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((Object)(object)__instance != null && (int)((Plant)__instance).thePlantType == 1722)
		{
			UltimateCherryGatlingBloverComponent component = ((Component)(object)__instance).GetComponent<UltimateCherryGatlingBloverComponent>();
			if (component != null)
			{
				component.AnimShoot();
				return false;
			}
			Debug.LogError("[UltimateCherryGatlingBlover] Component not found!");
		}
		return true;
	}
}
