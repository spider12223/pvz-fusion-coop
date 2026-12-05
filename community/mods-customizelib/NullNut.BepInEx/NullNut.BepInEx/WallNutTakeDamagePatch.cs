using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace NullNut.BepInEx;

[HarmonyPatch(typeof(WallNut), "TakeDamage")]
public class WallNutTakeDamagePatch
{
	[HarmonyPrefix]
	public static void Prefix(WallNut __instance, ref int damage)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		if (__instance != null && (int)((Plant)__instance).thePlantType == NullNut.PlantID)
		{
			damage = Random.Range(0, 51);
		}
	}
}
