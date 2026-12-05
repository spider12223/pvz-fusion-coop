using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace UltimatePortalTallNut.BepInEx;

[HarmonyPatch(typeof(Plant), "Crashed")]
internal static class PlantCrashedPatch
{
	[HarmonyPrefix]
	private static bool Prefix(Plant __instance, Zombie zombie)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		try
		{
			if ((Object)(object)__instance != null && (int)__instance.thePlantType == 5125)
			{
				if ((Object)(object)zombie != null)
				{
					try
					{
						zombie.KnockBack(2f, (Zombie.KnockBackReason)2);
					}
					catch
					{
					}
				}
				return false;
			}
		}
		catch
		{
		}
		return true;
	}
}
