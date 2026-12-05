using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace UltimateCherrySpruce;

[HarmonyPatch(typeof(BombCherry), "Explode", new Type[] { typeof(IDamageMaker) })]
public static class BombCherry_Explode_Patch
{
	public static void Postfix(BombCherry __instance, IDamageMaker damageMaker)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)__instance == null || (UnityEngine.Object)(object)Board.Instance == null)
		{
			return;
		}
		Vector2 a = new Vector2(((Component)(object)__instance).transform.position.x, ((Component)(object)__instance).transform.position.y);
		if (Lawnf.GetAllPlants() == null)
		{
			return;
		}
		float range = __instance.range;
		foreach (Plant allPlant in Lawnf.GetAllPlants())
		{
			if (!((UnityEngine.Object)(object)allPlant == null) && !allPlant.isCrashed && (int)allPlant.thePlantType == UltimateCherrySpruceComponent.PlantID && Vector2.Distance(a, new Vector2(((Component)(object)allPlant).transform.position.x, ((Component)(object)allPlant).transform.position.y)) <= range + 1f)
			{
				UltimateCherrySpruceComponent component = ((Component)(object)allPlant).gameObject.GetComponent<UltimateCherrySpruceComponent>();
				if (component != null)
				{
					component.AddEnergy(30);
				}
			}
		}
	}
}
