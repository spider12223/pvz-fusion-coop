using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace SuperMachineTallNut.BepInEx;

[HarmonyPatch(typeof(Plant), "TakeDamage")]
public static class PlantTakeDamagePatch
{
	private static bool isProcessingDamage = false;

	public static HashSet<IntPtr> processingPlants = new HashSet<IntPtr>();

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
			if ((int)__instance.thePlantType == 5191)
			{
				if (damage > 4000)
				{
					damage = 4000;
				}
				return true;
			}
			Plant val = PlantHelper.FindPlantIn3x3Range(__instance, 5191);
			if ((UnityEngine.Object)(object)val != null && (UnityEngine.Object)(object)val != (UnityEngine.Object)(object)__instance && val.thePlantHealth > 0 && !val.isCrashed)
			{
				IntPtr pointer2 = ((Il2CppObjectBase)(object)val).Pointer;
				if (processingPlants.Contains(pointer2))
				{
					return true;
				}
				int num = damage;
				if (num > 4000)
				{
					num = 4000;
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
						SuperMachineTallNutComponent component = ((Component)(object)val).GetComponent<SuperMachineTallNutComponent>();
						if (component != null)
						{
							component.UpdateSpriteBasedOnHealth(val.thePlantHealth);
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
			Debug.LogError("[SuperMachineTallNut] PlantTakeDamagePatch错误: " + ex.Message + "\n" + ex.StackTrace);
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
			if ((UnityEngine.Object)(object)__instance != null && (int)__instance.thePlantType == 5191 && !__instance.isCrashed)
			{
				SuperMachineTallNutComponent component = ((Component)(object)__instance).GetComponent<SuperMachineTallNutComponent>();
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
