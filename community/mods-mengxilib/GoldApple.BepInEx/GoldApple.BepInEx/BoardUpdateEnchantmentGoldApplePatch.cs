using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace GoldApple.BepInEx;

[HarmonyPatch(typeof(Board), "Update")]
public static class BoardUpdateEnchantmentGoldApplePatch
{
	[HarmonyPostfix]
	public static void Postfix()
	{
		try
		{
			EnchantmentGoldApplePatches.UpdateAttackDamageBuffs();
		}
		catch
		{
		}
	}
}
