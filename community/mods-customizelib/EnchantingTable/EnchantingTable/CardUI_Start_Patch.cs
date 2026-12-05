using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace EnchantingTable;

[HarmonyPatch(typeof(CardUI), "Start")]
public class CardUI_Start_Patch
{
	public static int loopCount;

	[HarmonyPrefix]
	public static void Postfix(CardUI __instance)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if ((int)__instance.thePlantType == EnchantingTable.PlantID && loopCount < 0)
		{
			GameObject val = Object.Instantiate<GameObject>(((Component)__instance).gameObject, ((Component)__instance).transform.parent);
			val.transform.position = ((Component)__instance).transform.position;
			__instance.CD = __instance.fullCD;
			val.GetComponent<CardUI>().CD = val.GetComponent<CardUI>().fullCD;
			loopCount++;
		}
	}
}
