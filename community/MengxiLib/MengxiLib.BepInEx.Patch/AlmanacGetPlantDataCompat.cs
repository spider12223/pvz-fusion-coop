using Il2Cpp;
using MelonLoader;
using System;
using Il2CppAlmanacData;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPatch(typeof(AlmanacDataLoader), "GetPlantData")]
internal static class AlmanacGetPlantDataCompat
{
	[HarmonyPostfix]
	private static void Postfix(PlantType type, ref PlantInfo __result)
	{
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected I4, but got Unknown
		//IL_00b1: Expected I4, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected I4, but got Unknown
		//IL_0067: Expected Obj, but got Unknown
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (__result != null)
		{
			return;
		}
		try
		{
			if (AlmanacFixCompat.EnsurePlantInfo(type))
			{
				Dictionary<PlantType, PlantInfo> plantDatas = AlmanacDataLoader.plantDatas;
				if (plantDatas != null && plantDatas.TryGetValue(type, out var value) && value != null)
				{
					__result = value;
				}
			}
			if (__result == null)
			{
				__result = new PlantInfo
				{
					name = AlmanacFixCompat.PlantName(type),
					introduce = "",
					info = "",
					cost = "",
					seedType = (int)type
				};
			}
			AlmanacFixCompat.ReportPlant((int)type, $"植物 {type}((int){(int)type}) 的图鉴条目缺失，已用兜底数据顶上以免图鉴崩溃。");
		}
		catch (Exception ex)
		{
			ManualLogSource cLogger = CustomCore.CLogger;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(22, 3, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[图鉴兼容] 为植物 ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted<PlantType>(type);
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral(" 造图鉴兜底时抛出：");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.GetType().Name);
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral(" ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			cLogger.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}
}
