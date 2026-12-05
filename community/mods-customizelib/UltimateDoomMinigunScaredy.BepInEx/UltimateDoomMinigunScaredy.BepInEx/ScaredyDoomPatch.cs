using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace UltimateDoomMinigunScaredy.BepInEx;

[HarmonyPatch(typeof(ScaredyDoom))]
public static class ScaredyDoomPatch
{
	[HarmonyPatch("ScaredEvent")]
	[HarmonyPrefix]
	public static void PreScaredEvent(ScaredyDoom __instance)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		if (((Plant)__instance).thePlantType == UltimateDoomMinigunScaredy.PlantID && ((Plant)__instance).thePlantAttackInterval == 0.1f)
		{
			((Plant)__instance).thePlantAttackInterval = 0.2f;
		}
	}
}
