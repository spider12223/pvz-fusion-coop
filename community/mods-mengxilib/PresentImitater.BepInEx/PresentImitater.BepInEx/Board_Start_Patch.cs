using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace PresentImitater.BepInEx;

[HarmonyPatch(typeof(Board), "Start")]
public static class Board_Start_Patch
{
	[HarmonyPostfix]
	public static void Postfix()
	{
		CardUI_Start_Patch.loopCount = 0;
	}
}
