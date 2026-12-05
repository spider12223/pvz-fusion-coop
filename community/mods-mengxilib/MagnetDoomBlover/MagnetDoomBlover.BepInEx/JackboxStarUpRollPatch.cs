using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace MagnetDoomBlover.BepInEx;

[HarmonyPatch(typeof(Plant), "Start")]
public static class JackboxStarUpRollPatch
{
	[HarmonyPostfix]
	public static void Postfix(Plant __instance)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (!((UnityEngine.Object)(object)__instance == null) && (int)__instance.thePlantType == 5250 && (int)GameAPP.theGameStatus == 0 && !((UnityEngine.Object)(object)((Entity)__instance).board == null) && StarUpSupport.RollStarUp())
			{
				StarUpSupport.ApplyStarUp(__instance);
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[毁灭三叶草] Plant.Start 星辉判定: " + ex.Message);
		}
	}
}
