using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace BigFireGatling;

[HarmonyPatch(typeof(BigGatling), "Shoot1")]
public class BigGatling_Shoot1_Patch
{
	private static bool Prefix(BigGatling __instance)
	{
		bool flag = (Object)(object)((Component)__instance).GetComponent<BigFireGatling>() != (Object)null;
		return !flag;
	}
}
