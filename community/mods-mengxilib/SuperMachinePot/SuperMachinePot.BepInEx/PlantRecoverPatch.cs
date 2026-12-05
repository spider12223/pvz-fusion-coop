using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace SuperMachinePot.BepInEx;

[HarmonyPatch(typeof(Plant), "Recover")]
public static class PlantRecoverPatch
{
	[HarmonyPrefix]
	public static void Prefix(Plant __instance, ref float health, DamageType damageType, bool particle)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)__instance != null && (int)__instance.thePlantType == 1669 && !__instance.isCrashed)
			{
				float num = __instance.thePlantMaxHealth;
				if (health >= 100000f || Math.Abs(health - num) < 1000f)
				{
					float num2 = ((!(Math.Abs(health - num) < 1000f)) ? (health / num) : 1f);
					health = 8000f * num2;
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[SuperMachinePot] PlantRecoverPatch Prefix错误: " + ex.Message);
		}
	}
}
