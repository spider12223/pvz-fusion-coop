using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace FertilizeTallNut.BepInEx;

[HarmonyPatch(typeof(Plant), "Die")]
internal static class FertilizeTallNutDiePatch
{
	[HarmonyPrefix]
	public static void Prefix(Plant __instance, Plant.DieReason reason, ref object __state)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		__state = null;
		try
		{
			if (!((UnityEngine.Object)(object)__instance == null) && (int)__instance.thePlantType == 5144)
			{
				FertilizeTallNutWallNutTakeDamagePatch.ClearAcc(__instance);
				__state = new int[2] { __instance.thePlantColumn, __instance.thePlantRow };
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[FertilizeTallNut] Die Prefix: " + ex.Message);
		}
	}

	[HarmonyPostfix]
	public static void Postfix(object __state)
	{
		try
		{
			if (!(__state is int[] array) || array.Length < 2 || (UnityEngine.Object)(object)Board.Instance == null)
			{
				return;
			}
			int num = array[0];
			int num2 = array[1];
			List<Plant> list = Lawnf.Get3x3Plants(num, num2);
			if (list == null)
			{
				return;
			}
			for (int i = 0; i < list.Count; i++)
			{
				Plant val = list[i];
				if (!((UnityEngine.Object)(object)val == null) && !val.isCrashed)
				{
					val.thePlantHealth = val.thePlantMaxHealth;
					val.UpdateText();
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[FertilizeTallNut] Die Postfix 3×3 回血: " + ex.Message);
		}
	}
}
