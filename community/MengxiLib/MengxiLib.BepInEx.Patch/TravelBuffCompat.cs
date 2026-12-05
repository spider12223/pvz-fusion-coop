using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppSystem.Collections.Generic;

namespace MengxiLib.MelonLoader.Patch;

internal static class TravelBuffCompat
{
	internal const int MaxListLength = 20000;

	internal static PlantType FillerFor(int buffId)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (CustomCore.CustomUltimateBuffs.TryGetValue(buffId, out (PlantType, string, int) value) && (int)value.Item1 != -1)
			{
				return value.Item1;
			}
		}
		catch
		{
		}
		return (PlantType)254;
	}

	internal static bool TryPadTo(int need, PlantType filler)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (need <= 0 || need > 20000)
		{
			return false;
		}
		try
		{
			List<PlantType> list = TravelDictionary.allStrongUltimtePlant;
			if (list == null)
			{
				list = (TravelDictionary.allStrongUltimtePlant = new List<PlantType>());
			}
			if (list.Count >= need)
			{
				return true;
			}
			int num = 0;
			while (list.Count < need && num++ < 20000)
			{
				list.Add(filler);
			}
			return list.Count >= need;
		}
		catch (Exception ex)
		{
			ManualLogSource cLogger = CustomCore.CLogger;
			bool isEnabled = true;
			BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(35, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[词条兼容] 补齐 allStrongUltimtePlant 失败：");
				bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			cLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			return false;
		}
	}

	internal static void EnsureCapacityForBuff(BuffType buffType, int buffId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if ((int)buffType == 2)
		{
			TryPadTo(buffId / 2 + 1, FillerFor(buffId));
		}
	}
}
