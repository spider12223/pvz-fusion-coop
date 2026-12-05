using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace Emerald.BepInEx;

[HarmonyPatch(typeof(Money), "ReinforcePlant", new Type[] { typeof(Plant) })]
public static class Money_ReinforcePlant_Emerald_Patch
{
	[HarmonyPrefix]
	public static bool Prefix(Plant plant)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)plant == null || (int)plant.thePlantType != 5132)
		{
			return true;
		}
		try
		{
			Apple component = ((Component)(object)plant).GetComponent<Apple>();
			if ((UnityEngine.Object)(object)component == null)
			{
				return false;
			}
			EmeraldGameplay.TryMoneySkillExchange(plant, component);
			return false;
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Core.Logger;
			if (logger != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(31, 2, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[Emerald] ReinforcePlant 补丁异常：");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("\n");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.StackTrace);
				}
				logger.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
			return true;
		}
	}
}
