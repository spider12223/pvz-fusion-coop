using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace SuperIceDoomMachineNut.BepInEx;

[HarmonyPatch(typeof(Plant), "TakeDamage")]
public static class PlantTakeDamagePatch
{
	private static bool isProcessingDamage = false;

	public static System.Collections.Generic.HashSet<IntPtr> processingPlants = new System.Collections.Generic.HashSet<IntPtr>();

	[HarmonyPrefix]
	public static bool Prefix(Plant __instance, ref int damage, DamageType damageType)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Invalid comparison between Unknown and I4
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
			IntPtr pointer = ((Il2CppObjectBase)(object)__instance).Pointer;
			if (processingPlants.Contains(pointer))
			{
				return true;
			}
			if ((int)__instance.thePlantType == 1719)
			{
				SuperIceDoomMachineNutComponent component = ((Component)(object)__instance).GetComponent<SuperIceDoomMachineNutComponent>();
				if (component != null)
				{
					if (damage > 8000)
					{
						damage = 8000;
					}
					component.ApplyFreezeToZombies();
				}
				return true;
			}
			Plant val = FindSuperIceDoomMachineNutIn3x3Range(__instance);
			if ((UnityEngine.Object)(object)val != null && (UnityEngine.Object)(object)val != (UnityEngine.Object)(object)__instance && val.thePlantHealth > 0 && !val.isCrashed)
			{
				IntPtr pointer2 = ((Il2CppObjectBase)(object)val).Pointer;
				if (processingPlants.Contains(pointer2))
				{
					return true;
				}
				int num = damage;
				if (num > 8000)
				{
					num = 8000;
				}
				if (num > 0)
				{
					isProcessingDamage = true;
					processingPlants.Add(pointer2);
					try
					{
						val.thePlantHealth -= num;
						val.UpdateText();
						if (val.thePlantHealth <= 0)
						{
							val.thePlantHealth = 0;
							val.Broken();
						}
					}
					finally
					{
						isProcessingDamage = false;
						processingPlants.Remove(pointer2);
					}
					try
					{
						val.UpdateText();
						SuperIceDoomMachineNutComponent component2 = ((Component)(object)val).GetComponent<SuperIceDoomMachineNutComponent>();
						if (component2 != null)
						{
							component2.UpdateSpriteBasedOnHealth(val.thePlantHealth);
						}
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
			Debug.LogError("[SuperIceDoomMachineNut] PlantTakeDamagePatch错误: " + ex.Message + "\n" + ex.StackTrace);
			isProcessingDamage = false;
			processingPlants.Clear();
		}
		return true;
	}

	private static Plant FindSuperIceDoomMachineNutIn3x3Range(Plant plant)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)plant == null || (UnityEngine.Object)(object)Board.Instance == null)
		{
			return null;
		}
		try
		{
			Il2CppSystem.Collections.Generic.List<Plant> allPlants = Lawnf.GetAllPlants();
			if (allPlants == null)
			{
				return null;
			}
			int thePlantColumn = plant.thePlantColumn;
			int thePlantRow = plant.thePlantRow;
			foreach (Plant item in allPlants)
			{
				if (!((UnityEngine.Object)(object)item == null) && !((UnityEngine.Object)(object)item == (UnityEngine.Object)(object)plant) && !item.isCrashed && item.thePlantHealth > 0 && (int)item.thePlantType == 1719)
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

	[HarmonyPostfix]
	public static void Postfix(Plant __instance, int damage, DamageType damageType)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)__instance != null && (int)__instance.thePlantType == 1719 && !__instance.isCrashed)
			{
				SuperIceDoomMachineNutComponent component = ((Component)(object)__instance).GetComponent<SuperIceDoomMachineNutComponent>();
				if (component != null)
				{
					component.UpdateSpriteBasedOnHealth(__instance.thePlantHealth);
				}
			}
		}
		catch
		{
		}
	}
}
