using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace IFVPotatoPumpkin.BepInEx;

internal static class IFVPotatoPumpkinVisualPatches
{
	[HarmonyPatch(typeof(Plant), "Start")]
	internal static class Plant_Start_Patch
	{
		[HarmonyPostfix]
		private static void Postfix(Plant __instance)
		{
			try
			{
				if (IsOurPumpkin(__instance))
				{
					IFVPotatoPumpkinVisualHelper.RefreshPlantVisual(__instance);
				}
			}
			catch
			{
			}
		}
	}

	[HarmonyPatch(typeof(CreatePlant), "SetLayer")]
	internal static class CreatePlant_SetLayer_Patch
	{
		[HarmonyPostfix]
		private static void Postfix(Plant plant)
		{
			try
			{
				if (!((Object)(object)plant == null))
				{
					IFVPotatoPumpkinVisualHelper.RefreshPumpkinsInCell(plant.thePlantColumn, plant.thePlantRow);
				}
			}
			catch
			{
			}
		}
	}

	[HarmonyPatch(typeof(CreatePlant), "SetPlant")]
	internal static class CreatePlant_SetPlant_Patch
	{
		[HarmonyPostfix]
		private static void Postfix(ref Plant __result)
		{
			try
			{
				if (!((Object)(object)__result == null))
				{
					if (IsOurPumpkin(__result))
					{
						IFVPotatoPumpkinVisualHelper.ConfigureShell(((Component)(object)__result).GetComponent<IFVPumpkin>());
					}
					IFVPotatoPumpkinVisualHelper.RefreshPumpkinsInCell(__result.thePlantColumn, __result.thePlantRow);
				}
			}
			catch
			{
			}
		}
	}

	private static bool IsOurPumpkin(Plant plant)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		if ((Object)(object)plant == null)
		{
			return false;
		}
		try
		{
			return (int)plant.thePlantType == 1791;
		}
		catch
		{
			return false;
		}
	}
}
