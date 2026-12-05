using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace UltimateJalapenoTallNut.BepInEx;

[HarmonyPatch(typeof(TypeMgr), "UncrashablePlant")]
public static class TypeMgrUncrashablePlantPatch
{
	[HarmonyPrefix]
	public static bool Prefix(ref Plant plant, ref bool __result)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)plant != null && (int)plant.thePlantType == 5111)
			{
				__result = true;
				try
				{
					UltimateJalapenoTallNutComponent component = ((Component)(object)plant).GetComponent<UltimateJalapenoTallNutComponent>();
					if (component != null && component.TryConsumeCrushTrigger())
					{
						component.AddEnergy(1);
						if (Core.Trait2ID >= 0 && Lawnf.TravelUltimate((UltiBuff)Core.Trait2ID))
						{
							Board val = (((UnityEngine.Object)(object)((Entity)plant).board != null) ? ((Entity)plant).board : Board.Instance);
							if ((UnityEngine.Object)(object)val != null)
							{
								Vector3 vector = default;
								vector = ((!(((Entity)plant).axis != null)) ? ((Component)(object)plant).transform.position : ((Entity)plant).axis.position);
								BoardEffectCompat.TryCreateFreeze(val, new Vector2(vector.x, vector.y), 4f);
							}
						}
					}
				}
				catch
				{
				}
				return false;
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[UltimateJalapenoTallNut] TypeMgrUncrashablePlantPatch错误: " + ex.Message);
		}
		return true;
	}
}
