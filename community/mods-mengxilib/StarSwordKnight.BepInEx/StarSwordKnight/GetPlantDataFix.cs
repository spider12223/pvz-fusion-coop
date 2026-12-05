using Il2Cpp;
using MelonLoader;
using System;
using Il2CppAlmanacData;
using HarmonyLib;
using MengxiLib.MelonLoader;

namespace StarSwordKnight;

[HarmonyPatch(typeof(AlmanacDataLoader), "GetPlantData")]
public static class GetPlantDataFix
{
	private static bool Prefix(PlantType type, ref PlantInfo __result)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected I4, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected Obj, but got Unknown
		try
		{
			if (CustomCore.PlantsAlmanac.ContainsKey(type))
			{
				PlantAlmanac plantAlmanac = CustomCore.PlantsAlmanac[type];
				__result = new PlantInfo
				{
					name = plantAlmanac.name,
					info = plantAlmanac.info,
					seedType = (int)type,
					cost = plantAlmanac.cost
				};
				return false;
			}
		}
		catch (Exception)
		{
		}
		return true;
	}
}
