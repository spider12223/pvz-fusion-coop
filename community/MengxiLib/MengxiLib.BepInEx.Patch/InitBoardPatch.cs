using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPatch(typeof(InitBoard))]
public static class InitBoardPatch
{
	[HarmonyPatch("PreSelectCard")]
	[HarmonyPostfix]
	public static void PostPreSelectCard(InitBoard __instance)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if ((int)GameAPP.theBoardType != 66)
		{
			return;
		}
		foreach (PlantType item in CustomCore.CustomLevels[GameAPP.theBoardLevel].PreSelectCards())
		{
			__instance.PreSelect(item);
		}
	}
}
