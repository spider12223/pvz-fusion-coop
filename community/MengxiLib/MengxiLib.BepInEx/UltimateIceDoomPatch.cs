using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace MengxiLib.MelonLoader;

[HarmonyPatch(typeof(UltimateIceDoom))]
public static class UltimateIceDoomPatch
{
	[HarmonyPatch("Start")]
	[HarmonyPostfix]
	public static void PostStart(UltimateIceDoom __instance)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (!SkinMgr.IsPlantSkinEnable(((Plant)__instance).thePlantType))
		{
			return;
		}
		__instance.targetPrefab = Resources.Load<GameObject>("plants/doomshroom/ultimateicedoom/Target");
		__instance.portalIn = ((Component)(object)__instance).transform.FindChild("PortalIn").gameObject;
		__instance.portalOut = ((Component)(object)__instance).transform.FindChild("PortalOut").gameObject;
		foreach (Transform componentsInChild in ((Component)(object)__instance).transform.GetComponentsInChildren<Transform>(includeInactive: true))
		{
			if (componentsInChild.gameObject.name.StartsWith("bodies_"))
			{
				__instance.bodies.Add(componentsInChild.gameObject);
			}
		}
	}
}
