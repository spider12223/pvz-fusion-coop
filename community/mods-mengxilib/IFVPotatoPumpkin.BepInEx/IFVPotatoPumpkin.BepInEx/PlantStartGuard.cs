using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace IFVPotatoPumpkin.BepInEx;

[HarmonyPatch(typeof(Plant), "Start")]
internal static class PlantStartGuard
{
	[HarmonyPrefix]
	public static bool Prefix(Plant __instance)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		if ((Object)(object)__instance == null)
		{
			return true;
		}
		try
		{
			PlantType thePlantType;
			try
			{
				thePlantType = __instance.thePlantType;
			}
			catch
			{
				return true;
			}
			if ((int)thePlantType != 1791)
			{
				return true;
			}
		}
		catch
		{
			return true;
		}
		try
		{
			if (((Component)(object)__instance).transform == null)
			{
				return false;
			}
			try
			{
				if (((Entity)__instance).axis == null)
				{
					((Entity)__instance).axis = ((Component)(object)__instance).transform;
				}
			}
			catch
			{
			}
			try
			{
				if ((Object)(object)((Entity)__instance).board == null)
				{
					return false;
				}
			}
			catch
			{
			}
			if (((Component)(object)__instance).gameObject == null)
			{
				return false;
			}
		}
		catch
		{
			return false;
		}
		return true;
	}
}
