using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPatch(typeof(TravelHelper))]
public static class TravelHelperPatch
{
	[HarmonyPatch("GetAllUltimatePlantTypes")]
	[HarmonyPostfix]
	public static void PostGetAllUltimatePlantTypes(ref Il2CppSystem.Collections.Generic.List<PlantType> __result, ref bool isStrongUltimate)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		if (isStrongUltimate)
		{
			foreach (var (item, _) in CustomCore.CustomStrongUltimatePlants)
			{
				__result.Add(item);
			}
			return;
		}
		foreach (PlantType customUltimatePlant in CustomCore.CustomUltimatePlants)
		{
			if (!CustomCore.CustomStrongUltimatePlants.ContainsKey(customUltimatePlant))
			{
				__result.Add(customUltimatePlant);
			}
		}
	}
}
