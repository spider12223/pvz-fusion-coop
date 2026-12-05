using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace FireflyLaserUmbrella.BepInEx;

[HarmonyPatch(typeof(Zombie), "Recover")]
public static class ZombieRecoverPatch
{
	public static bool Prefix(Zombie __instance, float value)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Invalid comparison between Unknown and I4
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
						return false;
					}
				}
			}
		}
		catch
		{
		}
		return true;
	}
}
