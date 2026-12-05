using Il2Cpp;
using MelonLoader;
using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace WildUltimateChomper.BepInEx;

[HarmonyPatch]
public static class BombCherryExplodePatch
{
	private static MethodBase TargetMethod()
	{
		return AccessTools.Method(typeof(BombCherry), "Explode", new Type[1] { typeof(IDamageMaker) });
	}

	[HarmonyPostfix]
	public static void Postfix(BombCherry __instance, IDamageMaker damageMaker)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		int bombRow = __instance.bombRow;
		foreach (Plant allPlant in Lawnf.GetAllPlants())
		{
			if ((UnityEngine.Object)(object)allPlant != null && (int)allPlant.thePlantType == 5187 && allPlant.thePlantRow == bombRow)
			{
				GiantCherryChomperComponent component = ((Component)(object)allPlant).gameObject.GetComponent<GiantCherryChomperComponent>();
				if (component != null)
				{
					component.HealFromCherryExplosion(allPlant);
				}
			}
		}
	}
}
