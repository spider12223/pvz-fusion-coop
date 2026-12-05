using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace SuperMachineObsidianJalapeno.BepInEx;

[HarmonyPatch(typeof(Bucket), "Die")]
public static class BucketDieHealPatch
{
	private const int DisappearHealAmount = 32000;

	[HarmonyPrefix]
	public static void Prefix(Bucket __instance)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Invalid comparison between Unknown and I4
		try
		{
			List<Plant> allPlants = Lawnf.GetAllPlants();
			if (allPlants == null)
			{
				return;
			}
			foreach (Plant item in allPlants)
			{
				if (!((Object)(object)item == null) && !item.isCrashed && (int)item.thePlantType == 5120)
				{
					item.Recover(32000f, (DamageType)0, true, false);
					item.UpdateText();
				}
			}
		}
		catch
		{
		}
	}
}
