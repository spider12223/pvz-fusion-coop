using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace SolarHypno.BepInEx;

[HarmonyPatch(typeof(Il2Cpp.Solar.__c), "_SetDamage_b__12_1")]
public static class SolarMethodPatch
{
	[HarmonyPostfix]
	public static void Postfix(ref Plant p, ref bool __result)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)p != (Object)null && p.thePlantType == SolarHypno.PlantID)
		{
			__result = true;
		}
	}
}
