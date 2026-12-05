using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace CatPot.BepInEx;

[HarmonyPatch(typeof(Pot), "FixedUpdate")]
internal static class CatPotPotFixedUpdateAnimSpeedPatch
{
	[HarmonyPostfix]
	[HarmonyPriority(0)]
	public static void Postfix(Pot __instance)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)__instance == null || ((Plant)__instance).isCrashed || (int)((Plant)__instance).thePlantType != 5145)
			{
				return;
			}
			CatPotComponent component = ((Component)(object)__instance).GetComponent<CatPotComponent>();
			if (component == null)
			{
				return;
			}
			if (!__instance.carry)
			{
				if (((Plant)__instance).thePlantSpeed > 0.001f)
				{
					component.CachedPlantAnimSpeed = ((Plant)__instance).thePlantSpeed;
				}
			}
			else
			{
				float cachedPlantAnimSpeed = component.CachedPlantAnimSpeed;
				((Plant)__instance).thePlantSpeed = ((cachedPlantAnimSpeed > 0.001f) ? cachedPlantAnimSpeed : 1f);
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[CatPot] Pot.FixedUpdate anim speed: " + ex.Message);
		}
	}
}
