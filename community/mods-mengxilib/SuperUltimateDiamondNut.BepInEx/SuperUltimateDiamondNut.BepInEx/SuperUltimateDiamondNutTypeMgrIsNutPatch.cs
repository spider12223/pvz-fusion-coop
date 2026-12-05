using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace SuperUltimateDiamondNut.BepInEx;

[HarmonyPatch(typeof(TypeMgr), "IsNut")]
internal static class SuperUltimateDiamondNutTypeMgrIsNutPatch
{
	[HarmonyPostfix]
	private static void Postfix(PlantType theSeedType, ref bool __result)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		if (!__result && ((int)theSeedType == 5126 || (int)theSeedType == 5128 || (int)theSeedType == 5127 || (int)theSeedType == 5129))
		{
			__result = true;
		}
	}
}
