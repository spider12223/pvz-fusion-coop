using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace NuclearPuffSquash.BepInEx;

[HarmonyPatch(typeof(PuffSquash), "Awake")]
public static class PuffSquashAwakePatch_Nuclear
{
	[HarmonyPostfix]
	public static void Postfix(PuffSquash __instance)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		_ = ((Plant)__instance).thePlantType;
	}
}
