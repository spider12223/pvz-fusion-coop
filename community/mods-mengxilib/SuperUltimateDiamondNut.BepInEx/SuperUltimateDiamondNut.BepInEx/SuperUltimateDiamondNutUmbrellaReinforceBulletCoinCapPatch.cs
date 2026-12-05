using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace SuperUltimateDiamondNut.BepInEx;

[HarmonyPatch(typeof(EmeraldUmbrella), "ReinforceBullet")]
internal static class SuperUltimateDiamondNutUmbrellaReinforceBulletCoinCapPatch
{
	private static int s_savedMoney;

	private static bool s_saved;

	[HarmonyPrefix]
	private static void Prefix(EmeraldUmbrella __instance, Bullet bullet, int theRow)
	{
		try
		{
			Board instance = Board.Instance;
			if (!((Object)(object)instance == null) && instance.theMoney >= 100000)
			{
				s_savedMoney = instance.theMoney;
				s_saved = true;
				instance.theMoney = 99999;
			}
		}
		catch
		{
		}
	}

	[HarmonyPostfix]
	private static void Postfix(EmeraldUmbrella __instance, Bullet bullet, int theRow)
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
