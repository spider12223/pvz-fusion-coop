using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace WildUltimateChomper.BepInEx;

[HarmonyPatch(typeof(UltimateChomper), "Bite")]
public static class UltimateChomperBitePatch
{
	[HarmonyPostfix]
	public static void Postfix(UltimateChomper __instance)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)((Plant)__instance).thePlantType == 5187)
		{
			((Plant)__instance).theStatus = (PlantStatus)0;
			if (((Plant)__instance).attributeCountdown > 3f)
			{
				((Plant)__instance).attributeCountdown = 3f;
			}
		}
	}
}
