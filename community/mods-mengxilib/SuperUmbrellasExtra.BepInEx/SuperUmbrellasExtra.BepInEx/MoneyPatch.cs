using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using MengxiLib.MelonLoader;

namespace SuperUmbrellasExtra.BepInEx;

[HarmonyPatch(typeof(Money), "UsedEvent")]
public static class MoneyPatch
{
	public static void Prefix(ref int cost)
	{
		if (Lawnf.TravelAdvanced((AdvBuff)Core.Buff1) && Board.Instance.ObjectExist<SuperChomperUmbrella>() && Board.Instance.ObjectExist<SuperHypnoUmbrella>() && Board.Instance.ObjectExist<SuperCornUmbrella>() && Board.Instance.ObjectExist<SuperDoomUmbrella>() && Board.Instance.ObjectExist<SuperGarlicUmbrella>() && Board.Instance.ObjectExist<SuperIceUmbrella>() && Board.Instance.ObjectExist<SuperJalapenoUmbrella>() && Board.Instance.ObjectExist<EmeraldUmbrella>() && Board.Instance.ObjectExist<RedEmeraldUmbrella>())
		{
			cost = 500;
		}
	}
}
