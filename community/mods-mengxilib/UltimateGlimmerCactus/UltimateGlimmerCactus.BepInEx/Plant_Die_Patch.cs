using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace UltimateGlimmerCactus.BepInEx;

[HarmonyPatch(typeof(Plant), "Die")]
public static class Plant_Die_Patch
{
	[HarmonyPostfix]
	public static void Postfix(Plant __instance, Plant.DieReason reason)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)__instance == null) && (int)__instance.thePlantType == 1701)
		{
			UltimateGlimmerCactusComponent component = ((Component)(object)__instance).GetComponent<UltimateGlimmerCactusComponent>();
			if (component != null)
			{
				component.OnDeath(reason);
			}
		}
	}
}
