using Il2Cpp;
using MelonLoader;
using CustomizeLib.MelonLoader;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace UltimateCornFume.BepInEx;

[HarmonyPatch(typeof(Plant))]
public static class PlantPatch
{
	[HarmonyPatch("SearchZombie")]
	[HarmonyPostfix]
	public static void PostSearchZombie(Plant __instance, ref GameObject __result)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		if (__instance.thePlantType == ((ID)(UltimateCornFume.PlantID)))
		{
			var enumerator = ((Component)__instance).GetComponent<CornFume>().GetZombies().GetEnumerator();
			if (enumerator.MoveNext())
			{
				Zombie current = enumerator.Current;
				__result = ((Component)current).gameObject;
			}
		}
	}

	[HarmonyPatch("Die")]
	[HarmonyPrefix]
	public static void PostDieEvent(Plant __instance, Plant.DieReason reason)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected I4, but got Unknown
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		bool flag = __instance.thePlantType == ((ID)(UltimateCornFume.PlantID)) && (int)reason == 2;
		bool flag2 = flag;
		if (flag2)
		{
			BoxType boxType = ((Entity)__instance).board.GetBoxType(__instance.thePlantColumn, __instance.thePlantRow);
			bool flag3;
			switch ((int)boxType - 1)
			{
			case 0:
			case 2:
			case 4:
				flag3 = true;
				break;
			default:
				flag3 = false;
				break;
			}
			flag2 = flag3;
		}
		if (flag2)
		{
			Lawnf.SetDroppedCard(((Vector2)(((Component)((Entity)__instance).axis).transform.position)), (PlantType)970, 0);
		}
	}
}
