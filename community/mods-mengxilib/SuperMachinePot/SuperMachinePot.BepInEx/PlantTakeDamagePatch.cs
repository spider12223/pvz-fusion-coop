using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace SuperMachinePot.BepInEx;

[HarmonyPatch(typeof(Plant), "TakeDamage")]
public static class PlantTakeDamagePatch
{
	private static bool isProcessingDamage = false;

	public static HashSet<IntPtr> processingPlants = new HashSet<IntPtr>();

	private static bool Prefix(Plant __instance, ref int damage, DamageType damageType)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Invalid comparison between Unknown and I4
		try
		{
			if (isProcessingDamage)
			{
				return true;
			}
			IntPtr pointer = ((Il2CppObjectBase)(object)__instance).Pointer;
			if (processingPlants.Contains(pointer))
			{
				return true;
			}
			if ((int)__instance.thePlantType == 1669)
			{
				SuperMachinePotComponent component = ((Component)(object)__instance).GetComponent<SuperMachinePotComponent>();
				if (component != null && !component.CanTakeDamage())
				{
					return false;
				}
				if (damage > 8000)
				{
					damage = 8000;
				}
				return true;
			}
			Plant val = PlantHelper.FindPlantIn3x3Range(__instance, 1669);
			if ((UnityEngine.Object)(object)val != null && (UnityEngine.Object)(object)val != (UnityEngine.Object)(object)__instance && val.thePlantHealth > 0 && !val.isCrashed)
			{
				IntPtr pointer2 = ((Il2CppObjectBase)(object)val).Pointer;
				if (processingPlants.Contains(pointer2))
				{
					return true;
				}
				SuperMachinePotComponent component2 = ((Component)(object)val).GetComponent<SuperMachinePotComponent>();
				if (component2 != null && !component2.CanTakeDamage())
				{
					return false;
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
						PlantHelper.ApplyDamage(val, num);
					}
					finally
					{
						isProcessingDamage = false;
						processingPlants.Remove(pointer2);
					}
					try
					{
						val.UpdateText();
						if (component2 != null)
						{
							component2.UpdateHealthText();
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
			Debug.LogError("SuperMachinePot PlantTakeDamagePatch: 错误 - " + ex.Message);
			isProcessingDamage = false;
			processingPlants.Clear();
		}
		return true;
	}

	[HarmonyPostfix]
	public static void Postfix(Plant __instance, int damage, DamageType damageType)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)__instance != null && (int)__instance.thePlantType == 1669 && !__instance.isCrashed)
			{
				__instance.UpdateText();
			}
		}
		catch
		{
		}
	}
}
