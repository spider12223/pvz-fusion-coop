using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace PresentImitater.BepInEx;

[HarmonyPatch(typeof(Plant), "Start")]
internal static class PresentImitaterStarRollPatch
{
	[HarmonyPostfix]
	private static void Postfix(Plant __instance)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (!((UnityEngine.Object)(object)__instance == null) && (int)__instance.thePlantType == PresentImitater.PlantID && (int)GameAPP.theGameStatus == 0 && !((UnityEngine.Object)(object)((Entity)__instance).board == null) && PresentImitaterStar.Roll())
			{
				PresentImitaterStar.Apply(__instance);
			}
		}
		catch (Exception ex)
		{
			PresentImitaterStar.LogWarning("[礼盒模仿者] Plant.Start 星辉判定失败: " + ex.Message);
		}
	}
}
