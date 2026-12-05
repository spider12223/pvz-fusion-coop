using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace Regent.BepInEx;

[HarmonyPatch(typeof(Plant), "TakeDamage")]
public static class PlantTakeDamagePatch
{
	[HarmonyPrefix]
	public static void Prefix(Plant __instance, ref int damage, ref int __state)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		__state = 0;
		if (!((Object)(object)__instance == null) && (int)__instance.thePlantType == 5130)
		{
			__state = __instance.theShieldHealth;
			if (damage > RegentComponent.DamageCap)
			{
				damage = RegentComponent.DamageCap;
			}
		}
	}

	[HarmonyPostfix]
	public static void Postfix(Plant __instance, int __state)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if (!((Object)(object)__instance == null) && (int)__instance.thePlantType == 5130 && __state > __instance.theShieldHealth)
		{
			RegentComponent component = ((Component)(object)__instance).GetComponent<RegentComponent>();
			if (component != null)
			{
				component.PlayShieldFx();
			}
		}
	}
}
