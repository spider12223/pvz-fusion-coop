using Il2Cpp;
using MelonLoader;
using CustomizeLib.MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace NullNut.BepInEx;

[HarmonyPatch(typeof(Zombie), "AttackPlant")]
public class ZombieAttackPlantPatch
{
	[HarmonyPatch("PlayEatSound")]
	[HarmonyPostfix]
	public static void Postfix_(Zombie __instance)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Invalid comparison between Unknown and I4
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		if (__instance == null || __instance.theAttackTarget == null)
		{
			return;
		}
		Plant val = default;
		InterfaceExtensions.IsPlant(__instance.theAttackTarget, out val);
		if (val != null && (int)val.thePlantType == NullNut.PlantID)
		{
			switch (Random.Range(0, 6))
			{
			case 0:
				__instance.SetJalaed();
				break;
			case 1:
				__instance.SetCold(10f, 0, false);
				break;
			case 2:
				__instance.isDoom = true;
				__instance.doomWithPit = false;
				__instance.UpdateColor((Zombie.ZombieColor)4);
				break;
			case 3:
				__instance.SetPoison(10f);
				break;
			case 4:
				__instance.SetEmbered(false);
				break;
			case 5:
				__instance.SetGold();
				break;
			}
		}
		if (val != null && (int)val.thePlantType == NullNut.PlantID && Random.Range(0, 5) == 0)
		{
			ParticleManager.Instance.SetParticle((ParticleType)11, (Vector2)((Component)((Entity)__instance).axis).transform.position, __instance.theZombieRow, true);
			__instance.Die(0);
		}
	}
}
