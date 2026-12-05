using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace HolographicCard.BepInEx;

internal static class HolographicCardPatches
{
	[HarmonyPatch(typeof(Producer), "ProduceSun")]
	internal static class Producer_ProduceSun_Block
	{
		[HarmonyPrefix]
		private static bool Prefix(Producer __instance)
		{
			return !IsOurProducer(__instance);
		}
	}

	[HarmonyPatch(typeof(Producer), "ProduceSunWithNoSound")]
	internal static class Producer_ProduceSunWithNoSound_Block
	{
		[HarmonyPrefix]
		private static bool Prefix(Producer __instance)
		{
			return !IsOurProducer(__instance);
		}
	}

	[HarmonyPatch(typeof(Lawnf), "CreateCard")]
	internal static class Lawnf_CreateCard_Patch
	{
		[HarmonyPostfix]
		public static void Postfix(PlantType theSeedType, Vector2 position, CardUI __result)
		{
			if (!((Object)(object)__result == null))
			{
				HolographicCardCardCostSync.ApplyAuraToCard(__result, HolographicCardField.CountOnField());
			}
		}
	}

	[HarmonyPatch(typeof(CardUI), "MushroomExtraCost")]
	internal static class CardUI_MushroomExtraCost_Patch
	{
		[HarmonyPostfix]
		public static void Postfix(CardUI __instance)
		{
			if (!((Object)(object)__instance == null))
			{
				HolographicCardCardCostSync.ApplyAuraToCard(__instance, HolographicCardField.CountOnField());
			}
		}
	}

	[HarmonyPatch(typeof(CreatePlant), "SetPlant")]
	internal static class CreatePlant_SetPlant_Patch
	{
		[HarmonyPostfix]
		public static void Postfix()
		{
			HolographicCardCardCostSync.RefreshAllCards();
		}
	}

	[HarmonyPatch(typeof(Plant), "Die")]
	internal static class Plant_Die_Patch
	{
		[HarmonyPostfix]
		public static void Postfix(Plant __instance, Plant.DieReason reason)
		{
			if (HolographicCardField.IsOurPlant(__instance))
			{
				HolographicCardCardCostSync.RefreshAllCards();
			}
		}
	}

	[HarmonyPatch(typeof(Plant), "Start")]
	internal static class Plant_Start_Patch
	{
		[HarmonyPostfix]
		public static void Postfix(Plant __instance)
		{
			if (HolographicCardField.IsOurPlant(__instance))
			{
				HolographicCardUntargetable.ApplyToPlant(__instance);
				HolographicCardBehaviour component = ((Component)(object)__instance).GetComponent<HolographicCardBehaviour>();
				if (component != null)
				{
					component.InitPlantState();
				}
				HolographicCardCardCostSync.RefreshAllCards();
			}
		}
	}

	private static bool IsOurProducer(Producer p)
	{
		if ((Object)(object)p != null)
		{
			return HolographicCardField.IsOurPlant((Plant)(object)p);
		}
		return false;
	}
}
