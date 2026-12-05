using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace CoffeeBeanSale.BepInEx;

[HarmonyPatch(typeof(Lawnf), "CreateCard")]
internal static class CoffeeBeanSaleLawnfCreateCardPatch
{
	[HarmonyPostfix]
	public static void Postfix(PlantType theSeedType, Vector2 position, CardUI __result)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)__result == null) && CoffeeBeanSaleSunDiscount.GetDiscount(theSeedType) > 0)
		{
			CoffeeBeanSaleCardCostSync.ReapplyDiscountToCard(__result);
		}
	}
}
