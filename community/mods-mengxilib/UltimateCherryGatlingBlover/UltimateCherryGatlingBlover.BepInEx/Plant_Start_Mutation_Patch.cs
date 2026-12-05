using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace UltimateCherryGatlingBlover.BepInEx;

[HarmonyPatch(typeof(Plant), "Start")]
public static class Plant_Start_Mutation_Patch
{
	[HarmonyPostfix]
	public static void Postfix(Plant __instance)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)__instance == null) && (int)__instance.thePlantType == 939 && (int)GameAPP.theGameStatus == 0 && Random.Range(0, 100) < 2)
		{
			int thePlantColumn = __instance.thePlantColumn;
			int thePlantRow = __instance.thePlantRow;
			PlantType firstParent = __instance.firstParent;
			PlantType secondParent = __instance.secondParent;
			__instance.Die((Plant.DieReason)0);
			Plant val = CreatePlant.Instance.SetPlant(thePlantColumn, thePlantRow, (PlantType)1722, (Plant)null, default(Vector2), true, true, (Plant)null);
			if ((Object)(object)val != null)
			{
				val.firstParent = firstParent;
				val.secondParent = secondParent;
			}
		}
	}
}
