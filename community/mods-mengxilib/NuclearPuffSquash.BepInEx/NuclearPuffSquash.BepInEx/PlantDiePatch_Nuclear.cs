using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace NuclearPuffSquash.BepInEx;

[HarmonyPatch(typeof(Plant), "Die")]
public static class PlantDiePatch_Nuclear
{
	[HarmonyPostfix]
	public static void Postfix(Plant __instance, Plant.DieReason reason)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)__instance.thePlantType != 6001)
		{
			return;
		}
		try
		{
			NuclearPuffSquashComponent component = ((Component)(object)__instance).GetComponent<NuclearPuffSquashComponent>();
			if (component != null)
			{
				component.HandleDeathExplosion();
			}
		}
		catch
		{
		}
	}
}
