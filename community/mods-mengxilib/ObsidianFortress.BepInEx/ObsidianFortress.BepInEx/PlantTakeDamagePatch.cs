using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace ObsidianFortress.BepInEx;

[HarmonyPatch(typeof(Plant), "TakeDamage")]
internal static class PlantTakeDamagePatch
{
	private const int DamageCap = 500;

	private const float DamageReduction = 0.9f;

	[HarmonyPrefix]
	public static bool Prefix(Plant __instance, ref int damage)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)__instance.thePlantType != 2029)
		{
			return true;
		}
		damage = Mathf.RoundToInt((float)damage * 0.100000024f);
		if (damage > 500)
		{
			damage = 500;
		}
		return true;
	}
}
