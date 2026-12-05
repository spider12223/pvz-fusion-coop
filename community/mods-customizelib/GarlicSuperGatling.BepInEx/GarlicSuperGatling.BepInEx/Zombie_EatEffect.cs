using Il2Cpp;
using MelonLoader;
using CustomizeLib.MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace GarlicSuperGatling.BepInEx;

[HarmonyPatch(typeof(Zombie), "EatEffect")]
public class Zombie_EatEffect
{
	[HarmonyPrefix]
	public static bool Prefix(Zombie __instance, ref Plant plant, ref bool __result)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Invalid comparison between Unknown and I4
		if ((Object)(object)__instance != (Object)null && (Object)(object)plant != (Object)null && !TypeMgr.IsDriverZombie(__instance.theZombieType) && !__instance.isChangingRow && (int)plant.thePlantType == ((ID)(GarlicSuperGatling.PlantID)))
		{
			__instance.EatGarlic(plant, 1f, true);
			__instance.eatGarlic = true;
			__instance.garlicSpeed = 0f;
			__result = true;
			return false;
		}
		return true;
	}
}
