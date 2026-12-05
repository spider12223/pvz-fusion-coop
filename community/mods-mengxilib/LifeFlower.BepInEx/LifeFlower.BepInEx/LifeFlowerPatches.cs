using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;

namespace LifeFlower.BepInEx;

[HarmonyPatch]
internal static class LifeFlowerPatches
{
	[HarmonyPatch(typeof(CreatePlant), "CheckBox")]
	[HarmonyPostfix]
	private static void CheckBox_Postfix(int theBoxColumn, int theBoxRow, PlantType theSeedType, ref bool __result)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		try
		{
			if ((int)theSeedType == 5115)
			{
				List<Plant> list = Lawnf.Get1x1Plants(theBoxColumn, theBoxRow);
				if (list != null && list.Count > 0)
				{
					__result = true;
				}
			}
		}
		catch (Exception ex)
		{
			BasePlugin instance = Core.Instance;
			if (instance != null)
			{
				ManualLogSource log = instance.Log;
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(34, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[LifeFlower] CheckBox_Postfix 失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}
}
