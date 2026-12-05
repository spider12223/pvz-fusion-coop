using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace NahidaBepInEx;

[HarmonyPatch(typeof(SniperPea), "Shoot1")]
internal static class NahidaSniper_Shoot1Patch
{
	public static bool Prefix(SniperPea __instance, ref Bullet __result)
	{
		try
		{
			NahidaSniper component = ((Component)(object)__instance).GetComponent<NahidaSniper>();
			if (component == null)
			{
				return true;
			}
			component.AnimShoot_Nahida();
			__result = null;
			return false;
		}
		catch (Exception)
		{
			return true;
		}
	}
}
