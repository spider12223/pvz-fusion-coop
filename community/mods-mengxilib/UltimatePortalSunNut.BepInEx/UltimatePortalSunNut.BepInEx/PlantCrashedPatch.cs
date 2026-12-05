using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace UltimatePortalSunNut.BepInEx;

[HarmonyPatch(typeof(Plant), "Crashed")]
public static class PlantCrashedPatch
{
	[HarmonyPrefix]
	public static bool Prefix(Plant __instance, int level, int soundID, Zombie zombie)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)__instance == null || __instance.isCrashed)
			{
				return true;
			}
			if ((int)__instance.thePlantType == 5087)
			{
				if ((UnityEngine.Object)(object)zombie != null)
				{
					try
					{
						zombie.KnockBack(2f, (Zombie.KnockBackReason)2);
					}
					catch
					{
					}
				}
				return false;
			}
		}
		catch (Exception ex)
		{
			Core instance = Core.Instance;
			if (instance != null)
			{
				ManualLogSource log = instance.Log;
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(44, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[UltimatePortalSunNut] PlantCrashedPatch错误: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
		return true;
	}
}
