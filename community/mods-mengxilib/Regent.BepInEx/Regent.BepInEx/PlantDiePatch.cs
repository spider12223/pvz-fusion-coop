using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace Regent.BepInEx;

[HarmonyPatch(typeof(Plant), "Die")]
public static class PlantDiePatch
{
	[HarmonyPrefix]
	public static bool Prefix(Plant __instance, Plant.DieReason reason)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((Object)(object)__instance == null || (int)__instance.thePlantType != 5130)
		{
			return true;
		}
		RegentComponent component = ((Component)(object)__instance).GetComponent<RegentComponent>();
		if (component == null)
		{
			return true;
		}
		if (component.AllowFinalDie)
		{
			return true;
		}
		if (component.IsDying)
		{
			return false;
		}
		component.BeginDeath();
		return false;
	}
}
