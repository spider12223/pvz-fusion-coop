using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPatch(typeof(ConveyManager))]
public static class ConveyManagerPatch
{
	[HarmonyPatch("Awake")]
	[HarmonyPostfix]
	public static void PostAwake(ConveyManager __instance)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (Utils.IsCustomLevel(out var levelData) && levelData.BoardTag.isConvey && levelData.ConveyBeltPlantTypes().Count > 0)
		{
			__instance.plants = levelData.ConveyBeltPlantTypes().ToIl2CppList();
		}
	}

	[HarmonyPatch("GetCardPool")]
	[HarmonyPostfix]
	public static void PostGetCardPool(ref List<PlantType> __result)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (Utils.IsCustomLevel(out var levelData) && levelData.BoardTag.isConvey && levelData.ConveyBeltPlantTypes().Count > 0)
		{
			__result = levelData.ConveyBeltPlantTypes().ToIl2CppList();
		}
	}
}
