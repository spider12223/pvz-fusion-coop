using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace StarSwordKnight;

[HarmonyPatch(typeof(Plant), "AttackLandZombie")]
public static class BlockAttackLandZombie
{
	private static bool Prefix(Plant __instance)
	{
		if ((Object)(object)__instance != null && ((Component)(object)__instance).GetComponent<StarSwordKnightBehaviour>() != null)
		{
			return false;
		}
		return true;
	}
}
