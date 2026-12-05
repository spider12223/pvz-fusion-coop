using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace SuperMachineObsidianJalapeno.BepInEx;

[HarmonyPatch(typeof(BoardAction), "CreateFireLine")]
public static class FireLineHealPatch
{
	[HarmonyPostfix]
	public static void Postfix()
	{
		FreezeHealPatch.HealAllSuperPlants();
	}
}
