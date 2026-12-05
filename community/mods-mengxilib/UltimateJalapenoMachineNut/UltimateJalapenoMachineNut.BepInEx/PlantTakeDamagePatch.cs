using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace UltimateJalapenoMachineNut.BepInEx;

[HarmonyPatch(typeof(Plant), "TakeDamage")]
public static class PlantTakeDamagePatch
{
	private static bool isProcessingDamage;

	[HarmonyPrefix]
	public static bool Prefix(Plant __instance, ref int damage, DamageType damageType)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Invalid comparison between Unknown and I4
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (isProcessingDamage)
			{
				return true;
			}
			if ((UnityEngine.Object)(object)__instance == null || __instance.isCrashed)
			{
				return true;
			}
			if (HasUltimateJalapenoMachineNutOnField())
			{
				damage = (int)((float)damage * 0.9f);
			}
			if ((int)__instance.thePlantType == 5110)
			{
				if (Core.Trait2ID >= 0 && Lawnf.TravelUltimate((UltiBuff)Core.Trait2ID))
				{
					damage = (int)((float)damage * 0.5f);
				}
				UltimateJalapenoMachineNutComponent component = ((Component)(object)__instance).GetComponent<UltimateJalapenoMachineNutComponent>();
				if (component != null)
				{
					float mutualDamageReduction = component.GetMutualDamageReduction();
					if (mutualDamageReduction > 0f)
					{
						damage = (int)((float)damage * (1f - mutualDamageReduction));
					}
				}
				if (damage > 8000)
				{
					damage = 8000;
				}
				return true;
			}
			if (__instance.thePlantHealth - damage <= 0)
			{
				int thePlantHealth = __instance.thePlantHealth;
				if (TryProtectPlantFromDeath(__instance, thePlantHealth))
				{
					return false;
				}
			}
			Plant val = FindUltimateJalapenoMachineNutIn3x3Range(__instance);
			if ((UnityEngine.Object)(object)val != null && (UnityEngine.Object)(object)val != (UnityEngine.Object)(object)__instance && val.thePlantHealth > 0 && !val.isCrashed)
			{
				if (UltimateJalapenoMachineNutComponent._processingPlants.Contains(((Il2CppObjectBase)(object)val).Pointer))
				{
					return true;
				}
				if (damage > 0)
				{
					isProcessingDamage = true;
					UltimateJalapenoMachineNutComponent._processingPlants.Add(((Il2CppObjectBase)(object)val).Pointer);
					try
					{
						((Entity)val).TakeDamage(damage, (IDamageMaker)null, damageType, (PlantType)(-1), false);
					}
					finally
					{
						isProcessingDamage = false;
						UltimateJalapenoMachineNutComponent._processingPlants.Remove(((Il2CppObjectBase)(object)val).Pointer);
					}
					try
					{
						val.UpdateText();
					}
					catch
					{
					}
				}
				return false;
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[UltimateJalapenoMachineNut] PlantTakeDamagePatch错误: " + ex.Message + "\n" + ex.StackTrace);
			isProcessingDamage = false;
		}
		return true;
	}

	private static bool HasUltimateJalapenoMachineNutOnField()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Invalid comparison between Unknown and I4
		try
		{
			List<Plant> allPlants = Lawnf.GetAllPlants();
			if (allPlants == null)
			{
				return false;
			}
			foreach (Plant item in allPlants)
			{
				if ((UnityEngine.Object)(object)item != null && !item.isCrashed && (int)item.thePlantType == 5110)
				{
					return true;
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private static bool TryProtectPlantFromDeath(Plant targetPlant, int fatalDamage)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)targetPlant == null || (int)targetPlant.thePlantType == 5110)
			{
				return false;
			}
			List<Plant> allPlants = Lawnf.GetAllPlants();
			if (allPlants == null)
			{
				return false;
			}
			foreach (Plant item in allPlants)
			{
				if ((UnityEngine.Object)(object)item == null || item.isCrashed || (int)item.thePlantType != 5110)
				{
					continue;
				}
				UltimateJalapenoMachineNutComponent component = ((Component)(object)item).GetComponent<UltimateJalapenoMachineNutComponent>();
				if (component == null || component.GetEnergyCount() <= 0 || !component.ConsumeEnergy(1))
				{
					continue;
				}
				targetPlant.thePlantHealth = targetPlant.thePlantMaxHealth;
				try
				{
					targetPlant.UpdateText();
				}
				catch
				{
				}
				isProcessingDamage = true;
				try
				{
					((Entity)item).TakeDamage(fatalDamage, (IDamageMaker)null, (DamageType)0, (PlantType)(-1), false);
					try
					{
						item.UpdateText();
					}
					catch
					{
					}
				}
				finally
				{
					isProcessingDamage = false;
				}
				component.TriggerRecoverAllEffect();
				return true;
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[UltimateJalapenoMachineNut] 保护植物失败: " + ex.Message);
		}
		return false;
	}

	private static Plant FindUltimateJalapenoMachineNutIn3x3Range(Plant plant)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)plant == null || (UnityEngine.Object)(object)Board.Instance == null)
		{
			return null;
		}
		try
		{
			List<Plant> allPlants = Lawnf.GetAllPlants();
			if (allPlants == null)
			{
				return null;
			}
			int thePlantColumn = plant.thePlantColumn;
			int thePlantRow = plant.thePlantRow;
			foreach (Plant item in allPlants)
			{
				if (!((UnityEngine.Object)(object)item == null) && !((UnityEngine.Object)(object)item == (UnityEngine.Object)(object)plant) && !item.isCrashed && item.thePlantHealth > 0 && (int)item.thePlantType == 5110)
				{
					int num = Math.Abs(item.thePlantColumn - thePlantColumn);
					int num2 = Math.Abs(item.thePlantRow - thePlantRow);
					if (num <= 1 && num2 <= 1)
					{
						return item;
					}
				}
			}
		}
		catch
		{
		}
		return null;
	}
}
