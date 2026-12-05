using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace SuperHypnoObsidianWallNut.BepInEx;

[HarmonyPatch(typeof(Plant), "TakeDamage")]
public static class TakeDamagePatch
{
	[HarmonyPrefix]
	public static bool Prefix(Plant __instance, ref int damage, DamageType damageType)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)__instance.thePlantType == SuperHypnoObsidianWallNut.PlantID && damage > 200)
		{
			damage = 200;
		}
		return true;
	}

	[HarmonyPostfix]
	public static void Postfix(Plant __instance, int damage, DamageType damageType)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)__instance.thePlantType == SuperHypnoObsidianWallNut.PlantID)
		{
			ReflectDamageToAttackingZombies(__instance, damage);
		}
	}

	private static void ReflectDamageToAttackingZombies(Plant plant, int damage)
	{
		Vector3 position = ((Component)(object)plant).transform.position;
		foreach (Collider2D item in Physics2D.OverlapCircleAll(position, 1.5f))
		{
			if (item != null && item.TryGetComponent<Zombie>(out var component) && component.theZombieRow == plant.thePlantRow && !component.isMindControlled && ((Component)(object)component).gameObject.activeInHierarchy && !component.beforeDying && Mathf.Abs(((Component)(object)component).transform.position.x - position.x) < 1.5f)
			{
				component.TakeDamage(DmgType.Normal, damage, (PlantType)(-1));
			}
		}
	}
}
