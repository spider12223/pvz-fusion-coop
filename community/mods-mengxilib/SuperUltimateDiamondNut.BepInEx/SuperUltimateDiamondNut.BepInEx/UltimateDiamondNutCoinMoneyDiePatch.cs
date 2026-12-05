using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace SuperUltimateDiamondNut.BepInEx;

[HarmonyPatch(typeof(CoinMoney), "Die")]
internal static class UltimateDiamondNutCoinMoneyDiePatch
{
	[HarmonyPostfix]
	private static void Postfix(CoinMoney __instance)
	{
		try
		{
			if (!((Object)(object)__instance == null))
			{
				UltimateDiamondNutComponent.NotifyMoneyObtained(1L);
			}
		}
		catch
		{
		}
	}
}
