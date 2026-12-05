using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace FireflyLaserUmbrella.BepInEx;

[HarmonyPatch(typeof(Zombie), "Update")]
public static class ZombieUpdatePatch
{
	private static Dictionary<Zombie, int> lastHealthDict = new Dictionary<Zombie, int>();

	public static void Postfix(Zombie __instance)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Invalid comparison between Unknown and I4
		if ((Object)(object)__instance == null || ((Component)(object)__instance).gameObject == null || !((Component)(object)__instance).gameObject.activeInHierarchy || __instance.theHealth <= 0 || __instance.beforeDying)
		{
			return;
		}
		bool flag = false;
		try
		{
			Plant[] allPlantsSafe = PlantHelper.GetAllPlantsSafe();
			if ((Object)(object)Board.Instance != null && allPlantsSafe != null && allPlantsSafe.Length != 0)
			{
				Plant[] array = allPlantsSafe;
				foreach (Plant val in array)
				{
					if ((Object)(object)val != null && ((Component)(object)val).gameObject != null && ((Component)(object)val).gameObject.activeInHierarchy && (int)val.thePlantType == 573 && val.thePlantHealth > 0 && !val.dying)
					{
						flag = true;
						break;
					}
				}
			}
		}
		catch
		{
			return;
		}
		try
		{
			int num = (int)__instance.theHealth;
			if (lastHealthDict.TryGetValue(__instance, out var value))
			{
				if (flag && num > value)
				{
					__instance.theHealth = value;
					lastHealthDict[__instance] = value;
				}
				else
				{
					lastHealthDict[__instance] = num;
				}
			}
			else
			{
				lastHealthDict[__instance] = num;
			}
		}
		catch
		{
		}
	}
}
