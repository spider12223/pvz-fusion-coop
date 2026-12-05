using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace SuperMachineObsidianJalapeno.BepInEx;

[HarmonyPatch(typeof(Plant), "Crashed")]
public static class PlantCrashedPatch
{
	[HarmonyPrefix]
	public static bool Prefix(Plant __instance, Zombie zombie)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((Object)(object)__instance == null || (int)__instance.thePlantType != 5120)
		{
			return true;
		}
		try
		{
			if ((Object)(object)zombie != null)
			{
				zombie.KnockBack(2f, (Zombie.KnockBackReason)2);
			}
		}
		catch
		{
		}
		return false;
	}
}
