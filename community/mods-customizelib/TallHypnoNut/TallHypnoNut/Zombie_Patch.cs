using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace TallHypnoNut;

[HarmonyPatch(typeof(Zombie))]
public static class Zombie_Patch
{
	[HarmonyPrefix]
	[HarmonyPatch("AttackEffect")]
	public static bool AttackEffect(Zombie __instance, Plant plant)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if ((int)plant.thePlantType == -2029)
		{
			if (Lawnf.TravelAdvanced((AdvBuff)Core.Buff1))
			{
				__instance.SetMindControl(0);
			}
			else
			{
				int num = Random.Range(0, 100);
				if (num <= 3)
				{
					__instance.SetMindControl(0);
				}
			}
		}
		return true;
	}
}
