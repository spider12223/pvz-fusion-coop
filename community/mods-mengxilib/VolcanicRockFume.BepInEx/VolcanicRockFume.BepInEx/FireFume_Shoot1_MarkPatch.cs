using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace VolcanicRockFume.BepInEx;

[HarmonyPatch(typeof(FireFume), "Shoot1")]
internal static class FireFume_Shoot1_MarkPatch
{
	private static void Postfix(FireFume __instance)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		try
		{
			if (!((Object)(object)__instance == null) && (int)((Plant)__instance).thePlantType == VolcanicRockFume.PlantID)
			{
				VolcanicRockFumeFxScope.CurrentFireFume = __instance;
			}
		}
		catch
		{
		}
	}
}
