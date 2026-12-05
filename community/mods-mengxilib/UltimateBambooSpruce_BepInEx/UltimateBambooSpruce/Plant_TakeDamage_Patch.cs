using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace UltimateBambooSpruce;

[HarmonyPatch(typeof(Plant), "TakeDamage")]
public static class Plant_TakeDamage_Patch
{
	[HarmonyPrefix]
	public static bool Prefix(Plant __instance, ref int damage, DamageType damageType)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((Object)(object)__instance == null || (int)__instance.thePlantType != UltimateBambooSpruceComponent.PlantID)
		{
			return true;
		}
		UltimateBambooSpruceComponent component = ((Component)(object)__instance).gameObject.GetComponent<UltimateBambooSpruceComponent>();
		if (component == null)
		{
			return true;
		}
		float toughness = component.GetToughness();
		if (toughness > 0f)
		{
			damage = Mathf.RoundToInt((float)damage / toughness);
			if (damage < 1)
			{
				damage = 1;
			}
		}
		if (component.IsCrashDamage() && Core.HasWord2Buff())
		{
			damage = Mathf.RoundToInt((float)damage * 0.3f);
			if (damage < 1)
			{
				damage = 1;
			}
		}
		return true;
	}
}
