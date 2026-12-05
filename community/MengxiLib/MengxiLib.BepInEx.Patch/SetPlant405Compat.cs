using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;

namespace MengxiLib.MelonLoader.Patch;

internal static class SetPlant405Compat
{
	internal static bool DiagEnabled = true;

	private static readonly HashSet<string> _reported = new HashSet<string>();

	internal static void ReportOnce(string key, string message)
	{
		if (DiagEnabled && _reported.Add(key))
		{
			ManualLogSource cLogger = CustomCore.CLogger;
			bool isEnabled = true;
			BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(13, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[4.0.5 种植诊断] ");
				bepInExWarningLogInterpolatedStringHandler.AppendFormatted(message);
			}
			cLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
		}
	}

	internal static void EnsureNativePlantData(PlantType plantType, PlantDataManager.PlantData data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if (data == null)
		{
			return;
		}
		try
		{
			PlantDataManager.PlantData_Default[plantType] = data;
		}
		catch (Exception ex)
		{
			ReportOnce($"native:{plantType}", $"写入 PlantData_Default[{plantType}] 失败：{ex.GetType().Name} {ex.Message}");
		}
	}

	internal static PlantDataManager.PlantData? LookupCustomData(PlantType plantType)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (CustomCore.CustomPlants.TryGetValue(plantType, out var value) && value.PlantData != null)
			{
				return value.PlantData;
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	internal static void ReRegisterAll()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		try
		{
			foreach (KeyValuePair<PlantType, CustomPlantData> customPlant in CustomCore.CustomPlants)
			{
				if (customPlant.Value.PlantData != null)
				{
					PlantDataManager.PlantData_Default[customPlant.Key] = customPlant.Value.PlantData;
					num++;
				}
			}
		}
		catch (Exception ex)
		{
			ReportOnce("rereg-ex", "重新登记梦汐植物图鉴数据时抛出：" + ex.GetType().Name + " " + ex.Message);
			return;
		}
		if (num > 0)
		{
			ReportOnce($"rereg:{num}", $"已把 {num} 个梦汐植物的图鉴数据重新登记进 PlantData_Default（4.0.5 的 PlantDataManager.Init 会清空该表）。");
		}
	}
}
