using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace SuperMachinePot.BepInEx;

internal static class PlantCrashedPatchCore
{
	private static bool isProcessingCrash;

	internal static bool Handle(Plant __instance, int level, Zombie zombie)
	{
		try
		{
			if ((UnityEngine.Object)(object)__instance == null || __instance.isCrashed)
			{
				return true;
			}
			if (isProcessingCrash)
			{
				return true;
			}
			IntPtr pointer = ((Il2CppObjectBase)(object)__instance).Pointer;
			if (PlantTakeDamagePatch.processingPlants.Contains(pointer))
			{
				return true;
			}
			Plant val = PlantHelper.FindSuperMachinePotProtector(__instance);
			if ((UnityEngine.Object)(object)val == null || val.thePlantHealth <= 0 || val.isCrashed)
			{
				return true;
			}
			if ((UnityEngine.Object)(object)zombie != null)
			{
				try
				{
					zombie.KnockBack(2f, (Zombie.KnockBackReason)2);
				}
				catch
				{
				}
			}
			int num = Mathf.Max(100, level * 50);
			if (num > 8000)
			{
				num = 8000;
			}
			if (num <= 0)
			{
				return false;
			}
			IntPtr pointer2 = ((Il2CppObjectBase)(object)val).Pointer;
			if (PlantTakeDamagePatch.processingPlants.Contains(pointer2))
			{
				return true;
			}
			isProcessingCrash = true;
			PlantTakeDamagePatch.processingPlants.Add(pointer2);
			try
			{
				PlantHelper.ApplyDamage(val, num);
				try
				{
					val.UpdateText();
					SuperMachinePotComponent component = ((Component)(object)val).GetComponent<SuperMachinePotComponent>();
					if (component != null)
					{
						component.UpdateHealthText();
					}
				}
				catch
				{
				}
			}
			finally
			{
				isProcessingCrash = false;
				PlantTakeDamagePatch.processingPlants.Remove(pointer2);
			}
			return false;
		}
		catch
		{
			isProcessingCrash = false;
		}
		return true;
	}
}
