using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace CoffeeBeanSale.BepInEx;

[HarmonyPatch(typeof(CardUI), "MushroomExtraCost")]
internal static class CoffeeBeanSaleCardUiMushroomExtraCostPatch
{
	[HarmonyPostfix]
	public static void Postfix(CardUI __instance, int value)
	{
		if (!((Object)(object)__instance == null))
		{
			CoffeeBeanSaleCardCostSync.ReapplyDiscountToCard(__instance);
		}
	}
}
