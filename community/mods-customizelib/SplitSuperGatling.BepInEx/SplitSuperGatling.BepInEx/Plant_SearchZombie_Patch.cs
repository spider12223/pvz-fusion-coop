using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace SplitSuperGatling.BepInEx;

[HarmonyPatch(typeof(Plant), "SearchZombie")]
public static class Plant_SearchZombie_Patch
{
	[HarmonyPrefix]
	public static bool PreSearchZombie(Plant __instance, ref GameObject __result)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if ((int)__instance.thePlantType == SplitSuperGatling.PlantID)
		{
			if ((Object)(object)((Entity)__instance).board == (Object)null || ((Entity)__instance).board.zombieArray == null)
			{
				return false;
			}
			var enumerator = ((Entity)__instance).board.zombieArray.GetEnumerator();
			while (enumerator.MoveNext())
			{
				Zombie current = enumerator.Current;
				if ((Object)(object)current != (Object)null && current.theZombieRow == __instance.thePlantRow && __instance.SearchUniqueZombie(current))
				{
					__result = ((Component)current).gameObject;
					return false;
				}
			}
			return false;
		}
		return true;
	}
}
