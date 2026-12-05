using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace OlivionLunarCabbage.BepInEx;

[HarmonyPatch(typeof(Shooter), "Update")]
public static class ShooterUpdatePatch
{
	[HarmonyPrefix]
	public static bool Prefix(Shooter __instance)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)((Plant)__instance).thePlantType == OblivionLunarCabbageComponent.PlantID)
		{
			if (!(((Plant)__instance).shoot == null))
			{
				return !(((Entity)__instance).axis == null);
			}
			return false;
		}
		return true;
	}
}
