using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace SuperCherryGatling;

[HarmonyPatch(typeof(SuperSnowGatling), "Shoot1")]
internal static class SuperCherryGatlingShoot1Patch
{
	[HarmonyPostfix]
	private static void Postfix(SuperSnowGatling __instance, Bullet __result)
	{
		if (SuperCherryGatlingExtra.IsOurs((Plant)(object)__instance))
		{
			SuperCherryGatlingExtra.FireExtras(__instance, __result);
		}
	}
}
