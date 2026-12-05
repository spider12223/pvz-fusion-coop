using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace StarSwordKnight;

[HarmonyPatch(typeof(PlantDataManager), "CheckIfPlantUnlock")]
public static class PatchPlantUnlock
{
	private static bool Prefix(PlantType thePlantType, ref bool __result)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		try
		{
			if ((int)thePlantType == 2100)
			{
				__result = PlantDataManager.IsUnlocked((PlantType)0);
				return false;
			}
			return true;
		}
		catch
		{
			return true;
		}
	}
}
