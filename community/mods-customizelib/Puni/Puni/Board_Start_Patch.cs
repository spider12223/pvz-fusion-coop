using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace Puni;

[HarmonyPatch(typeof(Board), "Start")]
public class Board_Start_Patch
{
	[HarmonyPostfix]
	public static void Postfix()
	{
		Puni.a = 0;
		Sls.a = 0;
	}
}
