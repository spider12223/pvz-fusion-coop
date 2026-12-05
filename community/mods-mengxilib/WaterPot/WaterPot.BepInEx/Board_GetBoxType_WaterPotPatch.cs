using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace WaterPot.BepInEx;

[HarmonyPatch(typeof(Board), "GetBoxType")]
internal static class Board_GetBoxType_WaterPotPatch
{
	private const int WaterBoxValue = 2;

	[HarmonyPostfix]
	public static void Postfix(int theColumn, int theRow, ref BoxType __result)
	{
		if ((int)__result != 2 && WaterPotGridUtility.ContainsWaterPotAt(theColumn, theRow))
		{
			__result = (BoxType)2;
		}
	}
}
