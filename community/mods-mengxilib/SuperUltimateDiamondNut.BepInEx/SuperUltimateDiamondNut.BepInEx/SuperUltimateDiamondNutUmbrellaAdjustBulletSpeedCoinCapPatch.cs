using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace SuperUltimateDiamondNut.BepInEx;

[HarmonyPatch(typeof(EmeraldUmbrella), "AdjustBulletSpeed")]
internal static class SuperUltimateDiamondNutUmbrellaAdjustBulletSpeedCoinCapPatch
{
	private static int s_savedMoney;

	private static bool s_saved;

	[HarmonyPrefix]
	private static void Prefix(EmeraldUmbrella __instance, Bullet bullet)
	{
		try
		{
			Board instance = Board.Instance;
			if (!((Object)(object)instance == null) && instance.theMoney >= instance.maxMoney)
			{
				s_savedMoney = instance.theMoney;
				s_saved = true;
				instance.theMoney = Mathf.Max(0, instance.maxMoney - 1);
			}
		}
		catch
		{
		}
	}

	[HarmonyPostfix]
	private static void Postfix(EmeraldUmbrella __instance, Bullet bullet)
	{
		try
		{
			if (s_saved)
			{
				Board instance = Board.Instance;
				if (!((Object)(object)instance == null))
				{
					instance.theMoney = s_savedMoney;
				}
			}
		}
		catch
		{
		}
		finally
		{
			s_saved = false;
		}
	}
}
