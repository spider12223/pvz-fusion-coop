using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace SuperIceNut.BepInEx;

[HarmonyPatch(typeof(Plant), "TakeDamage")]
public static class SuperGoldNut_TakeDamage
{
	[HarmonyPrefix]
	public static void Prefix(Plant __instance, ref int damage)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)__instance.thePlantType != SuperIceNut.PlantID)
		{
			return;
		}
		if (damage > 50)
		{
			damage = 50;
		}
		SuperIceNut component = ((Component)(object)__instance).gameObject.GetComponent<SuperIceNut>();
		if (component != null)
		{
			component.Charge++;
		}
		Vector2 vector = __instance.startPos;
		foreach (Collider2D item in Physics2D.OverlapAreaAll(vector - new Vector2(1.5f, 1.5f), vector + new Vector2(1.5f, 1.5f)))
		{
			if (item != null && item.TryGetComponent<Zombie>(out var component2) && !component2.isMindControlled)
			{
				component2.SetCold(3f, 0, false);
				component2.AddfreezeLevel(20, 0);
			}
		}
	}
}
