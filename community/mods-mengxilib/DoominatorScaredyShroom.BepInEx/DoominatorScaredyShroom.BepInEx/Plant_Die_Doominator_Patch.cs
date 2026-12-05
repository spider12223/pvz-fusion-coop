using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace DoominatorScaredyShroom.BepInEx;

[HarmonyPatch(typeof(Plant), "Die")]
public static class Plant_Die_Doominator_Patch
{
	[HarmonyPrefix]
	public static void Prefix(Plant __instance, Plant.DieReason reason)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if (!((Object)(object)__instance == null) && (int)__instance.thePlantType == 5133)
		{
			int num = __instance.thePlantHealth;
			if (num <= 0)
			{
				num = __instance.thePlantMaxHealth;
			}
			int ashDamage = Mathf.Max(1, num);
			DoominatorScaredyShroom.TriggerDoomFieldBurst(__instance, ashDamage);
		}
	}
}
