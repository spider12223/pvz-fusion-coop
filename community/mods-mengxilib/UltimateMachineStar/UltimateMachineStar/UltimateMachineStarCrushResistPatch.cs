using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace UltimateMachineStar;

[HarmonyPatch(typeof(Plant), "Crashed")]
public static class UltimateMachineStarCrushResistPatch
{
	[HarmonyPrefix]
	public static bool PreCrashed(Plant __instance)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		return (int)__instance.thePlantType != UltimateMachineStar.PlantID;
	}
}
