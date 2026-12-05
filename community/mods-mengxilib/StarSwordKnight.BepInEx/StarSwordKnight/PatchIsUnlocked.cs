using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace StarSwordKnight;

[HarmonyPatch(typeof(PlantDataManager), "IsUnlocked")]
public static class PatchIsUnlocked
{
	private static bool Prefix(PlantType plantType, ref bool __result)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		try
		{
			if ((int)plantType == 2100)
			{
				__result = true;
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
