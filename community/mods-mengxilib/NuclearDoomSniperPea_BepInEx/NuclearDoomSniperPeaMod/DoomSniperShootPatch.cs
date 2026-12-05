using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace NuclearDoomSniperPeaMod;

[HarmonyPatch(typeof(DoomSniper), "Shoot1")]
internal static class DoomSniperShootPatch
{
	[HarmonyPrefix]
	private static bool Prefix(DoomSniper __instance)
	{
		if ((Object)(object)__instance == null)
		{
			return true;
		}
		try
		{
			NuclearDoomSniperPea component = ((Component)(object)__instance).GetComponent<NuclearDoomSniperPea>();
			if (component != null)
			{
				component.DoMainLaserShot();
				return false;
			}
		}
		catch
		{
		}
		return true;
	}
}
