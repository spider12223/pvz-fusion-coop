using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using HarmonyLib;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPatch(typeof(TravelPackage))]
public static class TravelPackagePatch
{
	[HarmonyPatch("Init")]
	[HarmonyPostfix]
	public static void PostInit(TravelPackage __instance)
	{
		foreach (KeyValuePair<int, (string, ZombieType, Func<bool>)> customDebuff in CustomCore.CustomDebuffs)
		{
			customDebuff.Deconstruct(out var key, out var value);
			int num = key;
			if (value.Item3() && !TravelMgr.Instance.data.travelDebuffs.Contains((TravelDebuff)num))
			{
				__instance.Debuffs.Add((TravelDebuff)num);
			}
		}
	}
}
