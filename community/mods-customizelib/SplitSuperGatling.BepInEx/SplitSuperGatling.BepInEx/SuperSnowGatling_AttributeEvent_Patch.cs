using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace SplitSuperGatling.BepInEx;

[HarmonyPatch(typeof(SuperSnowGatling), "AttributeEvent")]
public static class SuperSnowGatling_AttributeEvent_Patch
{
	[HarmonyPrefix]
	public static bool PreAttributeEvent(SuperGatling __instance)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if ((int)((Plant)__instance).thePlantType == SplitSuperGatling.PlantID)
		{
			SplitSuperGatling splitSuperGatling = default;
			if ((Object)(object)__instance != (Object)null && ((Component)__instance).TryGetComponent<SplitSuperGatling>(out splitSuperGatling) && (Object)(object)splitSuperGatling != (Object)null)
			{
				splitSuperGatling.AttributeEvent();
			}
			return false;
		}
		return true;
	}
}
