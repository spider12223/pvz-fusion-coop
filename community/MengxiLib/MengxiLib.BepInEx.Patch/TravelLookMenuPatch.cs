using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using HarmonyLib;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPatch(typeof(TravelLookMenu))]
public static class TravelLookMenuPatch
{
	[HarmonyPatch("GetAdvBuffs")]
	[HarmonyPostfix]
	public static void PostGetAdvBuffs(TravelLookMenu __instance, ref Il2CppSystem.Collections.Generic.List<AdvBuff> __result)
	{
		if (CustomCore.CustomAdvancedBuffs.Count <= 0)
		{
			return;
		}
		foreach (var (num2, _) in CustomCore.CustomAdvancedBuffs)
		{
			if (__instance.showAll)
			{
				__result.Add((AdvBuff)num2);
			}
		}
	}

	[HarmonyPatch("GetDebuffs")]
	[HarmonyPostfix]
	public static void PostGetDebuffs(TravelLookMenu __instance, ref Il2CppSystem.Collections.Generic.List<TravelDebuff> __result)
	{
		if (CustomCore.CustomDebuffs.Count <= 0)
		{
			return;
		}
		foreach (var (num2, _) in CustomCore.CustomDebuffs)
		{
			if (__instance.showAll)
			{
				__result.Add((TravelDebuff)num2);
			}
		}
	}

	[HarmonyPatch("GetUltiBuffs")]
	[HarmonyPostfix]
	public static void PostGetUltimateBuffs(TravelLookMenu __instance, ref ValueTuple<Il2CppSystem.Collections.Generic.List<UltiBuff>, Il2CppSystem.Collections.Generic.List<UltiBuff>> __result)
	{
		if (CustomCore.CustomUltimateBuffs.Count <= 0)
		{
			return;
		}
		foreach (var (num2, _) in CustomCore.CustomUltimateBuffs)
		{
			if (__instance.showAll)
			{
				__result.Item1.Add((UltiBuff)num2);
			}
			if (__instance.showAll)
			{
				__result.Item2.Add((UltiBuff)num2);
			}
		}
	}
}
