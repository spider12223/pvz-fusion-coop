using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace UltimateJalapenoTallNut.BepInEx;

[HarmonyPatch(typeof(Plant), "Crashed")]
public static class PlantCrashedPatch
{
	[HarmonyPrefix]
	public static bool Prefix(Plant __instance, int level, int soundID, Zombie zombie)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)__instance == null || __instance.isCrashed)
			{
				return true;
			}
			if ((int)__instance.thePlantType == 5111)
			{
				UltimateJalapenoTallNutComponent component = ((Component)(object)__instance).GetComponent<UltimateJalapenoTallNutComponent>();
				if (component != null)
				{
					component.AddEnergy(1);
				}
				if ((UnityEngine.Object)(object)zombie != null)
				{
					try
					{
						zombie.KnockBack(2f, (Zombie.KnockBackReason)2);
					}
					catch
					{
					}
				}
				if (Core.Trait2ID >= 0 && Lawnf.TravelUltimate((UltiBuff)Core.Trait2ID))
				{
					try
					{
						if ((UnityEngine.Object)(object)((Entity)__instance).board != null && ((Entity)__instance).axis != null)
						{
							Vector3 position = ((Entity)__instance).axis.position;
							BoardEffectCompat.TryCreateFreeze(((Entity)__instance).board, new Vector2(position.x, position.y), 4f);
						}
					}
					catch
					{
					}
				}
				return false;
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[UltimateJalapenoTallNut] PlantCrashedPatch错误: " + ex.Message);
		}
		return true;
	}
}
