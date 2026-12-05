using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace WildUltimateChomper.BepInEx;

[HarmonyPatch(typeof(Plant), "TakeDamage")]
public static class PlantTakeDamagePatch
{
	private const int PLANT_TOUGHNESS = 40000;

	private const int DAMAGE_LIMIT_DIVISOR = 40;

	private const int MAX_DAMAGE_PER_HIT = 1000;

	[HarmonyPrefix]
	public static bool Prefix(Plant __instance, ref int damage, DamageType damageType)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)__instance.thePlantType == 5187)
		{
			if (damage > 1000)
			{
				damage = 1000;
			}
			GiantCherryChomperComponent component = ((Component)(object)__instance).gameObject.GetComponent<GiantCherryChomperComponent>();
			if (component != null)
			{
				return component.HandleTakeDamage(__instance, ref damage);
			}
		}
		return true;
	}

	[HarmonyPostfix]
	public static void Postfix(Plant __instance)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)__instance.thePlantType == 5187)
		{
			GiantCherryChomperComponent component = ((Component)(object)__instance).gameObject.GetComponent<GiantCherryChomperComponent>();
			if (component != null)
			{
				component.ReplaceSprite();
			}
		}
	}
}
