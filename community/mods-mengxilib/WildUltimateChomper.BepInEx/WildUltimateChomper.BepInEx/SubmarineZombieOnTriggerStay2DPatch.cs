using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace WildUltimateChomper.BepInEx;

[HarmonyPatch(typeof(SubmarineZombie), "OnTriggerStay2D")]
public static class SubmarineZombieOnTriggerStay2DPatch
{
	[HarmonyPrefix]
	public static bool Prefix(ref Collider2D collision, SubmarineZombie __instance)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Invalid comparison between Unknown and I4
		if ((Object)(object)__instance == null || collision == null)
		{
			return true;
		}
		Plant component = collision.GetComponent<Plant>();
		if ((Object)(object)component == null)
		{
			return true;
		}
		if (component.thePlantRow == ((Zombie)__instance).theZombieRow && (int)component.thePlantType == 5187)
		{
			((Entity)component).TakeDamage(500, (IDamageMaker)null, (DamageType)0, (PlantType)(-1), false);
			((Component)(object)__instance).gameObject.transform.Translate(1f, 0f, 0f);
			return false;
		}
		return true;
	}
}
