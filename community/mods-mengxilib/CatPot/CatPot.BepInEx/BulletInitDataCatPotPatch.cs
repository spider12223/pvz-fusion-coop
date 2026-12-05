using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace CatPot.BepInEx;

[HarmonyPatch(typeof(Bullet), "InitData")]
[HarmonyPriority(0)]
internal static class BulletInitDataCatPotPatch
{
	[HarmonyPostfix]
	public static void Postfix(Bullet __instance)
	{
		CatPotBulletHoming.TryApplyHoming(__instance);
	}
}
