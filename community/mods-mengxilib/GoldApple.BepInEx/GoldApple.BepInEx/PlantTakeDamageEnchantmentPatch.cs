using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace GoldApple.BepInEx;

public static class PlantTakeDamageEnchantmentPatch
{
	public static class PlantTakeDamageEnchantmentGoldApplePatch
	{
		public static bool Prefix(Plant __instance, ref int damage, int damageType)
		{
			return true;
		}
	}

	[HarmonyPatch(typeof(Plant), "TakeDamage")]
	public static class PlantTakeDamageEnchantmentGoldAppleRangePatch
	{
		[HarmonyPrefix]
		public static bool Prefix(Plant __instance, ref int damage, DamageType damageType)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Invalid comparison between Unknown and I4
			if ((int)__instance.thePlantType == 4035 && StarUpHelper.HasStarUp(__instance))
			{
				return true;
			}
			if (PlantTakeDamagePatch.isProcessingDamage)
			{
				return true;
			}
			try
			{
				Plant val = PlantHelperExtensions.FindStarUpGoldAppleIn3x3Range(__instance);
				if ((UnityEngine.Object)(object)val != null && (UnityEngine.Object)(object)val != (UnityEngine.Object)(object)__instance && val.thePlantHealth > 0 && !val.isCrashed)
				{
					IntPtr pointer = ((Il2CppObjectBase)(object)val).Pointer;
					if (PlantTakeDamagePatch.processingPlants.Contains(pointer))
					{
						return true;
					}
					Apple component = ((Component)(object)val).GetComponent<Apple>();
					if ((UnityEngine.Object)(object)component == null)
					{
						return true;
					}
					int attributeCount = val.attributeCount;
					if (attributeCount > 0)
					{
						int damage2 = damage;
						int num;
						if (!PlantTakeDamagePatch.ApplyDamageCapPerSecond(val, ref damage2) || damage2 <= 0)
						{
							damage2 = 0;
							num = 0;
						}
						else
						{
							damage2 = Mathf.Min(damage2, attributeCount);
							num = damage2;
							if (num < damage2)
							{
								IntPtr pointer2 = ((Il2CppObjectBase)(object)val).Pointer;
								if (PlantTakeDamagePatch.plantDamagePerSecond.ContainsKey(pointer2))
								{
									(float, int) tuple = PlantTakeDamagePatch.plantDamagePerSecond[pointer2];
									int item = tuple.Item2 - damage2 + num;
									PlantTakeDamagePatch.plantDamagePerSecond[pointer2] = (tuple.Item1, item);
								}
							}
						}
						val.attributeCount -= num;
						damage = 0;
						val.attributeCountdown = 0f;
						((Plant)component).UpdateText();
						if (val.attributeCount <= 0)
						{
							GoldAppleComponent component2 = ((Component)(object)val).GetComponent<GoldAppleComponent>();
							if (component2 != null)
							{
								component2.PauseEnergyRegen(5f);
							}
						}
						if (Core.EnchantmentShieldPrefab != null)
						{
							PlantTakeDamagePatch.AddEnchantmentShieldEffect(__instance);
							PlantTakeDamagePatch.AddEnchantmentShieldEffect(val);
						}
						PlantTakeDamagePatch.isProcessingDamage = true;
						PlantTakeDamagePatch.processingPlants.Add(pointer);
						try
						{
							if (damage <= 0)
							{
								return false;
							}
							return true;
						}
						finally
						{
							PlantTakeDamagePatch.isProcessingDamage = false;
							PlantTakeDamagePatch.processingPlants.Remove(pointer);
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
}
