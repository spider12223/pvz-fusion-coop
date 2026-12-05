using Il2Cpp;
using MelonLoader;
using CustomizeLib.MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace GarlicSuperGatling.BepInEx;

[HarmonyPatch(typeof(UltimateFootballZombie), "AttackEffect")]
public class UltimateFootballZombie_TakeDamage
{
	[HarmonyPrefix]
	public static bool Prefix(ref Plant plant)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		if ((Object)(object)plant != (Object)null && (int)plant.thePlantType == ((ID)(GarlicSuperGatling.PlantID)))
		{
			return false;
		}
		return true;
	}
}
