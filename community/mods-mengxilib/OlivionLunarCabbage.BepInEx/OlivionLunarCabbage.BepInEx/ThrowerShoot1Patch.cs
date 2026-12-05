using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace OlivionLunarCabbage.BepInEx;

[HarmonyPatch(typeof(Thrower), "Shoot1")]
public static class ThrowerShoot1Patch
{
	[HarmonyPrefix]
	public static bool Prefix(Thrower __instance, ref Bullet __result)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)((Plant)__instance).thePlantType != OblivionLunarCabbageComponent.PlantID)
		{
			return true;
		}
		if (((Plant)__instance).shoot == null || ((Entity)__instance).axis == null)
		{
			__result = null;
			return false;
		}
		return true;
	}
}
