using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace UltimateDoomMinigun.BepInEx;

[HarmonyPatch(typeof(CreatePlant), "CheckMix")]
public static class CreatePlant_CheckMix_Patch
{
	[HarmonyPostfix]
	public static void Postfix(CreatePlant __instance, ref Plant __result)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		if ((Object)(object)__result != (Object)null && (int)((Component)__result).GetComponent<Plant>().thePlantType == 907 && Random.Range(0, 100) <= 1 && (int)GameAPP.theGameStatus == 0)
		{
			int thePlantRow = __result.thePlantRow;
			int thePlantColumn = __result.thePlantColumn;
			PlantType firstParent = __result.firstParent;
			PlantType secondParent = __result.secondParent;
			__result.Die((Plant.DieReason)7);
			Plant val = __instance.SetPlant(thePlantColumn, thePlantRow, (PlantType)UltimateDoomMinigun.PlantID, (Plant)null, default(Vector2), true, true, (Plant)null);
			val.firstParent = firstParent;
			val.secondParent = secondParent;
		}
	}
}
