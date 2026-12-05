using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;

namespace SuperCherryGatling;

[HarmonyPatch(typeof(SuperSnowGatling), "Shoot1")]
internal static class SuperCherryGatlingSuperChancePatch
{
	[HarmonyPrefix]
	private static bool Prefix(SuperSnowGatling __instance)
	{
		if (!SuperCherryGatlingExtra.IsOurs((Plant)(object)__instance))
		{
			return true;
		}
		try
		{
			SuperCherryGatlingExtra.RunShoot1(__instance);
		}
		catch (Exception e)
		{
			SuperCherryGatlingExtra.LogShoot1Failure(e);
		}
		return false;
	}
}
