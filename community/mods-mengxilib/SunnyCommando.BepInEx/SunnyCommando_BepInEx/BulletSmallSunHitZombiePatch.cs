using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace SunnyCommando_BepInEx;

[HarmonyPatch(typeof(Bullet_smallSun))]
internal static class BulletSmallSunHitZombiePatch
{
	[HarmonyPostfix]
	[HarmonyPatch("HitZombie")]
	private static void Postfix(Bullet_smallSun __instance, Zombie zombie)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		if (!((Object)(object)__instance == null) && !((Object)(object)zombie == null))
		{
			Plant val = ((Bullet)__instance).from;
			if (!((Object)(object)val == null) && (int)val.thePlantType == 806)
			{
				SunnyCommandoSunStack.Ensure(zombie).AddStacks(1);
			}
		}
	}
}
