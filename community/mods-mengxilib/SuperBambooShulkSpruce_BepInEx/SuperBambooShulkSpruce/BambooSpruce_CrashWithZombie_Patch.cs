using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace SuperBambooShulkSpruce;

[HarmonyPatch(typeof(BambooSpruce), "CrashWithZombie")]
public static class BambooSpruce_CrashWithZombie_Patch
{
	[HarmonyPrefix]
	public static bool Prefix(BambooSpruce __instance, ref Zombie zombie)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((Object)(object)__instance == null || (int)((Plant)__instance).thePlantType != SuperBambooShulkSpruceComponent.PlantID)
		{
			return true;
		}
		if ((Object)(object)zombie == null || zombie.isMindControlled)
		{
			return false;
		}
		SuperBambooShulkSpruceComponent component = ((Component)(object)__instance).gameObject.GetComponent<SuperBambooShulkSpruceComponent>();
		if (component != null)
		{
			component.HandleCrashWithZombie(zombie);
			return false;
		}
		return true;
	}
}
