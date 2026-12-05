using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace UltimateCherrySpruce;

[HarmonyPatch(typeof(BombCherry), "PlantTakeDamage")]
public static class UltimateCherrySpruce_CherryImmunePatch
{
	[HarmonyPrefix]
	public static bool Prefix(ref Plant plant)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)plant == null || (int)plant.thePlantType != UltimateCherrySpruceComponent.PlantID)
			{
				return true;
			}
			int thePlantMaxHealth = plant.thePlantMaxHealth;
			int num = Mathf.Max(1, thePlantMaxHealth / 10);
			plant.thePlantHealth = Mathf.Min(thePlantMaxHealth, plant.thePlantHealth + num);
			UltimateCherrySpruceComponent component = ((Component)(object)plant).gameObject.GetComponent<UltimateCherrySpruceComponent>();
			if (component != null)
			{
				component.AddEnergy(20);
			}
			return false;
		}
		catch (Exception)
		{
			return true;
		}
	}
}
