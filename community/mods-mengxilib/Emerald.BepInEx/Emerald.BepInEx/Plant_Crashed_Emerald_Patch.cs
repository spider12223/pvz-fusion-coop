using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace Emerald.BepInEx;

[HarmonyPatch(typeof(Plant), "Crashed")]
public static class Plant_Crashed_Emerald_Patch
{
	[HarmonyPrefix]
	public static bool Prefix(Plant __instance)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)__instance != null && !__instance.isCrashed && (int)__instance.thePlantType == 5132)
			{
				return false;
			}
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Core.Logger;
			if (logger != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(18, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[Emerald] Crashed：");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				logger.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
		return true;
	}
}
