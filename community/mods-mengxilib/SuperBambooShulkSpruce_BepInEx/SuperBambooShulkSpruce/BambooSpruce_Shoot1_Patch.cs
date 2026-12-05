using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace SuperBambooShulkSpruce;

[HarmonyPatch(typeof(BambooSpruce), "Shoot1")]
public static class BambooSpruce_Shoot1_Patch
{
	[HarmonyPrefix]
	public static bool Prefix(BambooSpruce __instance, ref Bullet? __result)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((Object)(object)__instance == null || (int)((Plant)__instance).thePlantType != SuperBambooShulkSpruceComponent.PlantID)
		{
			return true;
		}
		SuperBambooShulkSpruceComponent component = ((Component)(object)__instance).gameObject.GetComponent<SuperBambooShulkSpruceComponent>();
		if (component != null)
		{
			__result = component.AnimShoot_SuperBambooShulkSpruce();
			return false;
		}
		return true;
	}
}
