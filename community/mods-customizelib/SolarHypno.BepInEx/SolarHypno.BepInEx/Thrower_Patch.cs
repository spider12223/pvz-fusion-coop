using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace SolarHypno.BepInEx;

[HarmonyPatch(typeof(Thrower), "Shoot1")]
public static class Thrower_Patch
{
	[HarmonyPostfix]
	public static void Postfix(Thrower __instance, ref Bullet __result)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)__instance != (Object)null && ((Plant)__instance).thePlantType == SolarHypno.PlantID && (Object)(object)__result != (Object)null)
		{
			__result.from = (Plant)(object)__instance;
		}
	}
}
