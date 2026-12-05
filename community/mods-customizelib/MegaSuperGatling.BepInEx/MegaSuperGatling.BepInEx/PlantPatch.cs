using Il2Cpp;
using MelonLoader;
using CustomizeLib.MelonLoader;
using HarmonyLib;
using Unity.VisualScripting;
using UnityEngine;

namespace MegaSuperGatling.BepInEx;

[HarmonyPatch(typeof(Plant))]
public static class PlantPatch
{
	[HarmonyPatch("Start")]
	[HarmonyPostfix]
	public static void PostStart(Plant __instance)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		SuperSnowGatling val = default;
		SuperThreeGatling val2 = default;
		if (Lawnf.TravelAdvanced(((BuffID)(Core.BuffID))) && (((Component)__instance).TryGetComponent<SuperSnowGatling>(out val) || ((Component)__instance).TryGetComponent<SuperThreeGatling>(out val2)))
		{
			DamageAdder damageAdder = ComponentHolderProtocol.AddComponent<DamageAdder>((Object)(object)__instance);
			damageAdder.oriDamage = __instance.attackDamage;
			damageAdder.plant = __instance;
		}
	}
}
