using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;

namespace UltimateDevourChomper.BepInEx;

internal static class PlantUnlockPatch
{
	[HarmonyPatch(typeof(PlantDataManager), "IsUnlocked", new Type[] { typeof(PlantType) })]
	internal static class IsUnlockedPatch
	{
		[HarmonyPrefix]
		private static bool Prefix(PlantType plantType, ref bool __result)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Invalid comparison between Unknown and I4
			if ((int)plantType == 5252)
			{
				__result = true;
				return false;
			}
			return true;
		}
	}
}
