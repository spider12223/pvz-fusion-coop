using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace StarSwordKnight;

[HarmonyPatch(typeof(AlmanacCardUI), "set_PlantType")]
public static class SetPlantTypeFix
{
	private static void Postfix(AlmanacCardUI __instance, PlantType value)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if ((int)value != 2100)
			{
				return;
			}
			ResourcesManager resourcesManager = GameAPP.resourcesManager;
			if (resourcesManager == null || resourcesManager.plantPreviews == null || !resourcesManager.plantPreviews.ContainsKey(value))
			{
				return;
			}
			GameObject gameObject = resourcesManager.plantPreviews[value];
			if (gameObject != null && __instance.image != null)
			{
				SpriteRenderer componentInChildren = gameObject.GetComponentInChildren<SpriteRenderer>(includeInactive: true);
				if (componentInChildren != null && componentInChildren.sprite != null)
				{
					__instance.image.sprite = componentInChildren.sprite;
				}
			}
		}
		catch (Exception ex)
		{
			Core.Err("[邪剑仙] SetPlantTypeFix: " + ex.Message);
		}
	}
}
