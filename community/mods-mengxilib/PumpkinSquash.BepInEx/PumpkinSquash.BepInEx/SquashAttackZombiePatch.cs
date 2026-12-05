using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace PumpkinSquash.BepInEx;

[HarmonyPatch(typeof(Squash), "AttackZombie")]
public static class SquashAttackZombiePatch
{
	[HarmonyPrefix]
	public static bool Prefix(Squash __instance)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		return (int)((Plant)__instance).thePlantType != 5082;
	}
}
