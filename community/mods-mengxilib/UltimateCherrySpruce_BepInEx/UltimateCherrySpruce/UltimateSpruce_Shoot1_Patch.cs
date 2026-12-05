using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace UltimateCherrySpruce;

[HarmonyPatch(typeof(UltimateSpruce), "Shoot1")]
public static class UltimateSpruce_Shoot1_Patch
{
	public static bool Prefix(UltimateSpruce __instance, ref Bullet __result)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		if ((Object)(object)__instance == null)
		{
			return true;
		}
		if ((int)((Plant)__instance).thePlantType != UltimateCherrySpruceComponent.PlantID)
		{
			return true;
		}
		UltimateCherrySpruceComponent component = ((Component)(object)__instance).gameObject.GetComponent<UltimateCherrySpruceComponent>();
		if (component == null)
		{
			return true;
		}
		__result = component.AnimShoot_UltimateCherrySpruce();
		return false;
	}
}
