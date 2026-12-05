using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace FireflyLaserUmbrella.BepInEx;

[HarmonyPatch(typeof(Plant), "Die")]
public static class FireflyUmbrellaDiePatch
{
	public static bool Prefix(Plant __instance, Plant.DieReason reason)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)__instance.thePlantType != 573)
		{
			return true;
		}
		try
		{
			if (((Component)(object)__instance).gameObject == null)
			{
				return true;
			}
			if (((Entity)__instance).axis == null && ((Component)(object)__instance).transform != null)
			{
				try
				{
					Transform transform = ((Component)(object)__instance).transform.Find("axis");
					if (transform == null)
					{
						((Entity)__instance).axis = ((Component)(object)__instance).transform;
					}
					else
					{
						((Entity)__instance).axis = transform;
					}
				}
				catch
				{
					if (((Component)(object)__instance).transform != null)
					{
						((Entity)__instance).axis = ((Component)(object)__instance).transform;
					}
				}
			}
			if (__instance.thePlantHealth > 0)
			{
				__instance.thePlantHealth = 0;
			}
			return true;
		}
		catch
		{
			return true;
		}
	}

	public static void Postfix(Plant __instance, Plant.DieReason reason)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		try
		{
			if ((Object)(object)__instance != null && (int)__instance.thePlantType == 573)
			{
				Core.ClearTrackedRedLines(__instance);
			}
		}
		catch
		{
		}
	}
}
