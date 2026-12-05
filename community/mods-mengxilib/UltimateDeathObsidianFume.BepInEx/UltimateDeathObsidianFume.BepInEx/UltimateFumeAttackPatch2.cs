using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace UltimateDeathObsidianFume.BepInEx;

[HarmonyPatch(typeof(UltimateFume), "AttackZombie2")]
internal static class UltimateFumeAttackPatch2
{
	private static bool Prefix(UltimateFume __instance)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		return (int)((Plant)__instance).thePlantType != 1665;
	}
}
