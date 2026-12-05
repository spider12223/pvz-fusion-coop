using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPatch(typeof(Plant))]
public static class PlantPatch
{
	[HarmonyPostfix]
	[HarmonyPatch("UseItem")]
	public static void PostUseItem(Plant __instance, ref BucketType type, ref Bucket bucket)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (CustomCore.CustomUseItems.ContainsKey((__instance.thePlantType, type)))
		{
			CustomCore.CustomUseItems[(__instance.thePlantType, type)](__instance);
			UnityEngine.Object.Destroy(((Component)(object)bucket).gameObject);
		}
	}

	[HarmonyPatch("Start")]
	[HarmonyPostfix]
	public static void PostStart(Plant __instance)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnityEngine.Object)(object)__instance != null) || !CustomCore.CustomOnMixEvent.ContainsKey((__instance.firstParent, __instance.secondParent)))
		{
			return;
		}
		foreach (Action<Plant> item in CustomCore.CustomOnMixEvent[(__instance.firstParent, __instance.secondParent)])
		{
			item(__instance);
		}
	}
}
