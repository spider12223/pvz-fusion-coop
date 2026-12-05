using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace HypnoCat;

[HarmonyPatch(typeof(Zombie))]
public static class Zombie_Patch
{
	[HarmonyPrefix]
	[HarmonyPatch("AttackEffect")]
	public static bool AttackEffect(Zombie __instance, Plant plant)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		bool flag = true;
		if ((int)plant.thePlantType == -2012)
		{
			__instance.SetMindControl(0);
			plant.Die((Plant.DieReason)0);
			CreatePlant.Instance.SetPlant(plant.thePlantColumn, plant.thePlantRow, (PlantType)1067, (Plant)null, default(Vector2), true, true, (Plant)null);
		}
		return true;
	}
}
