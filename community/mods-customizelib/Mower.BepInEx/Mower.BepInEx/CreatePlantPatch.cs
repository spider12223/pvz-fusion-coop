using Il2Cpp;
using MelonLoader;
using CustomizeLib.MelonLoader;
using HarmonyLib;

namespace Mower.BepInEx;

[HarmonyPatch(typeof(CreatePlant))]
public static class CreatePlantPatch
{
	[HarmonyPatch("CheckBox")]
	[HarmonyPrefix]
	public static void PreCheckBox(PlantType theSeedType, ref bool __result)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		if (theSeedType == ((ID)(Mower.PlantID)))
		{
			__result = true;
		}
	}

	[HarmonyPatch("SetPlant")]
	[HarmonyPrefix]
	public static void PreSetPlant(PlantType theSeedType, ref bool isFreeSet)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		if (theSeedType == ((ID)(Mower.PlantID)))
		{
			isFreeSet = true;
		}
	}
}
