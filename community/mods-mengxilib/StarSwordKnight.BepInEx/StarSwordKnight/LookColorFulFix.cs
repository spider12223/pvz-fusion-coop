using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace StarSwordKnight;

[HarmonyPatch(typeof(AlmanacPlantMenu), "LookColorFul")]
public static class LookColorFulFix
{
	internal static void ShowOurCard(AlmanacPlantMenu menu)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)menu == null)
			{
				return;
			}
			foreach (AlmanacCardUI componentsInChild in ((Component)(object)menu).GetComponentsInChildren<AlmanacCardUI>(true))
			{
				if (!((UnityEngine.Object)(object)componentsInChild == null) && (int)componentsInChild.PlantType == 2100)
				{
					((Component)(object)componentsInChild).gameObject.SetActive(value: true);
				}
			}
		}
		catch (Exception ex)
		{
			Core.Err("[邪剑仙] 分区显示: " + ex.Message);
		}
	}

	private static void Postfix(AlmanacPlantMenu __instance)
	{
		ShowOurCard(__instance);
	}
}
