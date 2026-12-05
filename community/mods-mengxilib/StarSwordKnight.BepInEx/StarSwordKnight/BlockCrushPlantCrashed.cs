using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace StarSwordKnight;

[HarmonyPatch(typeof(Plant), "Crashed")]
public static class BlockCrushPlantCrashed
{
	private static bool Prefix(Plant __instance, int level, int soundID, Zombie zombie)
	{
		try
		{
			if ((UnityEngine.Object)(object)__instance == null)
			{
				return true;
			}
			StarSwordKnightBehaviour component = ((Component)(object)__instance).GetComponent<StarSwordKnightBehaviour>();
			if (component == null)
			{
				return true;
			}
			if ((UnityEngine.Object)(object)zombie == null)
			{
				return true;
			}
			component.TriggerCrushCounter(zombie);
			return false;
		}
		catch (Exception ex)
		{
			Core.Err("[邪剑仙] Crashed拦截异常: " + ex.ToString());
			return true;
		}
	}
}
