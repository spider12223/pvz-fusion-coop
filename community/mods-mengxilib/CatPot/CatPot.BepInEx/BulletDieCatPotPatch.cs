using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace CatPot.BepInEx;

[HarmonyPatch(typeof(Bullet), "Die")]
internal static class BulletDieCatPotPatch
{
	[HarmonyPrefix]
	public static void Prefix(Bullet __instance)
	{
		try
		{
			if ((UnityEngine.Object)(object)__instance != null && ((Il2CppObjectBase)(object)__instance).Pointer != IntPtr.Zero)
			{
				CatPotBulletHoming.ForgetBullet(((Il2CppObjectBase)(object)__instance).Pointer);
			}
		}
		catch
		{
		}
	}
}
