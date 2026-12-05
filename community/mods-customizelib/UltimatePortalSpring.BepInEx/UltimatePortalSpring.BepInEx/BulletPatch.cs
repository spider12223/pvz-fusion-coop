using Il2Cpp;
using MelonLoader;
using CustomizeLib.MelonLoader;
using CustomizeLib.MelonLoader.ExtensionData.Basic;
using HarmonyLib;
using UnityEngine;

namespace UltimatePortalSpring.BepInEx;

[HarmonyPatch(typeof(Bullet))]
public static class BulletPatch
{
	[HarmonyPatch("Die")]
	[HarmonyPostfix]
	public static void PostDie(Bullet __instance)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		if (__instance.theBulletType != ((ID)(UltimatePortalSpring.BulletID)))
		{
			return;
		}
		foreach (BoxCollider2D component in ((Component)__instance).GetComponents<BoxCollider2D>())
		{
			((Behaviour)component).enabled = true;
		}
		ExtensionData.SetData((Component)(object)__instance, "UltimatePortalSpring_BulletDieByHole", (object)false);
	}
}
