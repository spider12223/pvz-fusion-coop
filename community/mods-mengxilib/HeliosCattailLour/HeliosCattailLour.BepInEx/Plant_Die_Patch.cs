using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace HeliosCattailLour.BepInEx;

[HarmonyPatch(typeof(Plant), "Die")]
public static class Plant_Die_Patch
{
	[HarmonyPrefix]
	public static void PreDie(Plant __instance, Plant.DieReason reason)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		try
		{
			if ((int)__instance.thePlantType != 1707)
			{
				return;
			}
			Debug.Log("HeliosCattailLour: Plant death detected for HeliosCattailLour");
			Board instance = Board.Instance;
			List<Zombie> list = (((UnityEngine.Object)(object)instance != null) ? instance.zombieArray : null);
			if (list == null)
			{
				return;
			}
			for (int num = list.Count - 1; num >= 0; num--)
			{
				Zombie val = list[num];
				if ((UnityEngine.Object)(object)val != null)
				{
					_ = val.isMindControlled;
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("HeliosCattailLour: Error in Plant_Die_Patch.PreDie: " + ex.Message);
			Debug.LogError("HeliosCattailLour: Stack trace: " + ex.StackTrace);
		}
	}
}
