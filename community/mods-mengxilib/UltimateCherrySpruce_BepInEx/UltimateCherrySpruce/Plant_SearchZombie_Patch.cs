using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace UltimateCherrySpruce;

[HarmonyPatch(typeof(Plant), "SearchZombie")]
public static class Plant_SearchZombie_Patch
{
	public static bool Prefix(Plant __instance, ref GameObject __result)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((Object)(object)__instance == null || (int)__instance.thePlantType != UltimateCherrySpruceComponent.PlantID)
		{
			return true;
		}
		if ((Object)(object)Board.Instance != null && Lawnf.GetAllZombies(false) != null)
		{
			foreach (Zombie allZombie in Lawnf.GetAllZombies(false))
			{
				if ((Object)(object)allZombie != null && !allZombie.isMindControlled && allZombie.theHealth > 0)
				{
					__result = ((Component)(object)__instance).gameObject;
					return false;
				}
			}
		}
		__result = null;
		return false;
	}
}
