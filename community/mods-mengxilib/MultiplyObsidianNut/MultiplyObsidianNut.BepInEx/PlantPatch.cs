using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace MultiplyObsidianNut.BepInEx;

[HarmonyPatch(typeof(Plant))]
[HarmonyPatch("TakeDamage")]
public static class PlantPatch
{
	private static bool isProcessingDamage;

	private static Plant cachedNutPlant;

	private static float cacheInvalidationTimer;

	private const float CACHE_INVALIDATION_INTERVAL = 0.2f;

	[HarmonyPrefix]
	public static bool Prefix(Plant __instance, ref int damage, DamageType damageType)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		try
		{
			if (isProcessingDamage)
			{
				return true;
			}
			if ((int)__instance.thePlantType == MultiplyObsidianNut.PlantID)
			{
				damage = 1;
				return true;
			}
			if (!isProcessingDamage)
			{
				isProcessingDamage = true;
				try
				{
					Plant val = GetCachedNutPlant();
					if ((UnityEngine.Object)(object)val != null && (UnityEngine.Object)(object)val != (UnityEngine.Object)(object)__instance && val.thePlantHealth > 0)
					{
						val.thePlantHealth -= 1;
						val.UpdateText();
						if (val.thePlantHealth <= 0)
						{
							val.thePlantHealth = 0;
							val.Broken();
						}
						isProcessingDamage = false;
						return false;
					}
				}
				finally
				{
					isProcessingDamage = false;
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("MultiplyObsidianNut PlantPatch: 错误 - " + ex.Message + "\n" + ex.StackTrace);
			isProcessingDamage = false;
		}
		return true;
	}

	private static Plant GetCachedNutPlant()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Invalid comparison between Unknown and I4
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Invalid comparison between Unknown and I4
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Invalid comparison between Unknown and I4
		cacheInvalidationTimer += Time.deltaTime;
		if (cacheInvalidationTimer >= 0.2f)
		{
			cacheInvalidationTimer = 0f;
			if ((UnityEngine.Object)(object)cachedNutPlant == null || cachedNutPlant.thePlantHealth <= 0 || (int)cachedNutPlant.thePlantType != MultiplyObsidianNut.PlantID)
			{
				cachedNutPlant = null;
				if ((UnityEngine.Object)(object)Board.Instance != null && Lawnf.GetAllPlants() != null)
				{
					List<Plant> allPlants = Lawnf.GetAllPlants();
					int count = allPlants.Count;
					for (int i = 0; i < count; i++)
					{
						Plant val = allPlants[i];
						if ((UnityEngine.Object)(object)val != null && (int)val.thePlantType == MultiplyObsidianNut.PlantID && val.thePlantHealth > 0)
						{
							cachedNutPlant = val;
							break;
						}
					}
				}
			}
		}
		if ((UnityEngine.Object)(object)cachedNutPlant == null && (UnityEngine.Object)(object)Board.Instance != null && Lawnf.GetAllPlants() != null)
		{
			List<Plant> allPlants2 = Lawnf.GetAllPlants();
			int count2 = allPlants2.Count;
			for (int j = 0; j < count2; j++)
			{
				Plant val2 = allPlants2[j];
				if ((UnityEngine.Object)(object)val2 != null && (int)val2.thePlantType == MultiplyObsidianNut.PlantID && val2.thePlantHealth > 0)
				{
					cachedNutPlant = val2;
					break;
				}
			}
		}
		return cachedNutPlant;
	}
}
