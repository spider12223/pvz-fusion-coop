using Il2Cpp;
using MelonLoader;
using CustomizeLib.MelonLoader;
using HarmonyLib;

namespace PuffUltimateChomper.BepInEx;

[HarmonyPatch(typeof(Chomper), "Start")]
public static class ChomperStartPatch
{
	[HarmonyPostfix]
	public static void Postfix(Chomper __instance)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		if (((Plant)__instance).thePlantType == ((ID)(PuffUltimateChomper.PlantID)))
		{
			__instance._ChompRange_k__BackingField = 2f;
		}
	}
}
