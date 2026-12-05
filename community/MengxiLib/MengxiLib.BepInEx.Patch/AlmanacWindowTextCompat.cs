using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using Il2CppTMPro;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPatch(typeof(AlmanacPlantWindow), "UpdateText")]
internal static class AlmanacWindowTextCompat
{
	[HarmonyPrefix]
	private static void Prefix(PlantType thePlantType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			AlmanacFixCompat.EnsurePlantInfo(thePlantType);
		}
		catch (Exception)
		{
		}
	}

	[HarmonyPostfix]
	private static void Postfix(AlmanacPlantWindow __instance, PlantType thePlantType)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected I4, but got Unknown
		try
		{
			List<TextMeshProUGUI> showedPlantName = __instance.showedPlantName;
			if (showedPlantName == null)
			{
				return;
			}
			bool flag = false;
			int count = showedPlantName.Count;
			for (int i = 0; i < count; i++)
			{
				TextMeshProUGUI val = showedPlantName[i];
				if (val == null || string.IsNullOrEmpty(((TMP_Text)val).text))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return;
			}
			string text = AlmanacFixCompat.PlantName(thePlantType);
			for (int j = 0; j < count; j++)
			{
				TextMeshProUGUI val2 = showedPlantName[j];
				if (val2 != null && string.IsNullOrEmpty(((TMP_Text)val2).text))
				{
					((TMP_Text)val2).text = text;
				}
			}
			AlmanacFixCompat.ReportPlant((int)thePlantType, $"图鉴详情窗名字为空，已直接写入 TMP：{thePlantType} → {text}");
		}
		catch (Exception ex)
		{
			ManualLogSource cLogger = CustomCore.CLogger;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(21, 2, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[图鉴兼容] 补写图鉴详情窗名字时抛出：");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.GetType().Name);
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral(" ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			cLogger.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}
}
