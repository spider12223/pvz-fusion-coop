using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace UltimateDoomMinigunScaredy.BepInEx;

[HarmonyPatch(typeof(CreatePlant), "CheckMix")]
public static class CreatePlant_CheckMix_Patch
{
	[HarmonyPostfix]
	public static void Postfix(CreatePlant __instance, ref Plant __result)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)__result != (Object)null && (int)((Component)__result).GetComponent<Plant>().thePlantType == 930 && Random.Range(0, 100) <= 1)
		{
			Plant component = ((Component)__result).GetComponent<Plant>();
			__instance.SetPlant(component.thePlantColumn, component.thePlantRow, UltimateDoomMinigunScaredy.PlantID, (Plant)null, default(Vector2), true, true, (Plant)null);
			component.Die((Plant.DieReason)0);
		}
	}
}
