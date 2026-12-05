using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace WildWater;

[HarmonyPatch(typeof(Board), "Start")]
public class Board_Start_Patch
{
	[HarmonyPostfix]
	public static void Postfix()
	{
		WildWater.aaa = 0;
	}
}
