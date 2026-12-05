using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace UltimateBambooSpruce;

[HarmonyPatch(typeof(CreatePlant), "SetPlant")]
public static class CreatePlant_SetPlant_Patch
{
	[HarmonyPrefix]
	public static bool Prefix(CreatePlant __instance, int newColumn, int newRow, PlantType theSeedType, Plant targetPlant, Vector2 puffV, bool isFreeSet, bool withEffect, Plant hidplant, ref Plant __result)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)targetPlant != null && (int)targetPlant.thePlantType == UltimateBambooSpruceComponent.PlantID && targetPlant.thePlantColumn > newColumn && !isFreeSet && !withEffect)
			{
				ManualLogSource logger = Core.Logger;
				if (logger != null)
				{
					bool isEnabled = true;
					BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(28, 2, ref isEnabled);
					if (isEnabled)
					{
						bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[究极冬笋云杉] 阻止雪兽骑士僵尸击退：植物从列");
						bepInExInfoLogInterpolatedStringHandler.AppendFormatted(targetPlant.thePlantColumn);
						bepInExInfoLogInterpolatedStringHandler.AppendLiteral("移动到列");
						bepInExInfoLogInterpolatedStringHandler.AppendFormatted(newColumn);
					}
					logger.LogInfo(bepInExInfoLogInterpolatedStringHandler);
				}
				__result = null;
				return false;
			}
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Core.Logger;
			if (logger != null)
			{
				bool isEnabled2 = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(39, 1, ref isEnabled2);
				if (isEnabled2)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[究极冬笋云杉] CreatePlant_SetPlant_Patch 异常：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				logger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
		return true;
	}
}
