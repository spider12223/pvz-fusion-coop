using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace UltimateBambooSpruce;

[HarmonyPatch(typeof(BoardAction), "CreateFreeze", new Type[]
{
	typeof(Vector2),
	typeof(float),
	typeof(bool)
})]
public static class Board_CreateFreeze_Patch
{
	[HarmonyPostfix]
	public static void Postfix()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)Board.Instance == null || Lawnf.GetAllPlants() == null)
		{
			return;
		}
		foreach (Plant allPlant in Lawnf.GetAllPlants())
		{
			if (!((UnityEngine.Object)(object)allPlant == null) && !allPlant.isCrashed && (int)allPlant.thePlantType == UltimateBambooSpruceComponent.PlantID)
			{
				UltimateBambooSpruceComponent component = ((Component)(object)allPlant).gameObject.GetComponent<UltimateBambooSpruceComponent>();
				if (component != null)
				{
					component.AddEnergy(15);
				}
			}
		}
	}
}
