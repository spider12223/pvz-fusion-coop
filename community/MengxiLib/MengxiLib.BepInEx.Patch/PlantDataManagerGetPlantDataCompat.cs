using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPatch(typeof(PlantDataManager), "GetPlantData", new Type[] { typeof(PlantType) })]
internal static class PlantDataManagerGetPlantDataCompat
{
	[HarmonyPostfix]
	private static void Postfix(PlantType plantType, ref PlantDataManager.PlantData __result)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (__result == null)
		{
			PlantDataManager.PlantData val = SetPlant405Compat.LookupCustomData(plantType);
			if (val != null)
			{
				__result = val;
				SetPlant405Compat.EnsureNativePlantData(plantType, val);
				SetPlant405Compat.ReportOnce($"fallback:{plantType}", $"PlantDataManager 里没有植物 {plantType} 的数据，已用本库注册的数据兜底。若这条在进关卡后才出现，说明原生表在本库注册之后被重建过（4.0.5 新增了 PlantDataManager.Init/ApplyModify）。");
			}
		}
	}
}
