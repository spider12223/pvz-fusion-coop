using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace GalaxyUltimateSunflower.BepInEx;

[HarmonyPatch(typeof(Plant), "Start")]
public static class Plant_Start_Patch
{
	[HarmonyPostfix]
	public static void Postfix(Plant __instance)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)__instance.thePlantType == Core.PlantID && ((Component)(object)__instance).gameObject.GetComponent<GalaxyUltimateSunflowerComponent>() == null)
		{
			((Component)(object)__instance).gameObject.AddComponent<GalaxyUltimateSunflowerComponent>();
			Core.Instance.Log.LogInfo("GalaxyUltimateSunflower: 组件已添加到植物上");
		}
	}
}
