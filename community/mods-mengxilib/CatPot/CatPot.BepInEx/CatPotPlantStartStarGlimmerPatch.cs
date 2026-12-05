using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace CatPot.BepInEx;

[HarmonyPatch(typeof(Plant), "Start")]
internal static class CatPotPlantStartStarGlimmerPatch
{
	[HarmonyPostfix]
	public static void Postfix(Plant __instance)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (!((UnityEngine.Object)(object)__instance == null) && (int)__instance.thePlantType == 5145 && (int)GameAPP.theGameStatus == 0 && !((UnityEngine.Object)(object)((Entity)__instance).board == null) && UnityEngine.Random.Range(1, 101) <= 10)
			{
				CatPotStarVisual.ApplyStarStateToPlant(__instance);
				((Component)(object)__instance).GetComponent<CatPotComponent>()?.RefreshStarGlimmerStats();
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[CatPot] Plant.Start 星辉: " + ex.Message);
		}
	}
}
