using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace WaterDrop.BepInEx;

[HarmonyPatch(typeof(Plant), "Start")]
public static class WaterDrop_PlantStartGuard
{
	[HarmonyPrefix]
	public static bool Prefix(Plant __instance)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		if ((Object)(object)__instance == null)
		{
			return true;
		}
		try
		{
			if ((int)__instance.thePlantType != 1743)
			{
				return true;
			}
		}
		catch
		{
			return true;
		}
		return false;
	}
}
