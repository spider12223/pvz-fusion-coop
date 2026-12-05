using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace WildUltimateChomper.BepInEx;

[HarmonyPatch(typeof(PickaxeZombie), "ZombieUpdate")]
public static class PickaxeZombieZombieUpdatePatch
{
	[HarmonyPrefix]
	public static bool Prefix(PickaxeZombie __instance)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Invalid comparison between Unknown and I4
		if ((((Object)(object)__instance != null) ? ((Zombie)__instance).theAttackTarget : null) != null)
		{
			Plant val = ((Il2CppObjectBase)(object)((Zombie)__instance).theAttackTarget).TryCast<Plant>();
			if ((Object)(object)val != null && (int)val.thePlantType == 5187)
			{
				return false;
			}
		}
		return true;
	}
}
