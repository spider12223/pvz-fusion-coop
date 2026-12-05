using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace BigHelmetGatlingPea.BepInEx;

[HarmonyPatch(typeof(BigGatling), "Shoot1")]
internal class BigGatling_Shoot1_Patch
{
	private static bool Prefix(BigGatling __instance)
	{
		return ((Component)(object)__instance).GetComponent<BigHelmetGatlingPeaComponent>() == null;
	}
}
